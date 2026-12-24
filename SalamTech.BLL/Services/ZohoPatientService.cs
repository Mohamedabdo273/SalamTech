using Helper.Secuirty;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalamTech.BLL.Interfaces;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO.ZohoCRM;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using User = SalamTech.Core.Entities.User;

namespace SalamTech.BLL.Services
{
    /// <summary>
    /// Syncs Patient records between the local database and Zoho CRM Accounts module.
    ///
    /// Bilingual format used for Pick List and Multiselect fields:
    ///   Country  → "Egypt/مصر"
    ///   City     → "Matrouh/مطروح"
    ///   Area     → "Marsa Matrouh/مرسى مطروح"
    ///   Food/Medical Allergies → ["Buckwheat/الحنطة السوداء", ...]
    ///
    /// Push: DB → POST /Accounts/upsert  (duplicate_check_fields: Phone_1)
    /// Pull: GET /Accounts/search?Phone_1 → create or update local User + Patient
    /// </summary>
    public class ZohoPatientService : IZohoPatientService
    {
        // Shared singleton token cache: per-instance (scoped) tokens minted a new Zoho token on every request → "too many requests".
        private readonly SalamTech.BLL.Interfaces.IZohoTokenService _sharedZohoTokenService;
        private string _lastSharedZohoToken;
        private readonly ILogger<ZohoPatientService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ZohoSettings _zohoSettings;
        private readonly IUnitOfWork _unitOfWork;

        // Patient & user
        private readonly IRepository<Patient> _patientRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<PatientMedicalInfo> _medicalInfoRepository;

        // Junction tables (patient ↔ allergy)
        private readonly IRepository<PatientFoodAllergy> _patientFoodAllergyRepository;
        private readonly IRepository<PatientMedicineAllergy> _patientMedicineAllergyRepository;

        // Lookup tables (for bilingual resolution)
        private readonly IRepository<City> _cityRepository;
        private readonly IRepository<Area> _areaRepository;
        private readonly IRepository<Country> _countryRepository;
        private readonly IRepository<FoodAllergy> _foodAllergyRepository;
        private readonly IRepository<MedicineAllergy> _medicineAllergyRepository;
        private readonly IRepository<BloodType> _bloodTypeRepository;

        private readonly IPasswordHasher _passwordHasher;

        private const string PatientsEndpoint = "Accounts";
        private const string UpsertAction = "/upsert";

        // Token cache (same pattern as ZohoRegistrationService)
        private string _accessToken;
        private DateTime _tokenExpiryTime;
        private DateTime _tokenRefreshBlockedUntilUtc;
        private readonly SemaphoreSlim _tokenLock = new SemaphoreSlim(1, 1);

        public ZohoPatientService(
            ILogger<ZohoPatientService> logger,
            IHttpClientFactory httpClientFactory,
            IOptions<ZohoSettings> zohoOptions,
            IUnitOfWork unitOfWork,
            IRepository<Patient> patientRepository,
            IRepository<User> userRepository,
            IRepository<PatientMedicalInfo> medicalInfoRepository,
            IRepository<PatientFoodAllergy> patientFoodAllergyRepository,
            IRepository<PatientMedicineAllergy> patientMedicineAllergyRepository,
            IRepository<City> cityRepository,
            IRepository<Area> areaRepository,
            IRepository<Country> countryRepository,
            IRepository<FoodAllergy> foodAllergyRepository,
            IRepository<MedicineAllergy> medicineAllergyRepository,
            IRepository<BloodType> bloodTypeRepository,
            IPasswordHasher passwordHasher
            , SalamTech.BLL.Interfaces.IZohoTokenService sharedZohoTokenService = null)
        {
            _sharedZohoTokenService = sharedZohoTokenService;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _zohoSettings = zohoOptions?.Value ?? new ZohoSettings();
            _unitOfWork = unitOfWork;
            _patientRepository = patientRepository;
            _userRepository = userRepository;
            _medicalInfoRepository = medicalInfoRepository;
            _patientFoodAllergyRepository = patientFoodAllergyRepository;
            _patientMedicineAllergyRepository = patientMedicineAllergyRepository;
            _cityRepository = cityRepository;
            _areaRepository = areaRepository;
            _countryRepository = countryRepository;
            _foodAllergyRepository = foodAllergyRepository;
            _medicineAllergyRepository = medicineAllergyRepository;
            _bloodTypeRepository = bloodTypeRepository;
            _passwordHasher = passwordHasher;
        }

        // ═══════════════════════════════════════════════════════════
        // PUSH  —  local DB → Zoho CRM
        // ═══════════════════════════════════════════════════════════

        /// <inheritdoc />
        public async Task<bool> SyncPatientsToZohoAsync(int skip, int take)
        {
            int successCount = 0;
            int failCount = 0;

            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var total = await _patientRepository.GetAllAsNoTracking()
                    .Where(p => p.User != null && !string.IsNullOrEmpty(p.User.Phone))
                    .CountAsync();

                _logger.LogInformation(
                    "SyncPatientsToZoho — total={Total}, skip={Skip}, take={Take}", total, skip, take);

                var patients = await _patientRepository.GetAllAsNoTracking()
                    .Include(p => p.User)
                    .Include(p => p.Gender)
                    .Include(p => p.City)
                    .Include(p => p.Area)
                    .Include(p => p.Country)
                    .Include(p => p.PatientMedicalInfos)
                        .ThenInclude(m => m.BloodType)
                    .Where(p => p.User != null && !string.IsNullOrEmpty(p.User.Phone))
                    .OrderBy(p => p.Id)
                    .Skip(skip)
                    .Take(take)
                    .ToListAsync();

                if (patients.Count == 0)
                {
                    _logger.LogWarning(
                        "SyncPatientsToZoho — no patients matched. skip={Skip}, take={Take}", skip, take);
                    return true;
                }

                foreach (var patient in patients)
                {
                    try
                    {
                        var medicalInfo = patient.PatientMedicalInfos?.FirstOrDefault();

                        // Fetch allergy lookup entities so we have Name + NameAr for bilingual format
                        var foodAllergies = _patientFoodAllergyRepository
                            .Where(f => f.Patient == patient.Id)
                            .Include(f => f.FoodAllergies)
                            .Select(f => f.FoodAllergies)
                            .ToList();

                        var medicineAllergies = _patientMedicineAllergyRepository
                            .Where(m => m.PatientId == patient.Id)
                            .Include(m => m.MedicineAllergies)
                            .Select(m => m.MedicineAllergies)
                            .ToList();

                        var dto = MapToZohoPatientDto(patient, medicalInfo, foodAllergies, medicineAllergies);

                        var zohoId = await PushOnePatientAsync(client, dto);
                        if (!string.IsNullOrWhiteSpace(zohoId))
                        {
                            successCount++;
                            _logger.LogInformation(
                                "Synced patient UserId={UserId} → ZohoId={ZohoId}", patient.UserId, zohoId);

                            // Save ZohoId back to local DB
                            if (patient.ZohoId != zohoId)
                            {
                                var local = await _patientRepository
                                    .Where(p => p.Id == patient.Id)
                                    .FirstOrDefaultAsync();
                                if (local != null)
                                {
                                    local.ZohoId = zohoId;
                                    if (string.IsNullOrWhiteSpace(local.Code))
                                        local.Code = "PAT-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();
                                    _unitOfWork.Commit();
                                }
                            }
                        }
                        else
                        {
                            failCount++;
                            _logger.LogWarning("Failed to sync patient UserId={UserId}", patient.UserId);
                        }
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                        _logger.LogError(ex, "Error syncing patient UserId={UserId}", patient.UserId);
                    }
                }

                _logger.LogInformation(
                    "SyncPatientsToZoho done — success={S}, fail={F}", successCount, failCount);
                return failCount == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error in SyncPatientsToZohoAsync");
                return false;
            }
        }

        /// <inheritdoc />
        public async Task<bool> PushPatientByIdAsync(int patientId)
        {
            try
            {
                var patient = await _patientRepository.GetAllAsNoTracking()
                    .Include(p => p.User)
                    .Include(p => p.Gender)
                    .Include(p => p.City)
                    .Include(p => p.Area)
                    .Include(p => p.Country)
                    .Include(p => p.PatientMedicalInfos)
                        .ThenInclude(m => m.BloodType)
                    .FirstOrDefaultAsync(p => p.Id == patientId);

                if (patient == null)
                {
                    _logger.LogWarning("PushPatientByIdAsync — patient {Id} not found", patientId);
                    return false;
                }

                var medicalInfo = patient.PatientMedicalInfos?.FirstOrDefault();

                var foodAllergies = _patientFoodAllergyRepository
                    .Where(f => f.Patient == patient.Id)
                    .Include(f => f.FoodAllergies)
                    .Select(f => f.FoodAllergies)
                    .ToList();

                var medicineAllergies = _patientMedicineAllergyRepository
                    .Where(m => m.PatientId == patient.Id)
                    .Include(m => m.MedicineAllergies)
                    .Select(m => m.MedicineAllergies)
                    .ToList();

                var dto = MapToZohoPatientDto(patient, medicalInfo, foodAllergies, medicineAllergies);

                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var zohoId = await PushOnePatientAsync(client, dto);
                if (!string.IsNullOrWhiteSpace(zohoId))
                {
                    var local = await _patientRepository.GetAll().FirstOrDefaultAsync(p => p.Id == patientId);
                    if (local != null && local.ZohoId != zohoId)
                    {
                        local.ZohoId = zohoId;
                        _unitOfWork.Commit();
                    }
                    _logger.LogInformation("PushPatientByIdAsync — pushed PatientId={Id} ZohoId={ZId}", patientId, zohoId);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PushPatientByIdAsync failed for PatientId={Id}", patientId);
                return false;
            }
        }

        // ═══════════════════════════════════════════════════════════
        // PULL BULK  —  Zoho CRM → local DB  (import all)
        // ═══════════════════════════════════════════════════════════

        /// <inheritdoc />
        public async Task<(int Created, int Updated, int Failed)> ImportPatientsFromZohoAsync(int skip, int take)
        {
            int created = 0, updated = 0, failed = 0;
            const string fields =
                "id,Account_Name,Last_Name,Middel_Name,field,field1,field2," +
                "Phone_1,Phone,Birthday,Gender1,BloodType,National_Id,Account_Number,Code," +
                "Occupation,Choose_Country,City,Area,Street,Building_Number,Floor,Appartment_Number," +
                "Chronic_Diseases,Current_Medication,Past_Medication,Prescriptions," +
                "Injuries,Surgeries,Height,Weight,SugarLevel,Pressure," +
                "Other_Allergies,Food_Allergies,Medical_Allergies,Description";

            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };

                string pageToken = null;
                int fetched = 0;
                bool moreRecords = true;

                while (moreRecords && fetched < skip + take)
                {
                    var url = BuildApiUrl($"{PatientsEndpoint}?per_page=200&fields={fields}" +
                                         (pageToken != null ? $"&page_token={Uri.EscapeDataString(pageToken)}" : ""));

                    var response = await client.GetAsync(url);
                    var body = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("ImportPatients Zoho fetch failed {Status}: {Body}", (int)response.StatusCode, body);
                        break;
                    }

                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoPatientDto>>(body, options);
                    if (result?.Data == null || !result.Data.Any()) break;

                    foreach (var crm in result.Data)
                    {
                        fetched++;
                        if (fetched <= skip) continue;
                        if (fetched > skip + take) break;

                        try
                        {
                            var (action, _) = await UpsertOnePatientFromCrmAsync(crm);
                            if (action == "CREATED") created++;
                            else if (action == "UPDATED") updated++;
                        }
                        catch (Exception ex)
                        {
                            failed++;
                            _logger.LogError(ex, "ImportPatients failed for ZohoId={ZohoId}", crm.Id);
                        }
                    }

                    pageToken = result.Info?.NextPageToken;
                    moreRecords = result.Info?.MoreRecords ?? false;
                }

                _logger.LogInformation("ImportPatients done — created={C}, updated={U}, failed={F}", created, updated, failed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error in ImportPatientsFromZohoAsync");
                failed++;
            }

            return (created, updated, failed);
        }

        /// <summary>
        /// Upserts a single Zoho patient record into the local DB.
        /// Match priority: Code → Phone_1. Returns ("CREATED"|"UPDATED"|"SKIPPED", patientId).
        /// </summary>
        private async Task<(string Action, int? PatientId)> UpsertOnePatientFromCrmAsync(ZohoPatientDto crm)
        {
            if (string.IsNullOrWhiteSpace(crm.Phone) && string.IsNullOrWhiteSpace(crm.Code))
                return ("SKIPPED", null);

            Patient existingPatient = null;

            // 1. Match by Code
            if (!string.IsNullOrWhiteSpace(crm.Code))
                existingPatient = await _patientRepository
                    .Where(p => p.Code == crm.Code)
                    .FirstOrDefaultAsync();

            // 2. Match by ZohoId
            if (existingPatient == null && !string.IsNullOrWhiteSpace(crm.Id))
                existingPatient = await _patientRepository
                    .Where(p => p.ZohoId == crm.Id)
                    .FirstOrDefaultAsync();

            // 3. Match by Phone
            if (existingPatient == null && !string.IsNullOrWhiteSpace(crm.Phone))
            {
                // Only patient accounts (UserTypeId = 3) count: a doctor/clinic user with the
                // same phone must not hide the patient account.
                var user = await _userRepository
                    .Where(u => u.Phone == crm.Phone.Trim() && u.UserTypeId == 3 && !u.Inactive)
                    .FirstOrDefaultAsync();
                if (user != null)
                    existingPatient = await _patientRepository
                        .Where(p => p.UserId == user.Id)
                        .FirstOrDefaultAsync();
            }

            if (existingPatient == null)
            {
                // CREATE (CreatePatientFromCrmAsync reuses an existing patient user with the
                // same phone instead of inserting a duplicate User row)
                await CreatePatientFromCrmAsync(crm);
                // Fetch the just-created patient to save ZohoId
                var newPatient = string.IsNullOrWhiteSpace(crm.Phone) ? null :
                    await _patientRepository
                        .Where(p => p.User.Phone == crm.Phone.Trim() && p.User.UserTypeId == 3 && !p.User.Inactive)
                        .FirstOrDefaultAsync();
                if (newPatient != null && !string.IsNullOrWhiteSpace(crm.Id))
                {
                    newPatient.ZohoId = crm.Id;
                    _unitOfWork.Commit();
                }
                return ("CREATED", newPatient?.Id);
            }
            else
            {
                // UPDATE
                var user = await _userRepository
                    .Where(u => u.Id == existingPatient.UserId)
                    .FirstOrDefaultAsync();
                if (user != null)
                    await UpdatePatientFromCrmAsync(user, crm);

                // Persist ZohoId + Code
                if (existingPatient.ZohoId != crm.Id || existingPatient.Code != crm.Code)
                {
                    if (!string.IsNullOrWhiteSpace(crm.Id))   existingPatient.ZohoId = crm.Id;
                    if (!string.IsNullOrWhiteSpace(crm.Code)) existingPatient.Code   = crm.Code;
                    _unitOfWork.Commit();
                }
                return ("UPDATED", existingPatient.Id);
            }
        }

        // ═══════════════════════════════════════════════════════════
        // PULL SINGLE  —  Zoho CRM → local DB  (upsert)
        // ═══════════════════════════════════════════════════════════

        /// <inheritdoc />
        public async Task<bool> UpsertPatientFromZohoByPhoneAsync(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            try
            {
                // 1. Fetch from Zoho
                var crmPatient = await PullPatientFromZohoByPhoneAsync(phone.Trim());
                if (crmPatient == null)
                {
                    _logger.LogInformation(
                        "UpsertPatientFromZoho — no CRM record for phone {Phone}", phone);
                    return false;
                }

                // 2. Find or create local user
                var existingUser = _userRepository
                    .Where(u => u.Phone == phone.Trim() && u.UserTypeId == 3 && !u.Inactive)
                    .FirstOrDefault();

                if (existingUser == null)
                    await CreatePatientFromCrmAsync(crmPatient);
                else
                    await UpdatePatientFromCrmAsync(existingUser, crmPatient);

                _unitOfWork.Commit();

                _logger.LogInformation(
                    "UpsertPatientFromZoho — {Action} for phone {Phone}",
                    existingUser == null ? "CREATED" : "UPDATED", phone);
                return true;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                _logger.LogError(ex, "Error in UpsertPatientFromZohoByPhoneAsync for phone {Phone}", phone);
                return false;
            }
        }

        /// <inheritdoc />
        public async Task<(string Action, int? PatientId)> UpsertPatientFromZohoByIdAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                return ("SKIPPED", null);

            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var crm = await FetchPatientByZohoIdAsync(client, zohoId);
                if (crm == null)
                {
                    _logger.LogInformation("UpsertPatientFromZohoById — no CRM record for ZohoId={ZohoId}", zohoId);
                    return ("SKIPPED", null);
                }

                return await UpsertOnePatientFromCrmAsync(crm);
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                _logger.LogError(ex, "Error in UpsertPatientFromZohoByIdAsync ZohoId={ZohoId}", zohoId);
                return ("FAILED", null);
            }
        }

        // ═══════════════════════════════════════════════════════════
        // READ-ONLY from Zoho  (no local DB change)
        // ═══════════════════════════════════════════════════════════

        /// <inheritdoc />
        public async Task<ZohoPatientDto> PullPatientFromZohoByPhoneAsync(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return null;

            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var zohoId = await SearchZohoPatientIdByFieldAsync(client, "Phone_1", phone.Trim())
                          ?? await SearchZohoPatientIdByFieldAsync(client, "Phone", phone.Trim());

                if (string.IsNullOrWhiteSpace(zohoId))
                {
                    _logger.LogInformation("No Zoho patient record for phone {Phone}", phone);
                    return null;
                }

                return await FetchPatientByZohoIdAsync(client, zohoId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PullPatientFromZohoByPhoneAsync phone={Phone}", phone);
                return null;
            }
        }

        /// <inheritdoc />
        public async Task<ZohoPatientDto> PullPatientFromZohoByIdAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                return null;

            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                return await FetchPatientByZohoIdAsync(client, zohoId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PullPatientFromZohoByIdAsync ZohoId={ZohoId}", zohoId);
                return null;
            }
        }

        // ═══════════════════════════════════════════════════════════
        // Local DB upsert helpers
        // ═══════════════════════════════════════════════════════════

        private async Task CreatePatientFromCrmAsync(ZohoPatientDto crm)
        {
            var fullName   = BuildFullName(crm);
            var fullNameAr = BuildFullNameAr(crm);

            // 0. Never create a second patient User for a phone that already has one.
            //    (User exists but has no Patient row → only create the missing Patient.)
            var crmPhone = crm.Phone?.Trim();
            if (!string.IsNullOrWhiteSpace(crmPhone))
            {
                var existingUser = await _userRepository
                    .Where(u => u.Phone == crmPhone && u.UserTypeId == 3 && !u.Inactive)
                    .FirstOrDefaultAsync();
                if (existingUser != null)
                {
                    await UpdatePatientFromCrmAsync(existingUser, crm);
                    _unitOfWork.Commit();
                    return;
                }
            }

            // 1. Create User
            var user = new User
            {
                Phone       = crm.Phone?.Trim(),
                Name        = fullName.Replace('*',' '),
                UserTypeId  = 3,                          // Patient
                IsVerified  = true,
                Inactive    = false,
                CreatedDate = DateTime.UtcNow.AddHours(3),
                Password    = _passwordHasher.HashPassword("123456")
            };
            await _userRepository.AddAsync(user);
            _unitOfWork.Commit();                         // flush to get user.Id

            // 2. Resolve location IDs from bilingual strings
            var cityId    = ResolveCityId(crm.City);
            var areaId    = ResolveAreaId(crm.Area);
            var countryId = ResolveCountryId(crm.Country);

            // 3. Create Patient
            var patient = new Patient
            {
                UserId        = user.Id,
                FullName      = fullName.Replace('*', ' '),
                FullNameAr    = fullNameAr.Replace('*', ' '),
                Birthdate     = ParseDate(crm.Birthday),
                GenderId      = ResolveGenderId(crm.Gender),
                NationalityId = countryId ?? 1,
                CountryId     = countryId,
                CityId        = cityId,
                AreaId        = areaId,
                ProfileStatus = 3,
                CreatedDate   = DateTime.UtcNow.AddHours(3),
                OccupationId  = crm.Occupation,
                Address       = crm.Street,
                BlockNo       = crm.BuildingNumber?.ToString(),
                ApartmentNo   = crm.ApartmentNumber?.ToString(),
                Code          = "PAT-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant(),
            };
            await _patientRepository.AddAsync(patient);
            _unitOfWork.Commit();                         // flush to get patient.Id

            // 4. Medical info + allergies
            await CreateOrUpdateMedicalInfoAsync(patient.Id, crm);
            await UpsertFoodAllergiesAsync(patient.Id, crm.FoodAllergies);
            await UpsertMedicineAllergiesAsync(patient.Id, crm.MedicalAllergies);
        }

        private async Task UpdatePatientFromCrmAsync(User user, ZohoPatientDto crm)
        {
            var patient = await _patientRepository
                .Where(p => p.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (patient == null)
            {
                // User exists but patient profile missing — create it
                var cityId    = ResolveCityId(crm.City);
                var areaId    = ResolveAreaId(crm.Area);
                var countryId = ResolveCountryId(crm.Country);

                patient = new Patient
                {
                    UserId        = user.Id,
                    FullName      = BuildFullName(crm),
                    FullNameAr    = BuildFullNameAr(crm),
                    Birthdate = ParseDate(crm.Birthday),
                    GenderId = ResolveGenderId(crm.Gender),
                    NationalityId = countryId ?? 1,
                    CountryId = countryId,
                    CityId = cityId,
                    AreaId = areaId,
                    ProfileStatus = 3,
                    CreatedDate = DateTime.UtcNow.AddHours(3),
                    OccupationId = crm.Occupation,
                    Address = crm.Street,
                    BlockNo = crm.BuildingNumber?.ToString(),
                    ApartmentNo = crm.ApartmentNumber?.ToString(),
                    Code = "PAT-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant(),
                };
                await _patientRepository.AddAsync(patient);
                _unitOfWork.Commit();
            }
            else
            {
                // Update fields from CRM (only if CRM has a value)
                if (!string.IsNullOrWhiteSpace(crm.FirstName) || !string.IsNullOrWhiteSpace(crm.LastName))
                {
                    patient.FullName   = BuildFullName(crm);
                    patient.FullNameAr = BuildFullNameAr(crm);
                }
                if (!string.IsNullOrWhiteSpace(crm.Birthday))
                    patient.Birthdate = ParseDate(crm.Birthday);
                if (!string.IsNullOrWhiteSpace(crm.Gender))
                    patient.GenderId = ResolveGenderId(crm.Gender);
                if (!string.IsNullOrWhiteSpace(crm.Occupation))
                    patient.OccupationId = crm.Occupation;
                if (!string.IsNullOrWhiteSpace(crm.Street))
                    patient.Address = crm.Street;
                if (crm.BuildingNumber.HasValue)
                    patient.BlockNo     = crm.BuildingNumber.Value.ToString();
                if (crm.ApartmentNumber.HasValue)
                    patient.ApartmentNo = crm.ApartmentNumber.Value.ToString();

                var cityId    = ResolveCityId(crm.City);
                var areaId    = ResolveAreaId(crm.Area);
                var countryId = ResolveCountryId(crm.Country);

                if (cityId.HasValue)    patient.CityId    = cityId;
                if (areaId.HasValue)    patient.AreaId    = areaId;
                if (countryId.HasValue) patient.CountryId = countryId;
            }

            await CreateOrUpdateMedicalInfoAsync(patient.Id, crm);
            await UpsertFoodAllergiesAsync(patient.Id, crm.FoodAllergies);
            await UpsertMedicineAllergiesAsync(patient.Id, crm.MedicalAllergies);
        }

        private async Task CreateOrUpdateMedicalInfoAsync(int patientId, ZohoPatientDto crm)
        {
            var info = await _medicalInfoRepository
                .Where(m => m.PatientId == patientId)
                .FirstOrDefaultAsync();

            if (info == null)
            {
                info = new PatientMedicalInfo { PatientId = patientId };
                await _medicalInfoRepository.AddAsync(info);
            }

            if (!string.IsNullOrWhiteSpace(crm.ChronicDiseases))   info.ChronicDiseases   = crm.ChronicDiseases;
            if (!string.IsNullOrWhiteSpace(crm.CurrentMedication))  info.CurrentMedication = crm.CurrentMedication;
            if (!string.IsNullOrWhiteSpace(crm.PastMedication))     info.PastMedication    = crm.PastMedication;
            if (!string.IsNullOrWhiteSpace(crm.Prescriptions))      info.Prescriptions     = crm.Prescriptions;
            if (!string.IsNullOrWhiteSpace(crm.Injuries))           info.Iinjuries         = crm.Injuries;
            if (!string.IsNullOrWhiteSpace(crm.Surgeries))          info.Surgeries         = crm.Surgeries;
            if (!string.IsNullOrWhiteSpace(crm.SugarLevel))         info.SugarLevel        = crm.SugarLevel;
            if (!string.IsNullOrWhiteSpace(crm.Pressure))           info.Pressure          = crm.Pressure;
            if (!string.IsNullOrWhiteSpace(crm.OtherAllergies))     info.OtherAllergies    = crm.OtherAllergies;
            if (crm.Height.HasValue)  info.Height = (int?)crm.Height;
            if (crm.Weight.HasValue)  info.Weight = (int?)crm.Weight;

            // BloodType — Zoho returns plain value e.g. "A+", match against BloodType.Name
            var bloodTypeId = ResolveBloodTypeId(crm.BloodType);
            if (bloodTypeId.HasValue) info.BloodTypeId = bloodTypeId;
        }

        /// <summary>
        /// Sync food allergies from CRM bilingual list to PatientFoodAllergy junction table.
        /// Parses "Buckwheat/الحنطة السوداء" → looks up FoodAllergy by English name.
        /// </summary>
        private async Task UpsertFoodAllergiesAsync(int patientId, List<string> crmValues)
        {
            if (crmValues == null || crmValues.Count == 0) return;

            var allLookups = _foodAllergyRepository.GetAll().ToList();

            foreach (var value in crmValues.Where(v => !string.IsNullOrWhiteSpace(v)))
            {
                var englishName = ExtractEnglishPart(value);
                var arabicName  = ExtractArabicPart(value);

                // Try to match by English name first, then Arabic name
                var lookup = allLookups.FirstOrDefault(f =>
                    (!string.IsNullOrWhiteSpace(f.Name) &&
                      f.Name.Equals(englishName, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(f.NameAr) && !string.IsNullOrWhiteSpace(arabicName) &&
                      f.NameAr.Equals(arabicName, StringComparison.OrdinalIgnoreCase)));

                if (lookup == null)
                {
                    _logger.LogWarning(
                        "FoodAllergy not found in DB for CRM value '{Value}'", value);
                    continue;
                }

                // Avoid duplicates
                var alreadyExists = _patientFoodAllergyRepository
                    .Where(pf => pf.Patient == patientId && pf.FoodAllergiesId == lookup.Id)
                    .Any();

                if (!alreadyExists)
                    await _patientFoodAllergyRepository.AddAsync(new PatientFoodAllergy
                    {
                        Patient         = patientId,
                        FoodAllergiesId = lookup.Id
                    });
            }
        }

        /// <summary>
        /// Sync medicine allergies from CRM bilingual list to PatientMedicineAllergy junction table.
        /// Parses "Tetracycline/تتراسيكلين" → looks up MedicineAllergy by English name.
        /// </summary>
        private async Task UpsertMedicineAllergiesAsync(int patientId, List<string> crmValues)
        {
            if (crmValues == null || crmValues.Count == 0) return;

            var allLookups = _medicineAllergyRepository.GetAll().ToList();

            foreach (var value in crmValues.Where(v => !string.IsNullOrWhiteSpace(v)))
            {
                var englishName = ExtractEnglishPart(value);
                var arabicName  = ExtractArabicPart(value);

                var lookup = allLookups.FirstOrDefault(m =>
                    (!string.IsNullOrWhiteSpace(m.Name) &&
                      m.Name.Equals(englishName, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(m.NameAr) && !string.IsNullOrWhiteSpace(arabicName) &&
                      m.NameAr.Equals(arabicName, StringComparison.OrdinalIgnoreCase)));

                if (lookup == null)
                {
                    _logger.LogWarning(
                        "MedicineAllergy not found in DB for CRM value '{Value}'", value);
                    continue;
                }

                var alreadyExists = _patientMedicineAllergyRepository
                    .Where(pm => pm.PatientId == patientId && pm.MedicineAllergiesId == lookup.Id)
                    .Any();

                if (!alreadyExists)
                    await _patientMedicineAllergyRepository.AddAsync(new PatientMedicineAllergy
                    {
                        PatientId            = patientId,
                        MedicineAllergiesId  = lookup.Id
                    });
            }
        }

        // ═══════════════════════════════════════════════════════════
        // Location ID resolution  (bilingual string → DB ID)
        // ═══════════════════════════════════════════════════════════

        private int? ResolveCityId(string bilingualCity)
        {
            if (string.IsNullOrWhiteSpace(bilingualCity)) return null;
            var en = ExtractEnglishPart(bilingualCity);
            var ar = ExtractArabicPart(bilingualCity);
            return _cityRepository
                .Where(c => !c.Inactive && (c.Name == en || (ar != null && c.NameAr == ar)))
                .Select(c => (int?)c.Id)
                .FirstOrDefault();
        }

        private int? ResolveAreaId(string bilingualArea)
        {
            if (string.IsNullOrWhiteSpace(bilingualArea)) return null;
            var en = ExtractEnglishPart(bilingualArea);
            var ar = ExtractArabicPart(bilingualArea);
            return _areaRepository
                .Where(a => !a.Inactive && (a.Name == en || (ar != null && a.NameAr == ar)))
                .Select(a => (int?)a.Id)
                .FirstOrDefault();
        }

        private int? ResolveCountryId(string bilingualCountry)
        {
            if (string.IsNullOrWhiteSpace(bilingualCountry)) return null;
            var en = ExtractEnglishPart(bilingualCountry);
            var ar = ExtractArabicPart(bilingualCountry);
            return _countryRepository
                .Where(c => !c.Inactive && (c.Name == en || (ar != null && c.NameAr == ar)))
                .Select(c => (int?)c.Id)
                .FirstOrDefault();
        }

        /// <summary>
        /// Resolves BloodType by its Name (e.g. "A+" from Zoho — no bilingual, just the value).
        /// </summary>
        private int? ResolveBloodTypeId(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            var trimmed = name.Trim();
            var id = _bloodTypeRepository
                .Where(b => b.Name == trimmed)
                .Select(b => (int?)b.Id)
                .FirstOrDefault();
            if (id == null)
                _logger.LogWarning("BloodType not found in DB for CRM value '{Value}'", trimmed);
            return id;
        }

        // ═══════════════════════════════════════════════════════════
        // Mapping helpers  (DB → ZohoPatientDto for push)
        // ═══════════════════════════════════════════════════════════

        private ZohoPatientDto MapToZohoPatientDto(
            Patient patient,
            PatientMedicalInfo medicalInfo,
            List<FoodAllergy> foodAllergies,
            List<MedicineAllergy> medicineAllergies)
        {
            var fullName = patient.FullName ?? patient.User?.Name ?? string.Empty;
            var fullNameAr = patient.FullNameAr ?? string.Empty;

            var nameParts = fullName.Contains('*')
                ? fullName.Split('*', StringSplitOptions.RemoveEmptyEntries)
                : fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var namePartsAr = fullNameAr.Contains('*')
                ? fullNameAr.Split('*', StringSplitOptions.RemoveEmptyEntries)
                : fullNameAr.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return new ZohoPatientDto
            {
                // Name
                FirstName    = nameParts.ElementAtOrDefault(0)?.Trim(),
                MiddleName   = nameParts.ElementAtOrDefault(1)?.Trim(),
                LastName     = nameParts.ElementAtOrDefault(2)?.Trim(),
                FirstNameAr  = namePartsAr.ElementAtOrDefault(0)?.Trim(),
                MiddleNameAr = namePartsAr.ElementAtOrDefault(1)?.Trim(),
                LastNameAr   = namePartsAr.ElementAtOrDefault(2)?.Trim(),

                // Contact
                Phone  = patient.User?.Phone?.Trim(),

                // Personal
                Birthday     = patient.Birthdate != default ? patient.Birthdate.ToString("yyyy-MM-dd") : null,
                Gender       = patient.Gender?.Name,
                PatientNumber= patient.Id,
                Occupation   = patient.OccupationId,

                // Location — bilingual: "English/Arabic"
                Country = BuildBilingualValue(patient.Country?.Name, patient.Country?.NameAr),
                City    = BuildBilingualValue(patient.City?.Name,    patient.City?.NameAr),
                Area    = BuildBilingualValue(patient.Area?.Name,    patient.Area?.NameAr),
                Street  = patient.Address,
                ApartmentNumber = long.TryParse(patient.ApartmentNo, out var apn) ? apn : (long?)null,
                BuildingNumber  = long.TryParse(patient.BlockNo,     out var bno) ? bno : (long?)null,

                // Medical info
                BloodType        = medicalInfo?.BloodType?.Name,
                ChronicDiseases  = medicalInfo?.ChronicDiseases,
                CurrentMedication= medicalInfo?.CurrentMedication,
                PastMedication   = medicalInfo?.PastMedication,
                Prescriptions    = medicalInfo?.Prescriptions,
                Injuries         = medicalInfo?.Iinjuries,
                Surgeries        = medicalInfo?.Surgeries,
                Height           = medicalInfo?.Height,
                Weight           = medicalInfo?.Weight,
                SugarLevel       = medicalInfo?.SugarLevel,
                Pressure         = medicalInfo?.Pressure,
                OtherAllergies   = medicalInfo?.OtherAllergies,

                // Allergies — bilingual: ["Buckwheat/الحنطة السوداء", ...]
                FoodAllergies = foodAllergies?
                    .Select(fa => BuildBilingualValue(fa.Name, fa.NameAr))
                    .Where(v => v != null)
                    .ToList(),

                MedicalAllergies = medicineAllergies?
                    .Select(ma => BuildBilingualValue(ma.Name, ma.NameAr))
                    .Where(v => v != null)
                    .ToList(),

                Code = patient.Code,
            };
        }

        // ═══════════════════════════════════════════════════════════
        // Bilingual string helpers
        // ═══════════════════════════════════════════════════════════

        /// <summary>
        /// Builds "English/Arabic" bilingual string — same algorithm as ZohoRegistrationService.
        /// "Egypt" + "مصر" → "Egypt/مصر"
        /// </summary>
        private static string BuildBilingualValue(string name, string nameAr)
        {
            var en = name?.Trim();
            var ar = nameAr?.Trim();
            if (string.IsNullOrWhiteSpace(en)) return string.IsNullOrWhiteSpace(ar) ? null : ar;
            if (string.IsNullOrWhiteSpace(ar)) return en;
            return $"{en}/{ar}";
        }

        /// <summary>
        /// Extracts the English part from "Egypt/مصر" → "Egypt".
        /// Returns the whole string if no '/' found.
        /// </summary>
        private static string ExtractEnglishPart(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return value;
            var idx = value.IndexOf('/');
            if (idx > 0)
            {
                var part = value.Substring(0, idx).Trim();
                if (!string.IsNullOrWhiteSpace(part)) return part;
            }
            return value.Trim();
        }

        /// <summary>
        /// Extracts the Arabic part from "Egypt/مصر" → "مصر".
        /// Returns null if no '/' found.
        /// </summary>
        private static string ExtractArabicPart(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var idx = value.IndexOf('/');
            if (idx >= 0 && idx < value.Length - 1)
            {
                var part = value.Substring(idx + 1).Trim();
                if (!string.IsNullOrWhiteSpace(part)) return part;
            }
            return null;
        }

        // ═══════════════════════════════════════════════════════════
        // Name / date helpers
        // ═══════════════════════════════════════════════════════════

        private static string BuildFullName(ZohoPatientDto crm)
            => $"{crm.FirstName ?? string.Empty} {crm.MiddleName ?? string.Empty} {crm.LastName ?? string.Empty}".Trim('*');

        private static string BuildFullNameAr(ZohoPatientDto crm)
            => $"{crm.FirstNameAr ?? string.Empty} {crm.MiddleNameAr ?? string.Empty} {crm.LastNameAr ?? string.Empty}".Trim('*');

        private static DateTime ParseDate(string dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr)) return DateTime.MinValue;
            return DateTime.TryParse(dateStr, out var d) ? d : DateTime.MinValue;
        }

        // "Male" → 1, "Female" → 2, null/unknown → 1
        private static int ResolveGenderId(string gender)
        {
            if (string.IsNullOrWhiteSpace(gender)) return 1;
            return gender.Trim().Equals("Female", StringComparison.OrdinalIgnoreCase) ? 2 : 1;
        }

        // ═══════════════════════════════════════════════════════════
        // Push helpers
        // ═══════════════════════════════════════════════════════════

        private async Task<string> PushOnePatientAsync(HttpClient client, ZohoPatientDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Phone)) return null;

            var record  = BuildPatientRecord(dto);

            // Prefer Code as duplicate-check key (stable); fall back to Phone_1
            var dupCheck = !string.IsNullOrWhiteSpace(dto.Code)
                ? new[] { "Code" }
                : new[] { "Phone_1" };

            var payload = JsonSerializer.Serialize(new
            {
                data = new[] { record },
                duplicate_check_fields = dupCheck
            });

            _logger.LogDebug("Pushing patient Code={Code} Area={Area} BuildingNumber={BuildingNumber}",
                dto.Code, dto.Area, dto.BuildingNumber);

            var url     = BuildApiUrl(PatientsEndpoint + UpsertAction);
            var content = new StringContent(payload, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);
            var body     = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Zoho upsert failed — Status:{Status}, Body:{Body}", response.StatusCode, body);
                return null;
            }

            _logger.LogDebug("Zoho upsert response: {Body}", body);

            var result = JsonSerializer.Deserialize<ZohoUpsertResponse>(body);
            return result?.Data?.FirstOrDefault()?.Details?.Id;
        }

        private Dictionary<string, object> BuildPatientRecord(ZohoPatientDto dto)
        {
            var record = new Dictionary<string, object>
            {
                // Name
                ["Account_Name"]  = dto.FirstName ?? string.Empty,
                ["Last_Name"]     = dto.LastName,
                ["Middel_Name"]   = dto.MiddleName,
                ["field"]         = dto.FirstNameAr,
                ["field1"]        = dto.MiddleNameAr,
                ["field2"]        = dto.LastNameAr,
                // Contact
                ["Phone_1"]       = dto.Phone,
                ["Phone"]         = dto.Phone2,
                // Personal
                ["Birthday"]      = dto.Birthday,
                ["Gender1"]       = dto.Gender,
                ["BloodType"]     = dto.BloodType,
                ["National_Id"]   = dto.NationalId,
                ["Account_Number"]= dto.PatientNumber,
                ["Code"]          = dto.Code,
                ["Occupation"]    = dto.Occupation,
                // Location — bilingual
                ["Choose_Country"]     = dto.Country,
                ["City"]               = dto.City,
                ["Area"]               = dto.Area,
                ["Street"]             = dto.Street,
                ["Building_Number"]    = dto.BuildingNumber,
                ["Floor"]              = dto.Floor,
                ["Appartment_Number"]  = dto.ApartmentNumber,
                // Medical
                ["Chronic_Diseases"]   = dto.ChronicDiseases,
                ["Current_Medication"] = dto.CurrentMedication,
                ["Past_Medication"]    = dto.PastMedication,
                ["Prescriptions"]      = dto.Prescriptions,
                ["Injuries"]           = dto.Injuries,
                ["Surgeries"]          = dto.Surgeries,
                ["Height"]             = dto.Height,
                ["Weight"]             = dto.Weight,
                ["SugarLevel"]         = dto.SugarLevel,
                ["Pressure"]           = dto.Pressure,
                ["Other_Allergies"]    = dto.OtherAllergies,
                ["Description"]        = dto.Description,
            };

            // Multiselect — bilingual lists
            if (dto.FoodAllergies?.Count > 0)
                record["Food_Allergies"] = dto.FoodAllergies;

            if (dto.MedicalAllergies?.Count > 0)
                record["Medical_Allergies"] = dto.MedicalAllergies;

            // Remove null values so we don't accidentally wipe existing CRM data
            foreach (var key in record.Keys.Where(k => record[k] == null).ToList())
                record.Remove(key);

            return record;
        }

        // ═══════════════════════════════════════════════════════════
        // Zoho API helpers
        // ═══════════════════════════════════════════════════════════

        private async Task<ZohoPatientDto> FetchPatientByZohoIdAsync(HttpClient client, string zohoId)
        {
            const string fields =
                "id,Account_Name,Last_Name,Middel_Name,field,field1,field2," +
                "Phone_1,Phone,Birthday,Gender1,BloodType,National_Id,Account_Number," +
                "Occupation,Choose_Country,City,Area,Street,Building_Number,Floor,Appartment_Number," +
                "Chronic_Diseases,Current_Medication,Past_Medication,Prescriptions," +
                "Injuries,Surgeries,Height,Weight,SugarLevel,Pressure," +
                "Other_Allergies,Food_Allergies,Medical_Allergies,Description,Record_Image,Account_Type,SpecialityName";

            var url      = BuildApiUrl($"{PatientsEndpoint}/{zohoId}?fields={fields}");
            var response = await client.GetAsync(url);
            var body     = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Zoho fetch patient failed — ZohoId:{ZohoId}, Status:{Status}", zohoId, response.StatusCode);
                return null;
            }

            var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoPatientDto>>(body,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = false });

            return result?.Data?.FirstOrDefault();
        }

        private async Task<string> SearchZohoPatientIdByFieldAsync(
            HttpClient client, string fieldApiName, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            try
            {
                var criteria = $"({fieldApiName}:equals:{value.Trim()})";
                var url      = BuildApiUrl(
                    $"{PatientsEndpoint}/search?criteria={Uri.EscapeDataString(criteria)}&fields=id");

                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode) return null;

                var body = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(body)) return null;

                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoPatientDto>>(body,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = false });

                return result?.Data?.FirstOrDefault()?.Id;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Zoho search failed — field:{Field}, value:{Value}", fieldApiName, value);
                return null;
            }
        }

        // ═══════════════════════════════════════════════════════════
        // Auth & HTTP  (same pattern as ZohoRegistrationService)
        // ═══════════════════════════════════════════════════════════

        private async Task<HttpClient> GetAuthenticatedHttpClientAsync()
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromMinutes(3);
            var token  = await GetAccessTokenAsync();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", token);
            return client;
        }

        private string BuildApiUrl(string endpoint)
        {
            if (string.IsNullOrWhiteSpace(_zohoSettings?.ApiBaseUrl))
                throw new InvalidOperationException("Zoho:ApiBaseUrl is not configured");

            var baseUrl = _zohoSettings.ApiBaseUrl.Trim();
            if (!baseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !baseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                baseUrl = "https://" + baseUrl.TrimStart('/');

            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
                throw new InvalidOperationException($"Invalid Zoho:ApiBaseUrl: '{_zohoSettings.ApiBaseUrl}'");

            if (Uri.TryCreate(endpoint, UriKind.Absolute, out var abs))
                return abs.ToString();

            if (!Uri.TryCreate(baseUri, endpoint.TrimStart('/'), out var full))
                throw new InvalidOperationException($"Cannot build URL for endpoint '{endpoint}'");

            return full.ToString();
        }

        private async Task<string> GetAccessTokenAsync()
        {
            if (_sharedZohoTokenService != null)
                return _lastSharedZohoToken = await _sharedZohoTokenService.GetAccessTokenAsync();

            if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiryTime > DateTime.UtcNow.AddMinutes(5))
                return _accessToken;

            await _tokenLock.WaitAsync();
            try
            {
                if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiryTime > DateTime.UtcNow.AddMinutes(5))
                    return _accessToken;

                if (_tokenRefreshBlockedUntilUtc > DateTime.UtcNow)
                {
                    var wait = (int)Math.Ceiling((_tokenRefreshBlockedUntilUtc - DateTime.UtcNow).TotalSeconds);
                    throw new ApplicationException($"Zoho token refresh rate-limited. Retry after {wait}s.");
                }

                ValidateZohoAuthSettings();
                var authUrl = GetEffectiveAuthUrl();

                for (int attempt = 1; attempt <= 3; attempt++)
                {
                    try
                    {
                        var hc = _httpClientFactory.CreateClient();
                        hc.Timeout = TimeSpan.FromSeconds(30);

                        var req = new HttpRequestMessage(HttpMethod.Post, authUrl)
                        {
                            Content = new FormUrlEncodedContent(new Dictionary<string, string>
                            {
                                { "grant_type",    "refresh_token" },
                                { "client_id",     _zohoSettings.ClientId },
                                { "client_secret", _zohoSettings.ClientSecret },
                                { "refresh_token", _zohoSettings.RefreshToken }
                            })
                        };

                        var resp = await hc.SendAsync(req);
                        var body = await resp.Content.ReadAsStringAsync();

                        if (!resp.IsSuccessStatusCode)
                        {
                            if (resp.StatusCode == System.Net.HttpStatusCode.BadRequest &&
                                body.Contains("too many requests", StringComparison.OrdinalIgnoreCase))
                            {
                                var w = attempt < 3 ? 5 * attempt : 30;
                                _tokenRefreshBlockedUntilUtc = DateTime.UtcNow.AddSeconds(w);
                                if (attempt < 3) { await Task.Delay(TimeSpan.FromSeconds(w)); continue; }
                            }
                            throw new HttpRequestException($"Zoho auth failed ({(int)resp.StatusCode}): {body}");
                        }

                        var token = JsonSerializer.Deserialize<ZohoTokenResponse>(body);
                        if (string.IsNullOrEmpty(token?.AccessToken))
                            throw new InvalidOperationException($"Empty access_token: {body}");

                        _accessToken = token.AccessToken;
                        _tokenExpiryTime = DateTime.UtcNow.AddSeconds(token.ExpiresIn - 300);
                        _tokenRefreshBlockedUntilUtc = DateTime.MinValue;
                        _logger.LogInformation("Zoho token refreshed. Expires: {Expiry}", _tokenExpiryTime);
                        return _accessToken;
                    }
                    catch (TaskCanceledException) when (attempt < 3)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(5 * attempt));
                    }
                }

                throw new ApplicationException("Failed to refresh Zoho token after 3 attempts");
            }
            finally
            {
                _tokenLock.Release();
            }
        }

        private void ValidateZohoAuthSettings()
        {
            var missing = new List<string>();
            if (string.IsNullOrWhiteSpace(_zohoSettings?.ClientId))     missing.Add("Zoho:ClientId");
            if (string.IsNullOrWhiteSpace(_zohoSettings?.ClientSecret)) missing.Add("Zoho:ClientSecret");
            if (string.IsNullOrWhiteSpace(_zohoSettings?.RefreshToken)) missing.Add("Zoho:RefreshToken");
            if (string.IsNullOrWhiteSpace(_zohoSettings?.ApiBaseUrl))   missing.Add("Zoho:ApiBaseUrl");
            if (missing.Count > 0)
                throw new InvalidOperationException("Missing Zoho config: " + string.Join(", ", missing));
        }

        private string GetEffectiveAuthUrl()
        {
            var url = _zohoSettings?.AuthUrl;
            if (string.IsNullOrWhiteSpace(url)) url = "https://accounts.zoho.com/oauth/v2/token";

            if (string.IsNullOrWhiteSpace(_zohoSettings?.ApiBaseUrl) ||
                !Uri.TryCreate(_zohoSettings.ApiBaseUrl, UriKind.Absolute, out var apiUri))
                return url;

            var host     = apiUri.Host.ToLowerInvariant();
            var authHost = host switch
            {
                var h when h.Contains("zohoapis.eu")     => "accounts.zoho.eu",
                var h when h.Contains("zohoapis.in")     => "accounts.zoho.in",
                var h when h.Contains("zohoapis.com.au") => "accounts.zoho.com.au",
                var h when h.Contains("zohoapis.sa")     => "accounts.zoho.sa",
                var h when h.Contains("zohoapis.com")    => "accounts.zoho.com",
                _                                        => null
            };

            return authHost != null ? $"https://{authHost}/oauth/v2/token" : url;
        }

        // ═══════════════════════════════════════════════════════════
        // Private response models
        // ═══════════════════════════════════════════════════════════

        private class ZohoApiResponse<T>
        {
            [JsonPropertyName("data")]
            public List<T> Data { get; set; }

            [JsonPropertyName("info")]
            public ZohoPageInfo Info { get; set; }
        }

        private class ZohoPageInfo
        {
            [JsonPropertyName("more_records")]
            public bool MoreRecords { get; set; }

            [JsonPropertyName("next_page_token")]
            public string NextPageToken { get; set; }
        }

        private class ZohoUpsertResponse
        {
            [JsonPropertyName("data")]
            public List<ZohoUpsertResult> Data { get; set; }
        }

        private class ZohoUpsertResult
        {
            [JsonPropertyName("code")]
            public string Code { get; set; }

            [JsonPropertyName("details")]
            public ZohoUpsertDetails Details { get; set; }
        }

        private class ZohoUpsertDetails
        {
            [JsonPropertyName("id")]
            public string Id { get; set; }
        }

        private class ZohoTokenResponse
        {
            [JsonPropertyName("access_token")]
            public string AccessToken { get; set; }

            [JsonPropertyName("expires_in")]
            public int ExpiresIn { get; set; }
        }
    }
}
