using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Helper.Secuirty;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalamTech.BLL.Enums;
using SalamTech.BLL.Extensions;
using SalamTech.BLL.Interfaces;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.ZohoCRM;
using SalamTech.Repositroy.Base;

namespace SalamTech.BLL.Services
{
    /// <summary>
    /// Fetches PolyClinic owner registration data from Zoho CRM CustomModule1
    /// and persists it to the database (Poly_owner + Poly_info).
    /// Mirrors the pattern used in ZohoRegistrationService / PolyClinicService.
    /// </summary>
    public class ZohoPolyClinicRegistrationService : IZohoPolyClinicRegistrationService
    {
        // Shared singleton token cache: per-instance (scoped) tokens minted a new Zoho token on every request → "too many requests".
        private readonly SalamTech.BLL.Interfaces.IZohoTokenService _sharedZohoTokenService;
        private string _lastSharedZohoToken;
        private readonly ILogger<ZohoPolyClinicRegistrationService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ZohoSettings _zohoSettings;
        private readonly IUserBLL _userBLL;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<SalamTech.Core.Entities.User> _userRepository;
        private readonly IRepository<Poly_owner> _polyOwnerRepository;
        private readonly IRepository<Poly_info> _polyInfoRepository;
        private readonly IRepository<HealthEntity> _healthEntityRepository;
        private readonly IRepository<City> _cityRepository;
        private readonly IRepository<Area> _areaRepository;
        private readonly IRepository<features> _featuresRepository;
        private readonly IRepository<Service> _serviceRepository;
        private readonly IRepository<Insurance_Companies> _insuranceCompaniesRepository;
        private readonly IRepository<HealthEntityPhone> _healthEntityPhoneRepository;
        private readonly IRepository<HealthEntityFeatures> _healthEntityFeaturesRepository;
        private readonly IRepository<HealthEntityService> _healthEntityServiceRepository;
        private readonly IRepository<HealthEntity_InsuranceCompanies> _healthEntityInsuranceCompaniesRepository;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<DoctorDocument> _doctorDocumentRepository;
        private readonly IRepository<DoctorCertificate> _doctorCertificateRepository;
        private readonly IRepository<Specialist> _specialistRepository;
        private readonly IRepository<SeniorityLevel> _seniorityLevelRepository;
        private readonly IRepository<Gender> _genderRepository;
        private readonly IRepository<LegalDocumentType> _legalDocumentTypeRepository;
        private readonly IRepository<DoctorSubSpecialist> _doctorSubSpecialistRepository;
        private readonly IDoctorBLL _doctorBLL;

        // ── Module & field constants ──────────────────────────────────────────────
        private const string Module = "CustomModule1";
        private const string PolyClinicHealthEntityModule = "CustomModule3";
        private const string DoctorPolyClinicModule = "CustomModule4";
        private const string DoctorPolyClinicCertificateModule = "CustomModule9";

        private const string Fields =
            "id," +
            "Full_NameAr," +
            "Name," +
            "Owner," +
            "UserEmail," +
            "PolyPhone," +
            "National_ID_Owner," +
            "Mobile_2," +
            "Password," +
            "Front_National_ID_Owner," +
            "National_ID_Owner1," +
            "Back_National_ID_Owner," +
            "Title_In_English," +
            "Title_In_Arabic," +
            "Commercial_register_number," +
            "Tax_identification_number," +
            "Commercial_register_Photo," +
            "Tax_identification_Photo," +
            "StatusPoly";

        private const string PolyClinicHealthEntityFields =
            "id," +
            "Address," +
            "Another_Phone_Number," +
            "Another_Phone_Number2," +
            "Apartment_Number," +
            "ApartmentNo," +
            "AreaName," +
            "AreaName1," +
            "Building_Number1," +
            "Building_Number," +
            "City," +
            "Record_Image," +
            "Owner," +
            "Code," +
            "Connected_To__s," +
            "E_mail," +
            "Email," +
            "Feature," +
            "Floor_Number," +
            "Insurance_Companies," +
            "Insurance_Companies1," +
            "Phone_Number1," +
            "Phone_Number_2," +
            "Phone_Number_3," +
            "PolyClinic," +
            "Name," +
            "Secondary_Email," +
            "Service," +
            "Street," +
            "HealthEntity_Name_Arabic";

        private const string DoctorPolyClinicFields =
            "id," +
            "Code," +
            "PolyClinic," +
            "Name," +
            "First_Name_Arabic," +
            "Middel_Name," +
            "Middel_Name_Arabic," +
            "Last_Name1," +
            "Last_Name," +
            "Last_Name_Arabic," +
            "NickName_English," +
            "NickName_Arabic," +
            "National_ID2," +
            "Phone," +
            "PhoneNumber," +
            "Email," +
            "Email_1," +
            "GenderName," +
            "SpecialityName," +
            "Seniority_Level," +
            "Doctor_Stage," +
            "Doctor_Info," +
            "Doctor_Info_Arabic," +
            "Syndicate_ID1," +
            "License_Number1," +
            "BirthDay1," +
            "BirthDay," +
            "BirthDay65," +
            "Subspecialties1," +
            "Subspecialties," +
            "Password," +
            "Record_Image," +
            "National_ID_Front," +
            "National_ID_Back," +
            "Syndicate," +
            "Medical_License_or_Clinic_License_Photo1," +
            "Clinic_License_Photo," +
            "Approvel," +
            "Certificate_Photo," +
            "CertificateTitle," +
            "CertificateTitle_Arabic," +
            "CertificateDescription," +
            "CertificateDescription_Arabic," +
            "CertificateYear";

        private const string DoctorPolyClinicCertificateFields =
            "id," +
            "Code," +
            "Name," +
            "Certificate_Description_Arabic," +
            "Certificate_Photo," +
            "Owner," +
            "Connected_To__s," +
            "Email," +
            "Secondary_Email," +
            "Poly_Doctor," +
            "PolyClinic_Name," +
            "Record_Image," +
            "Year," +
            "field," +
            "field1," +
            "field2";

        // ── Token cache (shared across instances of this service) ─────────────────
        private static string _sharedAccessToken;
        private static DateTime _sharedTokenExpiryTime;
        private static DateTime _sharedLastTokenRefreshTime = DateTime.MinValue;
        private static DateTime _sharedTokenRefreshBlockedUntilUtc = DateTime.MinValue;
        private static readonly SemaphoreSlim _tokenSemaphore = new SemaphoreSlim(1, 1);
        private static readonly JsonSerializerOptions ZohoPayloadJsonOptions = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        // ─────────────────────────────────────────────────────────────────────────

        public ZohoPolyClinicRegistrationService(
            ILogger<ZohoPolyClinicRegistrationService> logger,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IOptions<ZohoSettings> zohoOptions,
            IUserBLL userBLL,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork,
            IRepository<SalamTech.Core.Entities.User> userRepository,
            IRepository<Poly_owner> polyOwnerRepository,
            IRepository<Poly_info> polyInfoRepository,
            IRepository<HealthEntity> healthEntityRepository,
            IRepository<City> cityRepository,
            IRepository<Area> areaRepository,
            IRepository<features> featuresRepository,
            IRepository<Service> serviceRepository,
            IRepository<Insurance_Companies> insuranceCompaniesRepository,
            IRepository<HealthEntityPhone> healthEntityPhoneRepository,
            IRepository<HealthEntityFeatures> healthEntityFeaturesRepository,
            IRepository<HealthEntityService> healthEntityServiceRepository,
            IRepository<HealthEntity_InsuranceCompanies> healthEntityInsuranceCompaniesRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<DoctorDocument> doctorDocumentRepository,
            IRepository<DoctorCertificate> doctorCertificateRepository,
            IRepository<Specialist> specialistRepository,
            IRepository<SeniorityLevel> seniorityLevelRepository,
            IRepository<Gender> genderRepository,
            IRepository<LegalDocumentType> legalDocumentTypeRepository,
            IRepository<DoctorSubSpecialist> doctorSubSpecialistRepository,
            IDoctorBLL doctorBLL
            , SalamTech.BLL.Interfaces.IZohoTokenService sharedZohoTokenService = null)
        {
            _sharedZohoTokenService = sharedZohoTokenService;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _zohoSettings = zohoOptions?.Value ?? new ZohoSettings();
            _userBLL = userBLL;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _polyOwnerRepository = polyOwnerRepository;
            _polyInfoRepository = polyInfoRepository;
            _healthEntityRepository = healthEntityRepository;
            _cityRepository = cityRepository;
            _areaRepository = areaRepository;
            _featuresRepository = featuresRepository;
            _serviceRepository = serviceRepository;
            _insuranceCompaniesRepository = insuranceCompaniesRepository;
            _healthEntityPhoneRepository = healthEntityPhoneRepository;
            _healthEntityFeaturesRepository = healthEntityFeaturesRepository;
            _healthEntityServiceRepository = healthEntityServiceRepository;
            _healthEntityInsuranceCompaniesRepository = healthEntityInsuranceCompaniesRepository;
            _doctorRepository = doctorRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _doctorDocumentRepository = doctorDocumentRepository;
            _doctorCertificateRepository = doctorCertificateRepository;
            _specialistRepository = specialistRepository;
            _seniorityLevelRepository = seniorityLevelRepository;
            _genderRepository = genderRepository;
            _legalDocumentTypeRepository = legalDocumentTypeRepository;
            _doctorSubSpecialistRepository = doctorSubSpecialistRepository;
            _doctorBLL = doctorBLL;
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // Public interface methods
        // ═══════════════════════════════════════════════════════════════════════════

        /// <inheritdoc />
        public async Task<ZohoPolyClinicOwnerRegistrationDto> GetPolyClinicRegistrationByZohoIdAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                _logger.LogWarning("GetPolyClinicRegistrationByZohoIdAsync called with empty zohoId.");
                return null;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var url = BuildApiUrl($"{Module}/{zohoId}?fields={Uri.EscapeDataString(Fields)}");
                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "Failed to fetch PolyClinic registration from Zoho. ZohoId: {ZohoId}, Status: {Status}, Body: {Body}",
                        zohoId, response.StatusCode,
                        responseContent?.Length > 800 ? responseContent.Substring(0, 800) + "..." : responseContent);
                    return null;
                }

                if (string.IsNullOrWhiteSpace(responseContent))
                {
                    _logger.LogError("Empty JSON response returned from Zoho for PolyClinic registration. ZohoId: {ZohoId}", zohoId);
                    return null;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoSingleRecordResponse<ZohoPolyClinicOwnerRegistrationDto>>(responseContent, options);
                return result?.Data?.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching PolyClinic registration from Zoho. ZohoId: {ZohoId}", zohoId);
                return null;
            }
        }

        /// <inheritdoc />
        public async Task<PolyClinicOwnerRegistrationResultDto> CreateOrUpdatePolyClinicFromZohoAsync(string zohoId)
        {
            var record = await GetPolyClinicRegistrationByZohoIdAsync(zohoId);
            if (record == null)
            {
                _logger.LogWarning("CreateOrUpdatePolyClinicFromZohoAsync: Zoho record not found. ZohoId={ZohoId}", zohoId);
                return null;
            }

            try
            {
                _logger.LogInformation("═══════════════════════════════════════════════════════════");
                _logger.LogInformation("START: PolyClinic Registration Import Workflow for ZohoId={ZohoId}", zohoId);
                _logger.LogInformation("═══════════════════════════════════════════════════════════");

                // ───────────────────────────────────────────────────────────────────
                // STEP 1: Extract and validate user fields from Zoho
                // ───────────────────────────────────────────────────────────────────
                _logger.LogInformation("STEP 1: Extracting user fields from Zoho record");
                var userPhone = FirstNonEmpty(record.PolyPhone, record.Mobile2);
                var userEmail = record.UserEmail;
                var userName = FirstNonEmpty(record.Name, record.TitleInEnglish, "PolyClinic");
                var password = string.IsNullOrWhiteSpace(record.Password) ? GenerateTempPassword() : record.Password;

                _logger.LogInformation(
                    "  → User Fields Mapped: Name={Name}, Phone={Phone}, Email={Email}, UserTypeId=4",
                    userName, userPhone, userEmail);

                if (string.IsNullOrWhiteSpace(userPhone))
                    throw new InvalidOperationException("Phone is required to create a User for PolyClinic registration.");

                // ───────────────────────────────────────────────────────────────────
                // STEP 2: Download all images from Zoho to blob storage
                // ───────────────────────────────────────────────────────────────────
                _logger.LogInformation("STEP 2: Downloading images from Zoho to blob storage");
                var downloadedImages = await DownloadAllImagesAsync(record);
                
                if (downloadedImages.Any())
                {
                    _logger.LogInformation("  ✓ Downloaded {ImageCount} images:", downloadedImages.Count);
                    foreach (var img in downloadedImages)
                        _logger.LogInformation("    - {FieldName} → {BlobPath}", img.Key, img.Value);
                }
                else
                {
                    _logger.LogWarning("  ⚠ No images were downloaded from Zoho");
                }

                // ───────────────────────────────────────────────────────────────────
                // STEP 3: Create or update User (UserTypeId=4 for PolyClinic)
                // ───────────────────────────────────────────────────────────────────
                _logger.LogInformation("STEP 3: Creating/updating User in database");
                var user = await _userRepository.GetAsync(x => x.Phone == userPhone && x.UserTypeId == 4);

                if (user == null)
                {
                    _logger.LogInformation("  → User with Phone={Phone} not found; creating new User", userPhone);
                    var createResult = await _userBLL.Create(new CreateUserDto
                    {
                        Name = userName,
                        Phone = userPhone,
                        Email = userEmail,
                        Password = password,
                        UserTypeId = 4
                    }, true);

                    if (createResult == null || !createResult.Success || createResult.Data == null)
                        throw new Exception(createResult?.Message ?? "Failed to create User for PolyClinic registration.");

                    user = await _userRepository.GetByIdAsync(createResult.Data.Id);
                    if (user == null)
                        throw new Exception("Created User not found after create operation.");
                    
                    _logger.LogInformation("  ✓ Created new User with UserId={UserId}", user.Id);
                }
                else
                {
                    _logger.LogInformation("  → User with Phone={Phone} found; updating existing UserId={UserId}", userPhone, user.Id);
                }

                // Keep user data up to date
                user.Name = userName;
                user.Phone = userPhone;
                if (!string.IsNullOrWhiteSpace(userEmail))
                    user.Email = userEmail;
                user.UserTypeId = 4;
                user.Inactive = false;
                if (!string.IsNullOrWhiteSpace(password))
                    user.Password = _passwordHasher.HashPassword(password);

                // ───────────────────────────────────────────────────────────────────
                // STEP 4: Create or update Poly_owner (clinic owner/admin)
                // ───────────────────────────────────────────────────────────────────
                _logger.LogInformation("STEP 4: Creating/updating Poly_owner (PolyClinic Admin)");
                var owner = await _polyOwnerRepository.GetAsync(x => x.UserID == user.Id);

                var frontIdImagePath = GetImagePath(downloadedImages, "Front_National_ID_Owner");
                var backIdImagePath = GetImagePath(downloadedImages, "Back_National_ID_Owner");

                if (owner == null)
                {
                    _logger.LogInformation("  → Poly_owner not found for UserId={UserId}; creating new record", user.Id);
                    owner = new Poly_owner
                    {
                        UserID = user.Id,
                        UserType = 4,
                        Name = record.Name,
                        NameAr = record.FullNameAr,
                        IdNumber = record.NationalIdOwner,
                        Email = userEmail,
                        Phone = record.PolyPhone,
                        Mobile1 = FirstNonEmpty(record.PolyPhone, record.Mobile2),
                        Mobile2 = record.Mobile2,
                        IdImageFront = frontIdImagePath,
                        IdImageBack = backIdImagePath,
                        Inactive = false,
                        IsDeleted = false
                    };
                    await _polyOwnerRepository.AddAsync(owner);
                    _logger.LogInformation("  ✓ Created new Poly_owner with Name={Name}, IdNumber={IdNumber}",
                        owner.Name, owner.IdNumber);
                }
                else
                {
                    _logger.LogInformation("  → Poly_owner found (OwnerId={OwnerId}); updating existing record", owner.Id);
                    owner.Name = record.Name;
                    owner.NameAr = record.FullNameAr;
                    owner.IdNumber = record.NationalIdOwner;
                    owner.Email = userEmail;
                    owner.Phone = record.PolyPhone;
                    owner.Mobile1 = FirstNonEmpty(record.PolyPhone, record.Mobile2);
                    owner.Mobile2 = record.Mobile2;
                    owner.UserType = 4;

                    if (!string.IsNullOrWhiteSpace(frontIdImagePath))
                        owner.IdImageFront = frontIdImagePath;

                    if (!string.IsNullOrWhiteSpace(backIdImagePath))
                        owner.IdImageBack = backIdImagePath;
                }

                _unitOfWork.Commit();
                _logger.LogInformation("  ✓ Poly_owner saved (OwnerId={OwnerId})", owner.Id);

                // ───────────────────────────────────────────────────────────────────
                // STEP 5: Create or update Poly_info (clinic info)
                // ───────────────────────────────────────────────────────────────────
                _logger.LogInformation("STEP 5: Creating/updating Poly_info (Clinic Information)");

                // ── Deduplication: check by ZohoId first, then by Code (Guid), then by OwnerID ──
                var infoByZohoId = await _polyInfoRepository.GetAsync(x => x.ZohoId == record.Id);
                if (infoByZohoId != null)
                {
                    _logger.LogInformation(
                        "  ⚠ Poly_info with ZohoId={ZohoId} already exists (InfoId={InfoId}). Updating fields.",
                        record.Id, infoByZohoId.Id);

                    infoByZohoId.Name = record.TitleInEnglish;
                    infoByZohoId.NameAr = record.TitleInArabic;
                    infoByZohoId.CommercialRecNo = record.CommercialRegisterNumber;
                    infoByZohoId.TaxCertificateNo = record.TaxIdentificationNumber;

                    var commPhoto1 = GetImagePath(downloadedImages, "Commercial_register_Photo");
                    var taxPhoto1  = GetImagePath(downloadedImages, "Tax_identification_Photo");
                    if (!string.IsNullOrWhiteSpace(commPhoto1)) infoByZohoId.TaxCertificateImage1 = commPhoto1;
                    if (!string.IsNullOrWhiteSpace(taxPhoto1))  infoByZohoId.TaxCertificateImage2 = taxPhoto1;

                    var statusByZohoId = MapZohoStatusToPolyInfoStatus(record.StatusPoly);
                    if (statusByZohoId.HasValue) infoByZohoId.Status = statusByZohoId;

                    _unitOfWork.Commit();

                    return new PolyClinicOwnerRegistrationResultDto
                    {
                        UserId = user.Id,
                        OwnerId = owner.Id,
                        InfoId = infoByZohoId.Id,
                        ZohoId = record.Id,
                        SavedImages = downloadedImages,
                        IsNew = false
                    };
                }

                // Also check by Code if the owner's existing Poly_info has a non-empty Code
                var infoByOwner = await _polyInfoRepository.GetAsync(x => x.OwnerID == owner.Id);
                if (infoByOwner != null && infoByOwner.Code != Guid.Empty)
                {
                    _logger.LogInformation(
                        "  ⚠ Poly_info with Code={Code} already exists for OwnerId={OwnerId} (InfoId={InfoId}). Updating fields.",
                        infoByOwner.Code, owner.Id, infoByOwner.Id);

                    if (string.IsNullOrWhiteSpace(infoByOwner.ZohoId))
                        infoByOwner.ZohoId = record.Id;

                    infoByOwner.Name = record.TitleInEnglish;
                    infoByOwner.NameAr = record.TitleInArabic;
                    infoByOwner.CommercialRecNo = record.CommercialRegisterNumber;
                    infoByOwner.TaxCertificateNo = record.TaxIdentificationNumber;

                    var commPhoto2 = GetImagePath(downloadedImages, "Commercial_register_Photo");
                    var taxPhoto2  = GetImagePath(downloadedImages, "Tax_identification_Photo");
                    if (!string.IsNullOrWhiteSpace(commPhoto2)) infoByOwner.TaxCertificateImage1 = commPhoto2;
                    if (!string.IsNullOrWhiteSpace(taxPhoto2))  infoByOwner.TaxCertificateImage2 = taxPhoto2;

                    var statusByOwner = MapZohoStatusToPolyInfoStatus(record.StatusPoly);
                    if (statusByOwner.HasValue) infoByOwner.Status = statusByOwner;

                    _unitOfWork.Commit();

                    return new PolyClinicOwnerRegistrationResultDto
                    {
                        UserId = user.Id,
                        OwnerId = owner.Id,
                        InfoId = infoByOwner.Id,
                        ZohoId = record.Id,
                        SavedImages = downloadedImages,
                        IsNew = false
                    };
                }

                var commercialRegisterPhoto = GetImagePath(downloadedImages, "Commercial_register_Photo");
                var taxIdentificationPhoto = GetImagePath(downloadedImages, "Tax_identification_Photo");

                _logger.LogInformation("  → No existing Poly_info found; creating new record");
                var info = new Poly_info
                {
                    ZohoId = record.Id,
                    Name = record.TitleInEnglish,
                    NameAr = record.TitleInArabic,
                    CommercialRecNo = record.CommercialRegisterNumber,
                    TaxCertificateNo = record.TaxIdentificationNumber,
                    TaxCertificateImage1 = commercialRegisterPhoto,
                    TaxCertificateImage2 = taxIdentificationPhoto,
                    OwnerID = owner.Id,
                    Code = Guid.NewGuid(),
                        Status = MapZohoStatusToPolyInfoStatus(record.StatusPoly),
                        Inactive = false,
                    IsDeleted = false
                };
                await _polyInfoRepository.AddAsync(info);
                _logger.LogInformation("  ✓ Created new Poly_info with Name={Name} ({NameAr}), Code={Code}, CommercialNo={CommercialNo}",
                    info.Name, info.NameAr, info.Code, info.CommercialRecNo);

                _unitOfWork.Commit();
                _logger.LogInformation("  ✓ Poly_info saved (InfoId={InfoId})", info.Id);

                return new PolyClinicOwnerRegistrationResultDto
                {
                    UserId = user.Id,
                    OwnerId = owner.Id,
                    InfoId = info.Id,
                    ZohoId = record.Id,
                    SavedImages = downloadedImages,
                    IsNew = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ ERROR creating/updating PolyClinic from Zoho. ZohoId={ZohoId}", zohoId);
                throw;
            }
            finally
            {
                _logger.LogInformation("═══════════════════════════════════════════════════════════");
                _logger.LogInformation("END: PolyClinic Registration Import Workflow");
                _logger.LogInformation("═══════════════════════════════════════════════════════════");
            }
        }

        /// <inheritdoc />
        public async Task<ZohoPolyClinicHealthEntityDto> GetPolyClinicHealthEntityByZohoIdAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                _logger.LogWarning("GetPolyClinicHealthEntityByZohoIdAsync called with empty zohoId.");
                return null;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var url = BuildApiUrl($"{PolyClinicHealthEntityModule}/{zohoId}?fields={Uri.EscapeDataString(PolyClinicHealthEntityFields)}");
            var response = await client.GetAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Failed to fetch PolyClinic HealthEntity from Zoho. ZohoId: {ZohoId}, Status: {Status}, Body: {Body}",
                    zohoId, response.StatusCode,
                    responseContent?.Length > 800 ? responseContent.Substring(0, 800) + "..." : responseContent);
                return null;
            }

            if (string.IsNullOrWhiteSpace(responseContent))
            {
                _logger.LogError("Empty JSON response returned from Zoho for PolyClinic HealthEntity. ZohoId: {ZohoId}", zohoId);
                return null;
            }

            var result = JsonSerializer.Deserialize<ZohoSingleRecordResponse<ZohoPolyClinicHealthEntityDto>>(
                responseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = false });

            return result?.Data?.FirstOrDefault();
        }

        /// <inheritdoc />
        public async Task<PolyClinicHealthEntityCreateResultDto> CreateHealthEntityFromPolyClinicModuleAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                throw new ArgumentException("ZohoId is required", nameof(zohoId));

            var dto = await GetPolyClinicHealthEntityByZohoIdAsync(zohoId);
            if (dto == null)
                return null;

            // ── Deduplication: check by ZohoRecordId OR by Code (Zoho Code field) ─
            var zohoCode = dto.Code?.Trim();
            var hasZohoCodeGuid = Guid.TryParse(zohoCode, out var zohoCodeGuid);

            // Dedup priority:
            // 1) Exact ZohoRecordId match
            // 2) Exact local Guid Code match (parsed from Zoho Code)
            // 3) Legacy string fallback for existing records saved as string representations
            var existingEntity = await _healthEntityRepository.GetAsync(x => x.ZohoRecordId == zohoId);

            if (existingEntity == null && hasZohoCodeGuid)
            {
                existingEntity = await _healthEntityRepository.GetAsync(x => x.Code == zohoCodeGuid);
            }

            if (existingEntity == null && !string.IsNullOrWhiteSpace(zohoCode))
            {
                existingEntity = _healthEntityRepository.GetAll()
                    .FirstOrDefault(x => x.Code.ToString() == zohoCode);
            }

            if (existingEntity != null)
            {
                var updatedLogo = await UpdateExistingHealthEntityFromZohoAsync(existingEntity, dto, zohoId, null);

                _logger.LogInformation(
                    "HealthEntity already exists (HealthEntityId={HealthEntityId}, ZohoId={ZohoId}, Code={Code}). Updated existing record.",
                    existingEntity.Id, zohoId, zohoCode);

                return new PolyClinicHealthEntityCreateResultDto
                {
                    HealthEntityId = existingEntity.Id,
                    HealthEntityTypeId = existingEntity.HealthEntityTypeId,
                    IsNew = false,
                    Logo = updatedLogo ?? existingEntity.Logo
                };
            }

            // ── Resolve Poly_info (PolyClinic owner link) ────────────────────────
            // Try by ZohoId first, then by Code (in case Poly_info.Code GUID matches dto.Code)
            var polyClinicLookupId = ExtractLookupId(dto.PolyClinic);
            Poly_info polyInfo = null;
            if (!string.IsNullOrWhiteSpace(polyClinicLookupId))
            {
                polyInfo = await _polyInfoRepository.GetAsync(x => x.ZohoId == polyClinicLookupId);
            }

            if (polyInfo == null && hasZohoCodeGuid)
            {
                polyInfo = await _polyInfoRepository.GetAsync(x => x.Code == zohoCodeGuid);
            }

            // ── Deduplication: by linked Poly_info + HealthEntityTypeId=6 ─────────
            if (polyInfo != null)
            {
                var existingByPolyInfo = await _healthEntityRepository.GetAsync(
                    x => x.Poly_infoID == polyInfo.Id && x.HealthEntityTypeId == 6);

                if (existingByPolyInfo != null)
                {
                    var updatedLogo = await UpdateExistingHealthEntityFromZohoAsync(existingByPolyInfo, dto, zohoId, polyInfo);

                    _logger.LogInformation(
                        "HealthEntity with Poly_infoID={Poly_infoID} and TypeId=6 already exists (HealthEntityId={HealthEntityId}). Updated existing record.",
                        polyInfo.Id, existingByPolyInfo.Id);

                    return new PolyClinicHealthEntityCreateResultDto
                    {
                        HealthEntityId = existingByPolyInfo.Id,
                        HealthEntityTypeId = existingByPolyInfo.HealthEntityTypeId,
                        IsNew = false,
                        Logo = updatedLogo ?? existingByPolyInfo.Logo
                    };
                }
            }

            var cityName = FirstNonEmpty(ConvertZohoValueToString(dto.City));
            var areaName = FirstNonEmpty(ConvertZohoValueToString(dto.AreaName1), ConvertZohoValueToString(dto.AreaName));
            var cityId = await ResolveCityIdByNameAsync(cityName);
            var areaId = await ResolveAreaIdByNameAsync(areaName, cityId);

            var logoPath = await TryDownloadSingleImageFromFieldAsync(
                zohoId, "Record_Image", dto.RecordImage, PolyClinicHealthEntityModule);

            var healthEntity = new HealthEntity
            {
                HealthEntityTypeId = 6,
                Name = FirstNonEmpty(dto.Name),
                NameAr = FirstNonEmpty(dto.HealthEntityNameArabic),
                Logo = logoPath,
                Email = FirstNonEmpty(dto.Email, dto.EMail, dto.SecondaryEmail),
                CountryId = 1,
                CityId = cityId,
                AreaId = areaId,
                Address = FirstNonEmpty(dto.Address),
                BlockNo = FirstNonEmpty(dto.BuildingNumber, ConvertZohoValueToString(dto.BuildingNumber1)),
                FloorNo = ParseNullableInt(ConvertZohoValueToString(dto.FloorNumber)),
                ApartmentNo = FirstNonEmpty(dto.ApartmentNo, ConvertZohoValueToString(dto.ApartmentNumber)),
                Street = FirstNonEmpty(dto.Street),
                Poly_infoID = polyInfo?.Id,
                Inactive = false,
                IsApproved = true,
                CreatedDate = DateTime.UtcNow,
                ZohoRecordId = zohoId
            };

            var phones = new[] { dto.PhoneNumber1, dto.PhoneNumber2, dto.PhoneNumber3, dto.AnotherPhoneNumber, dto.AnotherPhoneNumber2 }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var phone in phones)
            {
                healthEntity.HealthEntityPhones.Add(new HealthEntityPhone { Phone = phone });
            }

            var featureNames = ExtractZohoValuesAsStrings(dto.Feature);
            var featureIds = await ResolveFeatureIdsByNamesAsync(featureNames);
            foreach (var featureId in featureIds)
            {
                healthEntity.HealthEntityFeatures.Add(new HealthEntityFeatures { featureID = featureId });
            }

            var serviceNames = ExtractZohoValuesAsStrings(dto.Service);
            var serviceIds = await ResolveServiceIdsByNamesAsync(serviceNames);
            foreach (var serviceId in serviceIds)
            {
                healthEntity.HealthEntityServices.Add(new HealthEntityService { ClinicServiceId = serviceId });
            }

            await _healthEntityRepository.AddAsync(healthEntity);
            _unitOfWork.Commit();

            var insuranceNames = ExtractZohoValuesAsStrings(dto.InsuranceCompanies);
            if (!insuranceNames.Any() && !string.IsNullOrWhiteSpace(dto.InsuranceCompaniesText))
                insuranceNames = SplitCsvToList(dto.InsuranceCompaniesText);

            var insuranceIds = await ResolveInsuranceIdsByNamesAsync(insuranceNames);
            foreach (var insuranceId in insuranceIds)
            {
                await _healthEntityInsuranceCompaniesRepository.AddAsync(new HealthEntity_InsuranceCompanies
                {
                    HealthEntityID = healthEntity.Id,
                    InsCompanyID = insuranceId
                });
            }

            if (insuranceIds.Any())
                _unitOfWork.Commit();

            _logger.LogInformation("Created HealthEntity {HealthEntityId} from Zoho CustomModule3 record {ZohoId}. PolyInfoId={PolyInfoId}",
                healthEntity.Id, zohoId, healthEntity.Poly_infoID);

            return new PolyClinicHealthEntityCreateResultDto
            {
                HealthEntityId = healthEntity.Id,
                HealthEntityTypeId = healthEntity.HealthEntityTypeId,
                IsNew = true,
                Logo = healthEntity.Logo
            };
        }

        /// <inheritdoc />
        public async Task<ZohoPolyClinicDoctorDto> GetPolyClinicDoctorByZohoIdAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                _logger.LogWarning("GetPolyClinicDoctorByZohoIdAsync called with empty zohoId.");
                return null;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var url = BuildApiUrl($"{DoctorPolyClinicModule}/{zohoId}?fields={Uri.EscapeDataString(DoctorPolyClinicFields)}");
            var response = await client.GetAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Failed to fetch PolyClinic doctor from Zoho. ZohoId: {ZohoId}, Status: {Status}, Body: {Body}",
                    zohoId, response.StatusCode,
                    responseContent?.Length > 800 ? responseContent.Substring(0, 800) + "..." : responseContent);
                return null;
            }

            if (string.IsNullOrWhiteSpace(responseContent))
            {
                _logger.LogError("Empty JSON response returned from Zoho for PolyClinic doctor. ZohoId: {ZohoId}", zohoId);
                return null;
            }

            var result = JsonSerializer.Deserialize<ZohoSingleRecordResponse<ZohoPolyClinicDoctorDto>>(
                responseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = false });

            return result?.Data?.FirstOrDefault();
        }

        /// <inheritdoc />
        public async Task<PolyClinicDoctorCreateResultDto> CreateDoctorToPolyClinicFromZohoAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                throw new ArgumentException("ZohoId is required", nameof(zohoId));

            var zohoDoctor = await GetPolyClinicDoctorByZohoIdAsync(zohoId);
            if (zohoDoctor == null)
                return null;

            var polyClinicLookupId = ExtractLookupId(zohoDoctor.PolyClinic);
            if (string.IsNullOrWhiteSpace(polyClinicLookupId))
                throw new InvalidOperationException("PolyClinic lookup is required in Zoho CustomModule4 record.");

            var clinic = await _healthEntityRepository.GetAsync(x => x.ZohoRecordId == polyClinicLookupId);
            if (clinic == null)
                throw new InvalidOperationException($"Clinic not found for PolyClinic lookup id '{polyClinicLookupId}'.");

            var clinicId = clinic.Id;

            if (!clinic.Poly_infoID.HasValue)
                throw new InvalidOperationException($"Clinic '{clinicId}' is not linked to Poly_info.");

            var polyInfo = await _polyInfoRepository.GetByIdAsync(clinic.Poly_infoID.Value);
            if (polyInfo == null)
                throw new InvalidOperationException($"Poly_info '{clinic.Poly_infoID.Value}' not found for clinic '{clinicId}'.");

            var owner = await _polyOwnerRepository.GetByIdAsync(polyInfo.OwnerID);
            if (owner == null)
                throw new InvalidOperationException($"Poly_owner '{polyInfo.OwnerID}' not found for clinic '{clinicId}'.");

            if (owner.UserID <= 0)
                throw new InvalidOperationException($"Poly_owner '{owner.Id}' does not have a valid UserID.");

            var user = await _userRepository.GetByIdAsync(owner.UserID);
            if (user == null)
                throw new InvalidOperationException($"Owner user '{owner.UserID}' was not found.");

            var downloadedImages = await DownloadAllDoctorPolyClinicImagesAsync(zohoId, zohoDoctor);
            var normalizedZohoCode = zohoDoctor.Code?.Trim();

            var doctor = await _doctorRepository.GetAsync(d => d.ZohoId == zohoId);
            if (doctor == null && !string.IsNullOrWhiteSpace(normalizedZohoCode))
                doctor = await _doctorRepository.GetAsync(d => d.Code == normalizedZohoCode);

            if (doctor == null)
                doctor = await _doctorRepository.GetAsync(d => d.UserId == user.Id);

            var specialistId = await ResolveSpecialistIdByNameAsync(zohoDoctor.SpecialityName);
            var seniorityLevelId = await ResolveSeniorityLevelIdByNameAsync(zohoDoctor.SeniorityLevel);
            var genderId = await ResolveGenderIdByNameAsync(zohoDoctor.GenderName);
            var subSpecialistIds = await ResolveSubSpecialistIdsByNamesAsync(zohoDoctor.SubspecialtiesMulti, zohoDoctor.SubspecialtiesSingle);

            var profileDto = new createProfileDto
            {
                FirstName = FirstNonEmpty(zohoDoctor.FirstName, "Doctor"),
                FirstNameAr = FirstNonEmpty(zohoDoctor.FirstNameArabic, zohoDoctor.FirstName, "Doctor"),
                MiddelName = FirstNonEmpty(zohoDoctor.MiddelName, "NA"),
                MiddelNameAr = FirstNonEmpty(zohoDoctor.MiddelNameArabic, zohoDoctor.MiddelName, "NA"),
                LastName = FirstNonEmpty(zohoDoctor.LastName, zohoDoctor.LastNameAlt, "NA"),
                LastNameAr = FirstNonEmpty(zohoDoctor.LastNameArabic, zohoDoctor.LastName, zohoDoctor.LastNameAlt, "NA"),
                GenderId = genderId > 0 ? genderId.Value : 1,
                SpecialistId = specialistId,
                Birthday = ResolveBirthday(zohoDoctor),
                SeniorityLevelId = seniorityLevelId,
                DoctorInfo = zohoDoctor.DoctorInfo,
                DoctorInfoAr = zohoDoctor.DoctorInfoArabic,
                NationalityId = 1,
                NationalId = zohoDoctor.NationalId,
                SyndicateId = zohoDoctor.SyndicateId,
                LicenseNumber = zohoDoctor.LicenseNumber,
                NickName = zohoDoctor.NickNameEnglish,
                NickNameAr = zohoDoctor.NickNameArabic,
                DoctorSubSpecialist = subSpecialistIds
            };

            var profileImage = GetImagePath(downloadedImages, "Record_Image");
            if (string.IsNullOrWhiteSpace(profileImage))
                profileImage = "/Images/Doctor/Profile/male.png";

            var isNew = false;
            if (doctor == null)
            {
                var createResult = await _doctorBLL.CreateDoctorToPolyClinic(profileDto, user.Id, profileImage, clinicId);
                if (createResult == null || !createResult.Success || createResult.Data == null)
                    throw new Exception(createResult?.Message ?? "Failed to create doctor from Zoho CustomModule4.");

                doctor = await _doctorRepository.GetByIdAsync(createResult.Data.Id);
                if (doctor == null)
                    throw new Exception("Created doctor not found after CreateDoctorToPolyClinic.");

                isNew = true;
            }
            else
            {
                doctor.FullName = BuildStarSeparatedName(profileDto.FirstName, profileDto.MiddelName, profileDto.LastName);
                doctor.FullNameAr = BuildStarSeparatedName(profileDto.FirstNameAr, profileDto.MiddelNameAr, profileDto.LastNameAr);
                doctor.NickName = profileDto.NickName;
                doctor.NickNameAr = profileDto.NickNameAr;
                doctor.GenderId = profileDto.GenderId;
                doctor.Birthday = profileDto.Birthday;
                doctor.SpecialistId = profileDto.SpecialistId;
                doctor.SeniorityLevelId = profileDto.SeniorityLevelId;
                doctor.DoctorInfo = profileDto.DoctorInfo;
                doctor.DoctorInfoAr = profileDto.DoctorInfoAr;
                doctor.NationalityId = profileDto.NationalityId;
                doctor.NationalId = profileDto.NationalId;
                doctor.SyndicateId = profileDto.SyndicateId;
                doctor.LicenseNumber = profileDto.LicenseNumber;
                doctor.StatusId = MapDoctorStageToStatusId(zohoDoctor.DoctorStage);
                doctor.Image = profileImage;
                doctor.UserId = user.Id;
                doctor.UpdatedDate = DateTime.UtcNow;

                await ReplaceDoctorSubSpecialistsAsync(doctor.Id, subSpecialistIds);
            }

            doctor.ZohoId = zohoId;
            doctor.IsZohoDeleted = false;
            doctor.StatusId = MapDoctorStageToStatusId(zohoDoctor.DoctorStage);
            if (string.IsNullOrWhiteSpace(doctor.Code) && !string.IsNullOrWhiteSpace(zohoDoctor.Code))
                doctor.Code = zohoDoctor.Code;

            await EnsureDoctorClinicLinkAsync(doctor.Id, clinicId);
            await UpsertDoctorDocumentsAsync(doctor.Id, downloadedImages);
            await UpsertDoctorCertificateAsync(doctor.Id, zohoDoctor, downloadedImages);

            _unitOfWork.Commit();

            return new PolyClinicDoctorCreateResultDto
            {
                UserId = user.Id,
                DoctorId = doctor.Id,
                ClinicId = clinicId,
                ZohoId = zohoId,
                IsNew = isNew,
                SavedImages = downloadedImages
            };
        }

        /// <inheritdoc />
        public async Task<ZohoPolyClinicCertificateDto> GetPolyClinicCertificateByZohoIdAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                _logger.LogWarning("GetPolyClinicCertificateByZohoIdAsync called with empty zohoId.");
                return null;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var url = BuildApiUrl($"{DoctorPolyClinicCertificateModule}/{zohoId}?fields={Uri.EscapeDataString(DoctorPolyClinicCertificateFields)}");
            var response = await client.GetAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Failed to fetch PolyClinic certificate from Zoho. ZohoId: {ZohoId}, Status: {Status}, Body: {Body}",
                    zohoId, response.StatusCode,
                    responseContent?.Length > 800 ? responseContent.Substring(0, 800) + "..." : responseContent);
                return null;
            }

            if (string.IsNullOrWhiteSpace(responseContent))
            {
                _logger.LogError("Empty JSON response returned from Zoho for PolyClinic certificate. ZohoId: {ZohoId}", zohoId);
                return null;
            }

            var result = JsonSerializer.Deserialize<ZohoSingleRecordResponse<ZohoPolyClinicCertificateDto>>(
                responseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = false });

            return result?.Data?.FirstOrDefault();
        }

        /// <inheritdoc />
        public async Task<PolyClinicCertificateCreateResultDto> CreateOrUpdatePolyClinicCertificateFromZohoAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                throw new ArgumentException("ZohoId is required", nameof(zohoId));

            var zohoCertificate = await GetPolyClinicCertificateByZohoIdAsync(zohoId);
            if (zohoCertificate == null)
                return null;

            var clinicLookupId = ExtractLookupId(zohoCertificate.PolyClinicName);
            if (string.IsNullOrWhiteSpace(clinicLookupId))
                throw new InvalidOperationException("PolyClinic_Name lookup is required in Zoho CustomModule9 record.");

            var clinic = await _healthEntityRepository.GetAsync(x => x.ZohoRecordId == clinicLookupId);
            if (clinic == null)
                throw new InvalidOperationException($"Clinic not found for PolyClinic_Name lookup id '{clinicLookupId}'.");

            var doctorLookupId = ExtractLookupId(zohoCertificate.PolyDoctor);
            Doctor doctor = null;
            if (!string.IsNullOrWhiteSpace(doctorLookupId))
                doctor = await _doctorRepository.GetAsync(d => d.ZohoId == doctorLookupId);

            if (doctor == null)
            {
                var clinicDoctorLink = await _healthEntityDoctorRepository.GetAsync(x => x.HealthEntityId == clinic.Id && !x.Inactive);
                if (clinicDoctorLink != null)
                    doctor = await _doctorRepository.GetByIdAsync(clinicDoctorLink.DoctorId);
            }

            if (doctor == null)
                throw new InvalidOperationException($"Doctor not found for certificate ZohoId '{zohoId}'.");

            var normalizedCode = zohoCertificate.Code?.Trim();
            var existing = await _doctorCertificateRepository.GetAsync(x => x.ZohoCertificateId == zohoCertificate.Id);
            if (existing == null && !string.IsNullOrWhiteSpace(normalizedCode))
                existing = await _doctorCertificateRepository.GetAsync(x => x.Code == normalizedCode);

            var certImage = await TryDownloadSingleImageFromFieldAsync(
                zohoId,
                "Certificate_Photo",
                zohoCertificate.CertificatePhoto,
                DoctorPolyClinicCertificateModule);

            var parsedYear = ParseNullableInt(FirstNonEmpty(zohoCertificate.Year, zohoCertificate.YearArabic));

            var isNew = false;
            if (existing == null)
            {
                existing = new DoctorCertificate
                {
                    DoctorId = doctor.Id,
                    ZohoCertificateId = zohoCertificate.Id,
                    Code = !string.IsNullOrWhiteSpace(normalizedCode) ? normalizedCode : Guid.NewGuid().ToString(),
                    CreatedDate = DateTime.UtcNow
                };

                await _doctorCertificateRepository.AddAsync(existing);
                isNew = true;
            }

            existing.DoctorId = doctor.Id;
            existing.ZohoCertificateId = zohoCertificate.Id;
            if (!string.IsNullOrWhiteSpace(normalizedCode))
                existing.Code = normalizedCode;
            else if (string.IsNullOrWhiteSpace(existing.Code))
                existing.Code = Guid.NewGuid().ToString();

            existing.Title = FirstNonEmpty(zohoCertificate.CertificateTitle, existing.Title, "Certificate");
            existing.TitleAr = FirstNonEmpty(zohoCertificate.CertificateTitleArabic, existing.TitleAr, zohoCertificate.CertificateTitle);
            existing.Description = FirstNonEmpty(zohoCertificate.CertificateDescription, existing.Description);
            existing.DescriptionAr = FirstNonEmpty(zohoCertificate.CertificateDescriptionArabic, existing.DescriptionAr);
            existing.Year = parsedYear ?? existing.Year;

            if (!string.IsNullOrWhiteSpace(certImage))
                existing.CertificateUrl = certImage;

            await EnsureDoctorClinicLinkAsync(doctor.Id, clinic.Id);
            _unitOfWork.Commit();

            return new PolyClinicCertificateCreateResultDto
            {
                CertificateId = existing.Id,
                DoctorId = doctor.Id,
                ClinicId = clinic.Id,
                ZohoId = zohoCertificate.Id,
                IsNew = isNew,
                SavedCertificateUrl = certImage
            };
        }

        private async Task<string> UpdateExistingHealthEntityFromZohoAsync(
            HealthEntity healthEntity,
            ZohoPolyClinicHealthEntityDto dto,
            string zohoId,
            Poly_info resolvedPolyInfo)
        {
            var polyInfo = resolvedPolyInfo;
            if (polyInfo == null)
            {
                var polyClinicLookupId = ExtractLookupId(dto.PolyClinic);
                if (!string.IsNullOrWhiteSpace(polyClinicLookupId))
                    polyInfo = await _polyInfoRepository.GetAsync(x => x.ZohoId == polyClinicLookupId);
            }

            var cityName = FirstNonEmpty(ConvertZohoValueToString(dto.City));
            var areaName = FirstNonEmpty(ConvertZohoValueToString(dto.AreaName1), ConvertZohoValueToString(dto.AreaName));
            var cityId = await ResolveCityIdByNameAsync(cityName);
            var areaId = await ResolveAreaIdByNameAsync(areaName, cityId);

            var logoPath = await TryDownloadSingleImageFromFieldAsync(
                zohoId, "Record_Image", dto.RecordImage, PolyClinicHealthEntityModule);

            healthEntity.HealthEntityTypeId = 6;
            healthEntity.Name = FirstNonEmpty(dto.Name);
            healthEntity.NameAr = FirstNonEmpty(dto.HealthEntityNameArabic);
            if (!string.IsNullOrWhiteSpace(logoPath))
                healthEntity.Logo = logoPath;
            healthEntity.Email = FirstNonEmpty(dto.Email, dto.EMail, dto.SecondaryEmail);
            healthEntity.CountryId = 1;
            healthEntity.CityId = cityId;
            healthEntity.AreaId = areaId;
            healthEntity.Address = FirstNonEmpty(dto.Address);
            healthEntity.BlockNo = FirstNonEmpty(dto.BuildingNumber, ConvertZohoValueToString(dto.BuildingNumber1));
            healthEntity.FloorNo = ParseNullableInt(ConvertZohoValueToString(dto.FloorNumber));
            healthEntity.ApartmentNo = FirstNonEmpty(dto.ApartmentNo, ConvertZohoValueToString(dto.ApartmentNumber));
            healthEntity.Street = FirstNonEmpty(dto.Street);
            healthEntity.Poly_infoID = polyInfo?.Id;
            healthEntity.Inactive = false;
            healthEntity.IsApproved = true;
            healthEntity.ZohoRecordId = zohoId;

            _unitOfWork.Commit();

            _healthEntityPhoneRepository.Delete(x => x.HealthEntityId == healthEntity.Id);
            _healthEntityFeaturesRepository.Delete(x => x.HealthEntityID == healthEntity.Id);
            _healthEntityServiceRepository.Delete(x => x.HealthEntityId == healthEntity.Id);
            _healthEntityInsuranceCompaniesRepository.Delete(x => x.HealthEntityID == healthEntity.Id);

            var phones = new[] { dto.PhoneNumber1, dto.PhoneNumber2, dto.PhoneNumber3, dto.AnotherPhoneNumber, dto.AnotherPhoneNumber2 }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var phone in phones)
            {
                await _healthEntityPhoneRepository.AddAsync(new HealthEntityPhone
                {
                    HealthEntityId = healthEntity.Id,
                    Phone = phone
                });
            }

            var featureNames = ExtractZohoValuesAsStrings(dto.Feature);
            var featureIds = await ResolveFeatureIdsByNamesAsync(featureNames);
            foreach (var featureId in featureIds)
            {
                await _healthEntityFeaturesRepository.AddAsync(new HealthEntityFeatures
                {
                    HealthEntityID = healthEntity.Id,
                    featureID = featureId
                });
            }

            var serviceNames = ExtractZohoValuesAsStrings(dto.Service);
            var serviceIds = await ResolveServiceIdsByNamesAsync(serviceNames);
            foreach (var serviceId in serviceIds)
            {
                await _healthEntityServiceRepository.AddAsync(new HealthEntityService
                {
                    HealthEntityId = healthEntity.Id,
                    ClinicServiceId = serviceId
                });
            }

            var insuranceNames = ExtractZohoValuesAsStrings(dto.InsuranceCompanies);
            if (!insuranceNames.Any() && !string.IsNullOrWhiteSpace(dto.InsuranceCompaniesText))
                insuranceNames = SplitCsvToList(dto.InsuranceCompaniesText);

            var insuranceIds = await ResolveInsuranceIdsByNamesAsync(insuranceNames);
            foreach (var insuranceId in insuranceIds)
            {
                await _healthEntityInsuranceCompaniesRepository.AddAsync(new HealthEntity_InsuranceCompanies
                {
                    HealthEntityID = healthEntity.Id,
                    InsCompanyID = insuranceId
                });
            }

            _unitOfWork.Commit();

            return logoPath;
        }

        /// <inheritdoc />
        public async Task<string> RefreshAccessTokenAsync()
        {
            if (_sharedZohoTokenService != null)
                return _lastSharedZohoToken = await _sharedZohoTokenService.RefreshAfterRejectionAsync(_lastSharedZohoToken);

            // Force token re-fetch by clearing cached value
            _sharedAccessToken = null;
            return await GetAccessTokenAsync();
        }

        private async Task<string> TryDownloadSingleImageFromFieldAsync(
            string recordId, string fieldApiName, object zohoFieldValue, string module = null)
        {
            if (string.IsNullOrWhiteSpace(recordId) || zohoFieldValue == null)
                return null;

            var resolvedModule = string.IsNullOrWhiteSpace(module) ? Module : module;
            var (fieldsAttachmentId, fileId, downloadUrl) = ExtractZohoImageIds(zohoFieldValue, fieldApiName);
            string savedPath = null;

            _logger.LogInformation(
                "TryDownloadSingleImageFromFieldAsync: Field={Field}, Module={Module}, AttachmentId={AttachmentId}, FileId={FileId}, DownloadUrl={DownloadUrl}",
                fieldApiName, resolvedModule, 
                string.IsNullOrWhiteSpace(fieldsAttachmentId) ? "null" : "***",
                string.IsNullOrWhiteSpace(fileId) ? "null" : "***",
                string.IsNullOrWhiteSpace(downloadUrl) ? "null" : downloadUrl.Substring(0, Math.Min(100, downloadUrl.Length)));

            if (!string.IsNullOrWhiteSpace(downloadUrl))
                savedPath = await DownloadAndSaveFromUrlAsync(downloadUrl, fieldApiName);

            if (string.IsNullOrWhiteSpace(savedPath) && !string.IsNullOrWhiteSpace(fieldsAttachmentId))
                savedPath = await DownloadAndSaveFromFieldAttachmentAsync(recordId, fieldsAttachmentId, fieldApiName, resolvedModule);

            if (string.IsNullOrWhiteSpace(savedPath) && !string.IsNullOrWhiteSpace(fileId))
                savedPath = await DownloadAndSaveFromFileIdAsync(fileId, fieldApiName);

            if (string.IsNullOrWhiteSpace(savedPath))
                _logger.LogWarning("PolyClinic registration: No image downloaded for field {Field}", fieldApiName);

            return savedPath;
        }

        private async Task<int?> ResolveCityIdByNameAsync(string cityName)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                return null;

            var cityNameForMatch = ExtractNameBeforeSlash(cityName);
            if (string.IsNullOrWhiteSpace(cityNameForMatch))
                return null;

            var city = await _cityRepository.GetAsync(c =>
                (!c.Inactive) && (
                    c.Name == cityNameForMatch ||
                    c.Name.Contains(cityNameForMatch)));

            return city?.Id;
        }

        private async Task<int?> ResolveAreaIdByNameAsync(string areaName, int? cityId)
        {
            if (string.IsNullOrWhiteSpace(areaName))
                return null;

            var areaNameForMatch = ExtractNameBeforeSlash(areaName);
            if (string.IsNullOrWhiteSpace(areaNameForMatch))
                return null;

            var area = await _areaRepository.GetAsync(a =>
                (!a.Inactive) &&
                (!cityId.HasValue || a.CityId == cityId.Value) &&
                (a.Name == areaNameForMatch ||
                 a.Name.Contains(areaNameForMatch)));

            return area?.Id;
        }

        private static string ExtractNameBeforeSlash(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var normalized = value.Trim();
            var slashIndex = normalized.IndexOf('/');
            if (slashIndex < 0)
                return normalized;

            var nameBeforeSlash = normalized.Substring(0, slashIndex).Trim();
            return string.IsNullOrWhiteSpace(nameBeforeSlash) ? normalized : nameBeforeSlash;
        }

        /// <summary>
        /// Maps a Zoho StatusPoly picklist value to Poly_info.Status int
        /// using the DoctorStatus enum descriptions.
        /// Returns null for "-None-" or unrecognized values.
        /// </summary>
        private static int? MapZohoStatusToPolyInfoStatus(string zohoStatus)
        {
            if (string.IsNullOrWhiteSpace(zohoStatus) || zohoStatus.Trim() == "-None-")
                return null;

            var trimmed = zohoStatus.Trim();

            // Match by full picklist value or by the English part before "/"
            if (trimmed.StartsWith("Approved", StringComparison.OrdinalIgnoreCase))
                return (int)SalamTech.BLL.Enums.DoctorStatus.Approve;   // 1

            if (trimmed.StartsWith("Rejected", StringComparison.OrdinalIgnoreCase))
                return (int)SalamTech.BLL.Enums.DoctorStatus.Reject;    // 2

            if (trimmed.StartsWith("In Active", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Inactive", StringComparison.OrdinalIgnoreCase))
                return (int)SalamTech.BLL.Enums.DoctorStatus.Inactive;  // 3

            if (trimmed.StartsWith("In Review", StringComparison.OrdinalIgnoreCase))
                return (int)SalamTech.BLL.Enums.DoctorStatus.InReview;  // 4

            return null;
        }

        private Task<List<int>> ResolveFeatureIdsByNamesAsync(List<string> names)
        {
            if (names == null || names.Count == 0)
                return Task.FromResult(new List<int>());

            var normalized = names.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList();
            var ids = _featuresRepository.GetAll()
                .Where(f => normalized.Contains(f.Name) || normalized.Contains(f.NameAr))
                .Select(f => f.Id)
                .Distinct()
                .ToList();

            return Task.FromResult(ids);
        }

        private Task<List<int>> ResolveServiceIdsByNamesAsync(List<string> names)
        {
            if (names == null || names.Count == 0)
                return Task.FromResult(new List<int>());

            var normalized = names.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList();
            var ids = _serviceRepository.GetAll()
                .Where(s => normalized.Contains(s.Name) || normalized.Contains(s.NameAr))
                .Select(s => s.Id)
                .Distinct()
                .ToList();

            return Task.FromResult(ids);
        }

        private Task<List<string>> ResolveInsuranceIdsByNamesAsync(List<string> names)
        {
            if (names == null || names.Count == 0)
                return Task.FromResult(new List<string>());

            var normalized = names.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList();
            var ids = _insuranceCompaniesRepository.GetAll()
                .Where(i => normalized.Contains(i.Name) || normalized.Contains(i.NameAr))
                .Select(i => i.ID)
                .Distinct()
                .ToList();

            return Task.FromResult(ids);
        }

        private static string ExtractLookupId(object value)
        {
            if (value == null)
                return null;

            try
            {
                using var doc = JsonDocument.Parse(JsonSerializer.Serialize(value));
                var element = doc.RootElement;

                if (element.ValueKind == JsonValueKind.Array && element.GetArrayLength() > 0)
                    element = element[0];

                if (element.ValueKind != JsonValueKind.Object)
                    return null;

                return GetJsonPropAsString(element, "id", "Id", "ID");
            }
            catch
            {
                return null;
            }
        }

        private static string ConvertZohoValueToString(object value)
        {
            if (value == null)
                return null;

            if (value is string s)
                return s;

            try
            {
                using var doc = JsonDocument.Parse(JsonSerializer.Serialize(value));
                var element = doc.RootElement;

                if (element.ValueKind == JsonValueKind.String)
                    return element.GetString();

                if (element.ValueKind == JsonValueKind.Number)
                    return element.GetRawText();

                if (element.ValueKind == JsonValueKind.Object)
                {
                    var fromObj = GetJsonPropAsString(element, "name", "Name", "display_value", "value", "Value");
                    if (!string.IsNullOrWhiteSpace(fromObj))
                        return fromObj;
                }
            }
            catch
            {
                // ignored
            }

            return value.ToString();
        }

        private static List<string> ExtractZohoValuesAsStrings(object value)
        {
            var result = new List<string>();
            if (value == null)
                return result;

            try
            {
                using var doc = JsonDocument.Parse(JsonSerializer.Serialize(value));
                var element = doc.RootElement;

                if (element.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in element.EnumerateArray())
                    {
                        if (item.ValueKind == JsonValueKind.String)
                        {
                            var str = item.GetString();
                            if (!string.IsNullOrWhiteSpace(str))
                                result.Add(str.Trim());
                            continue;
                        }

                        if (item.ValueKind == JsonValueKind.Object)
                        {
                            var str = GetJsonPropAsString(item, "name", "Name", "value", "Value", "display_value");
                            if (!string.IsNullOrWhiteSpace(str))
                                result.Add(str.Trim());
                        }
                    }
                }
                else
                {
                    var str = ConvertZohoValueToString(value);
                    if (!string.IsNullOrWhiteSpace(str))
                        result.AddRange(SplitCsvToList(str));
                }
            }
            catch
            {
                var str = ConvertZohoValueToString(value);
                if (!string.IsNullOrWhiteSpace(str))
                    result.AddRange(SplitCsvToList(str));
            }

            return result
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static List<string> SplitCsvToList(string csv)
        {
            if (string.IsNullOrWhiteSpace(csv))
                return new List<string>();

            return csv
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static int? ParseNullableInt(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return int.TryParse(value, out var num) ? num : (int?)null;
        }

        private static long? ParseNullableLong(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var digits = new string(value.Where(char.IsDigit).ToArray());
            if (string.IsNullOrWhiteSpace(digits))
                return null;

            return long.TryParse(digits, out var number) ? number : (long?)null;
        }

        private static DateTime ResolveBirthday(ZohoPolyClinicDoctorDto doctor)
        {
            return doctor?.BirthDayDate
                ?? doctor?.BirthDayAlt
                ?? doctor?.BirthDayDateTime
                ?? DateTime.UtcNow.Date;
        }

        private static string NormalizePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return null;

            var digits = new string(phone.Where(char.IsDigit).ToArray());
            if (digits.Length == 12 && digits.StartsWith("20"))
                digits = "0" + digits.Substring(2);

            if (digits.Length == 13 && digits.StartsWith("0020"))
                digits = "0" + digits.Substring(4);

            return digits;
        }

        private static string BuildHumanName(string firstName, string middleName, string lastName)
        {
            var parts = new[] { firstName, middleName, lastName }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .ToList();

            return parts.Count == 0 ? null : string.Join(" ", parts);
        }

        private static string BuildStarSeparatedName(string firstName, string middleName, string lastName)
        {
            var parts = new[] { firstName, middleName, lastName }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .ToList();

            return parts.Count == 0 ? null : string.Join("*", parts);
        }

        private static string FormatZohoBilingualValue(string englishValue, string arabicValue)
        {
            var en = FirstNonEmpty(englishValue);
            var ar = FirstNonEmpty(arabicValue);
            if (string.IsNullOrWhiteSpace(en))
                return ar;
            if (string.IsNullOrWhiteSpace(ar))
                return en;
            return $"{en}/{ar}";
        }

        private static string BuildSubspecialtiesString(ICollection<DoctorSubSpecialist> doctorSubSpecialists)
        {
            if (doctorSubSpecialists == null || !doctorSubSpecialists.Any())
                return null;

            var subspecialties = doctorSubSpecialists
                .Where(x => x.SubSpecialist != null)
                .Select(x => FormatZohoBilingualValue(x.SubSpecialist.Name, x.SubSpecialist.NameAr))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            return subspecialties.Any() ? string.Join(", ", subspecialties) : null;
        }

        private static List<string> BuildSubspecialtiesList(ICollection<DoctorSubSpecialist> doctorSubSpecialists)
        {
            if (doctorSubSpecialists == null || !doctorSubSpecialists.Any())
                return null;

            var subspecialties = doctorSubSpecialists
                .Where(x => x.SubSpecialist != null)
                .Select(x => FormatZohoBilingualValue(x.SubSpecialist.Name, x.SubSpecialist.NameAr))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            return subspecialties.Any() ? subspecialties : null;
        }

        private static (string FirstName, string MiddleName, string LastName) SplitDoctorNameParts(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return (null, null, null);

            var normalized = fullName.Replace('*', ' ').Trim();
            if (string.IsNullOrWhiteSpace(normalized))
                return (null, null, null);

            var tokens = normalized
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .ToList();

            if (tokens.Count == 0)
                return (null, null, null);

            if (tokens.Count == 1)
                return (tokens[0], null, tokens[0]);

            if (tokens.Count == 2)
                return (tokens[0], null, tokens[1]);

            return (
                tokens.First(),
                string.Join(" ", tokens.Skip(1).Take(tokens.Count - 2)),
                tokens.Last());
        }

        private static string MapDoctorStatusToZohoStage(int? statusId)
        {
            if (!statusId.HasValue)
                return "In Review";

            return statusId.Value switch
            {
                (int)DoctorStatus.Approve => "Approved",
                (int)DoctorStatus.Reject => "Rejected",
                (int)DoctorStatus.Inactive => "In Active",
                _ => "In Review"
            };
        }

        private int MapDoctorStageToStatusId(string doctorStage)
        {
            if (string.IsNullOrWhiteSpace(doctorStage))
                return (int)DoctorStatus.InReview;

            var stage = ExtractNameBeforeSlash(doctorStage)?.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(stage))
                return (int)DoctorStatus.InReview;

            return stage switch
            {
                "approved" => (int)DoctorStatus.Approve,
                "approve" => (int)DoctorStatus.Approve,
                "rejected" => (int)DoctorStatus.Reject,
                "reject" => (int)DoctorStatus.Reject,
                "inactive" => (int)DoctorStatus.Inactive,
                "in active" => (int)DoctorStatus.Inactive,
                "in review" => (int)DoctorStatus.InReview,
                _ => (int)DoctorStatus.InReview
            };
        }

        private Task<int?> ResolveSpecialistIdByNameAsync(string specialistName)
        {
            if (string.IsNullOrWhiteSpace(specialistName))
                return Task.FromResult<int?>(null);

            var normalized = ExtractNameBeforeSlash(specialistName)?.Trim();
            if (string.IsNullOrWhiteSpace(normalized))
                return Task.FromResult<int?>(null);

            var specialist = _specialistRepository.GetAll()
                .Where(s => !s.Inactive && s.Name != null)
                .AsEnumerable()
                .FirstOrDefault(s => s.Name.Equals(normalized, StringComparison.OrdinalIgnoreCase));

            return Task.FromResult((int?)specialist?.Id);
        }

        private Task<int?> ResolveSeniorityLevelIdByNameAsync(string seniorityLevelName)
        {
            if (string.IsNullOrWhiteSpace(seniorityLevelName))
                return Task.FromResult<int?>(null);

            var normalized = ExtractNameBeforeSlash(seniorityLevelName)?.Trim();
            if (string.IsNullOrWhiteSpace(normalized))
                return Task.FromResult<int?>(null);

            var seniority = _seniorityLevelRepository.GetAll()
                .Where(s => !s.Inactive && s.Name != null)
                .AsEnumerable()
                .FirstOrDefault(s => s.Name.Equals(normalized, StringComparison.OrdinalIgnoreCase));

            return Task.FromResult((int?)seniority?.Id);
        }

        private Task<int?> ResolveGenderIdByNameAsync(string genderName)
        {
            if (string.IsNullOrWhiteSpace(genderName))
                return Task.FromResult<int?>(null);

            var normalized = ExtractNameBeforeSlash(genderName)?.Trim();
            if (string.IsNullOrWhiteSpace(normalized))
                return Task.FromResult<int?>(null);

            var gender = _genderRepository.GetAll()
                .Where(g => g.Name != null)
                .AsEnumerable()
                .FirstOrDefault(g => g.Name.Equals(normalized, StringComparison.OrdinalIgnoreCase));

            if (gender != null)
                return Task.FromResult((int?)gender.Id);

            if (normalized.Equals("male", StringComparison.OrdinalIgnoreCase))
                return Task.FromResult<int?>(1);

            if (normalized.Equals("female", StringComparison.OrdinalIgnoreCase))
                return Task.FromResult<int?>(2);

            return Task.FromResult<int?>(null);
        }

        private Task<List<int>> ResolveSubSpecialistIdsByNamesAsync(List<string> subspecialtiesMulti, string subspecialtiesSingle)
        {
            var names = new List<string>();
            if (subspecialtiesMulti != null && subspecialtiesMulti.Any())
            {
                foreach (var item in subspecialtiesMulti)
                {
                    if (string.IsNullOrWhiteSpace(item))
                        continue;

                    names.AddRange(item
                        .Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x)));
                }
            }

            if (!string.IsNullOrWhiteSpace(subspecialtiesSingle))
            {
                names.AddRange(subspecialtiesSingle
                    .Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Where(x => !string.IsNullOrWhiteSpace(x)));
            }

            var normalized = names
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => ExtractNameBeforeSlash(x)?.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!normalized.Any())
                return Task.FromResult(new List<int>());

            var normalizedSet = new HashSet<string>(normalized, StringComparer.OrdinalIgnoreCase);

            var ids = _specialistRepository.GetAll()
                .Where(s => !s.Inactive && s.Name != null)
                .AsEnumerable()
                .Where(s => normalizedSet.Contains(s.Name))
                .Select(s => s.Id)
                .Distinct()
                .ToList();

            return Task.FromResult(ids);
        }

        private async Task ReplaceDoctorSubSpecialistsAsync(int doctorId, List<int> subSpecialistIds)
        {
            _doctorSubSpecialistRepository.Delete(x => x.DoctorId == doctorId);

            if (subSpecialistIds == null || !subSpecialistIds.Any())
                return;

            foreach (var subSpecialistId in subSpecialistIds.Distinct())
            {
                await _doctorSubSpecialistRepository.AddAsync(new DoctorSubSpecialist
                {
                    DoctorId = doctorId,
                    SubSpecialistId = subSpecialistId
                });
            }
        }

        private async Task EnsureDoctorClinicLinkAsync(int doctorId, int clinicId)
        {
            var exists = await _healthEntityDoctorRepository.GetAsync(x => x.DoctorId == doctorId && x.HealthEntityId == clinicId);
            if (exists != null)
                return;

            await _healthEntityDoctorRepository.AddAsync(new HealthEntityDoctor
            {
                DoctorId = doctorId,
                HealthEntityId = clinicId,
                Inactive = false
            });
        }

        private async Task<Dictionary<string, string>> DownloadAllDoctorPolyClinicImagesAsync(string zohoId, ZohoPolyClinicDoctorDto doctor)
        {
            var result = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(zohoId) || doctor == null)
                return result;

            var imageFields = new List<(string FieldApiName, object Value)>
            {
                ("Record_Image", doctor.RecordImage),
                ("National_ID_Front", doctor.NationalIdFront),
                ("National_ID_Back", doctor.NationalIdBack),
                ("Syndicate", doctor.SyndicatePhoto),
                ("Medical_License_or_Clinic_License_Photo1", doctor.MedicalLicensePhoto),
                ("Clinic_License_Photo", doctor.ClinicLicensePhoto),
                ("Approvel", doctor.Approval),
                ("Certificate_Photo", doctor.CertificatePhoto)
            };

            foreach (var (fieldApiName, value) in imageFields)
            {
                if (value == null)
                    continue;

                var savedPath = await TryDownloadSingleImageFromFieldAsync(zohoId, fieldApiName, value, DoctorPolyClinicModule);
                if (!string.IsNullOrWhiteSpace(savedPath))
                    result[fieldApiName] = savedPath;
            }

            return result;
        }

        private async Task UpsertDoctorDocumentsAsync(int doctorId, Dictionary<string, string> downloadedImages)
        {
            if (doctorId <= 0 || downloadedImages == null || downloadedImages.Count == 0)
                return;

            var syndicateDocTypeId = ResolveLegalDocTypeIdByNames("Syndicate");

            var docMap = new List<(string FieldApiName, int? LegalDocTypeId, int DocumentOrder)>
            {
                ("National_ID_Front", 1, 1),
                ("National_ID_Back", 1, 2),
                ("Syndicate", syndicateDocTypeId, 1),
                ("Medical_License_or_Clinic_License_Photo1", 3, 1),
                ("Clinic_License_Photo", 3, 2),
                ("Approvel", 6, 1)
            };

            foreach (var entry in docMap)
            {
                if (!entry.LegalDocTypeId.HasValue)
                    continue;

                if (!downloadedImages.TryGetValue(entry.FieldApiName, out var docUrl) || string.IsNullOrWhiteSpace(docUrl))
                    continue;

                var exists = await _doctorDocumentRepository.GetAsync(x =>
                    x.DoctorId == doctorId &&
                    x.LegalDocumentTypeId == entry.LegalDocTypeId.Value &&
                    x.DocumentOrder == entry.DocumentOrder);

                if (exists == null)
                {
                    await _doctorDocumentRepository.AddAsync(new DoctorDocument
                    {
                        DoctorId = doctorId,
                        LegalDocumentTypeId = entry.LegalDocTypeId.Value,
                        DocumentOrder = entry.DocumentOrder,
                        DocumentUrl = docUrl,
                        CrreatedDate = DateTime.UtcNow
                    });
                }
                else
                {
                    exists.DocumentUrl = docUrl;
                    exists.CrreatedDate = DateTime.UtcNow;
                }
            }
        }

        private async Task UpsertDoctorCertificateAsync(int doctorId, ZohoPolyClinicDoctorDto zohoDoctor, Dictionary<string, string> downloadedImages)
        {
            if (doctorId <= 0 || zohoDoctor == null)
                return;

            var hasTitleData = !string.IsNullOrWhiteSpace(zohoDoctor.CertificateTitle)
                || !string.IsNullOrWhiteSpace(zohoDoctor.CertificateTitleArabic)
                || !string.IsNullOrWhiteSpace(zohoDoctor.CertificateDescription)
                || !string.IsNullOrWhiteSpace(zohoDoctor.CertificateDescriptionArabic);

            var certUrl = GetImagePath(downloadedImages, "Certificate_Photo");
            if (!hasTitleData && string.IsNullOrWhiteSpace(certUrl))
                return;

            int? certYear = null;
            if (!string.IsNullOrWhiteSpace(zohoDoctor.CertificateYear) && int.TryParse(zohoDoctor.CertificateYear, out var parsedYear))
                certYear = parsedYear;

            var existing = await _doctorCertificateRepository.GetAsync(x => x.DoctorId == doctorId && x.ZohoCertificateId == zohoDoctor.Id);

            if (existing == null)
            {
                await _doctorCertificateRepository.AddAsync(new DoctorCertificate
                {
                    DoctorId = doctorId,
                    Title = FirstNonEmpty(zohoDoctor.CertificateTitle, "Certificate"),
                    TitleAr = FirstNonEmpty(zohoDoctor.CertificateTitleArabic, zohoDoctor.CertificateTitle, "Certificate"),
                    Description = zohoDoctor.CertificateDescription,
                    DescriptionAr = zohoDoctor.CertificateDescriptionArabic,
                    CertificateUrl = certUrl,
                    Year = certYear,
                    CreatedDate = DateTime.UtcNow,
                    ZohoCertificateId = zohoDoctor.Id,
                    Code = Guid.NewGuid().ToString()
                });
            }
            else
            {
                existing.Title = FirstNonEmpty(zohoDoctor.CertificateTitle, existing.Title);
                existing.TitleAr = FirstNonEmpty(zohoDoctor.CertificateTitleArabic, zohoDoctor.CertificateTitle, existing.TitleAr);
                existing.Description = FirstNonEmpty(zohoDoctor.CertificateDescription, existing.Description);
                existing.DescriptionAr = FirstNonEmpty(zohoDoctor.CertificateDescriptionArabic, existing.DescriptionAr);
                if (!string.IsNullOrWhiteSpace(certUrl))
                    existing.CertificateUrl = certUrl;
                existing.Year = certYear ?? existing.Year;
            }
        }

        private int? ResolveLegalDocTypeIdByNames(params string[] names)
        {
            if (names == null || names.Length == 0)
                return null;

            var all = _legalDocumentTypeRepository.GetAll().ToList();
            var item = all.FirstOrDefault(t =>
                names.Any(n =>
                    (!string.IsNullOrWhiteSpace(t.Name) && t.Name.Contains(n, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(t.NameAr) && t.NameAr.Contains(n, StringComparison.OrdinalIgnoreCase))));

            return item?.Id;
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // Image downloading
        // ═══════════════════════════════════════════════════════════════════════════

        private async Task<Dictionary<string, string>> DownloadAllImagesAsync(ZohoPolyClinicOwnerRegistrationDto record)
        {
            var result = new Dictionary<string, string>();

            var imageFields = new List<(string FieldApiName, object Value)>
            {
                ("Front_National_ID_Owner",  record.FrontNationalIdOwner),
                ("National_ID_Owner1",        record.NationalIdOwner1),
                ("Back_National_ID_Owner",   record.BackNationalIdOwner),
                ("Commercial_register_Photo", record.CommercialRegisterPhoto),
                ("Tax_identification_Photo",  record.TaxIdentificationPhoto)
            };

            _logger.LogInformation("  Checking {FieldCount} image fields for download...", imageFields.Count);

            foreach (var (fieldApiName, value) in imageFields)
            {
                if (value == null)
                {
                    _logger.LogDebug("    ⊘ {FieldApiName}: null (skipped)", fieldApiName);
                    continue;
                }

                var (fieldsAttachmentId, fileId, downloadUrl) = ExtractZohoImageIds(value, fieldApiName);
                _logger.LogDebug("    → {FieldApiName}: extracted downloadUrl={HasUrl}, attachmentId={HasAttach}, fileId={HasFileId}",
                    fieldApiName,
                    !string.IsNullOrWhiteSpace(downloadUrl),
                    !string.IsNullOrWhiteSpace(fieldsAttachmentId),
                    !string.IsNullOrWhiteSpace(fileId));

                string savedPath = null;

                if (!string.IsNullOrWhiteSpace(downloadUrl))
                    savedPath = await DownloadAndSaveFromUrlAsync(downloadUrl, fieldApiName);

                if (string.IsNullOrWhiteSpace(savedPath) && !string.IsNullOrWhiteSpace(fieldsAttachmentId))
                    savedPath = await DownloadAndSaveFromFieldAttachmentAsync(record.Id, fieldsAttachmentId, fieldApiName);

                if (string.IsNullOrWhiteSpace(savedPath) && !string.IsNullOrWhiteSpace(fileId))
                    savedPath = await DownloadAndSaveFromFileIdAsync(fileId, fieldApiName);

                if (!string.IsNullOrWhiteSpace(savedPath))
                {
                    result[fieldApiName] = savedPath;
                    _logger.LogInformation("      ✓ {FieldApiName} downloaded successfully → {BlobPath}", fieldApiName, savedPath);
                }
                else
                {
                    _logger.LogWarning("      ✗ {FieldApiName} failed to download", fieldApiName);
                }
            }

            return result;
        }

        private (string FieldsAttachmentId, string FileId, string DownloadUrl) ExtractZohoImageIds(object fieldValue, string fieldApiName = null)
        {
            if (fieldValue == null)
                return (null, null, null);

            try
            {
                var json = JsonSerializer.Serialize(fieldValue);
                _logger.LogDebug("ExtractZohoImageIds: Field={Field}, RawJson={Json}", fieldApiName ?? "unknown", 
                    json.Length > 500 ? json.Substring(0, 500) + "..." : json);

                using var doc = JsonDocument.Parse(json);
                var element = doc.RootElement;

                if (element.ValueKind == JsonValueKind.Array && element.GetArrayLength() > 0)
                    element = element[0];

                if (element.ValueKind != JsonValueKind.Object)
                {
                    _logger.LogWarning("ExtractZohoImageIds: Field={Field} - Not an object, ValueKind={ValueKind}", 
                        fieldApiName ?? "unknown", element.ValueKind);
                    return (null, null, null);
                }

                var attachmentId = GetJsonPropAsString(element,
                    "fields_attachment_id", "Fields_Attachment_Id",
                    "attachment_Id", "attachment_id",
                    "id", "Id");
                var fileId = GetJsonPropAsString(element,
                    "file_id", "fileId", "File_Id", "FileId");
                var downloadUrl = GetJsonPropAsString(element,
                    "download_url", "downloadUrl", "download_Url", "Download_Url");

                if (string.IsNullOrWhiteSpace(attachmentId) && 
                    string.IsNullOrWhiteSpace(fileId) && 
                    string.IsNullOrWhiteSpace(downloadUrl))
                {
                    // Log all available properties for debugging
                    var props = string.Join(", ", element.EnumerateObject().Select(p => p.Name));
                    _logger.LogWarning("ExtractZohoImageIds: Field={Field} - No recognized properties found. Available: {Properties}", 
                        fieldApiName ?? "unknown", props);
                }

                return (attachmentId, fileId, downloadUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ExtractZohoImageIds: Error parsing field {Field}", fieldApiName ?? "unknown");
                return (null, null, null);
            }
        }

        private async Task<string> DownloadAndSaveFromUrlAsync(string downloadUrl, string fieldApiName)
        {
            try
            {
                var resolvedUrl = ResolveZohoDownloadUrl(downloadUrl);
                HttpClient client;
                if (IsZohoUrl(resolvedUrl))
                    client = await GetAuthenticatedHttpClientAsync();
                else
                    client = _httpClientFactory.CreateClient();

                using var response = await client.GetAsync(resolvedUrl, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "PolyClinic registration: download_url failed. Field: {Field}, Url: {Url}, Status: {Status}",
                        fieldApiName, resolvedUrl, response.StatusCode);
                    return null;
                }

                return await SaveResponseToDiskAsync(response, fieldApiName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading PolyClinic registration file from URL. Field: {Field}, Url: {Url}", fieldApiName, downloadUrl);
                return null;
            }
        }

        private async Task<string> DownloadAndSaveFromFieldAttachmentAsync(
            string recordId, string fieldsAttachmentId, string fieldApiName, string module = null)
        {
            try
            {
                var resolvedModule = string.IsNullOrWhiteSpace(module) ? Module : module;
                using var client = await GetAuthenticatedHttpClientAsync();
                var url = BuildApiUrl(
                    $"{resolvedModule}/{recordId}/actions/download_fields_attachment?fields_attachment_id={Uri.EscapeDataString(fieldsAttachmentId)}");

                var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "PolyClinic registration: fields_attachment download failed. Module: {Module}, RecordId: {RecordId}, Field: {Field}, Status: {Status}",
                        resolvedModule, recordId, fieldApiName, response.StatusCode);
                    return null;
                }

                return await SaveResponseToDiskAsync(response, fieldApiName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading PolyClinic registration field attachment. RecordId: {RecordId}, Field: {Field}",
                    recordId, fieldApiName);
                return null;
            }
        }

        private async Task<string> DownloadAndSaveFromFileIdAsync(string fileId, string fieldApiName)
        {
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var url = BuildApiUrl($"files?id={Uri.EscapeDataString(fileId)}");

                var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "PolyClinic registration: file_id download failed. FileId: {FileId}, Field: {Field}, Status: {Status}",
                        fileId, fieldApiName, response.StatusCode);
                    return null;
                }

                return await SaveResponseToDiskAsync(response, fieldApiName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading PolyClinic registration file by file_id. FileId: {FileId}, Field: {Field}",
                    fileId, fieldApiName);
                return null;
            }
        }

        private async Task<string> SaveResponseToDiskAsync(HttpResponseMessage response, string fieldApiName)
        {
            var folder = ResolveFolderForField(fieldApiName);
            var basePath = ResolveImageStorageBasePath();
            var fullFolder = Path.Combine(basePath, folder);
            Directory.CreateDirectory(fullFolder);

            var extension = GetExtensionFromResponse(response);
            var fileName = $"{fieldApiName}_{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(fullFolder, fileName);
            var dbPath = $"/{folder.Replace("\\", "/")}/{fileName}";

            await using (var output = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None))
            await using (var input = await response.Content.ReadAsStreamAsync())
            {
                await input.CopyToAsync(output);
            }

            var blobFolder = folder.Replace("\\", "/").Trim('/');
            var uploadedUrl = await TryUploadSavedImageToBlobAsync(fullPath, blobFolder, extension);
            if (!string.IsNullOrWhiteSpace(uploadedUrl))
            {
                return uploadedUrl;
            }

            _logger.LogWarning("Blob upload unavailable; keeping local DB image path for field {FieldApiName}: {DbPath}", fieldApiName, dbPath);
            return dbPath.Replace("\\", "/");
        }

        private static string ResolveFolderForField(string fieldApiName)
        {
            return fieldApiName switch
            {
                "Front_National_ID_Owner" or
                "Back_National_ID_Owner"  or
                "National_ID_Owner1"      => Path.Combine("Images", "HealthEntity", "Poly_Owner"),
                "Record_Image"            => Path.Combine("Images", "HealthEntity", "Logos"),
                _                         => Path.Combine("Images", "HealthEntity", "Poly_Info")
            };
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // Token management
        // ═══════════════════════════════════════════════════════════════════════════

        private async Task<string> GetAccessTokenAsync()
        {
            if (_sharedZohoTokenService != null)
                return _lastSharedZohoToken = await _sharedZohoTokenService.GetAccessTokenAsync();

            if (!string.IsNullOrEmpty(_sharedAccessToken) && _sharedTokenExpiryTime > DateTime.UtcNow.AddMinutes(1))
                return _sharedAccessToken;

            await _tokenSemaphore.WaitAsync();
            try
            {
                if (!string.IsNullOrEmpty(_sharedAccessToken) && _sharedTokenExpiryTime > DateTime.UtcNow.AddMinutes(1))
                    return _sharedAccessToken;

                if (_sharedTokenRefreshBlockedUntilUtc > DateTime.UtcNow)
                {
                    if (!string.IsNullOrEmpty(_sharedAccessToken) && _sharedTokenExpiryTime > DateTime.UtcNow.AddSeconds(30))
                    {
                        _logger.LogWarning(
                            "Zoho token refresh is currently blocked due to rate limiting. Reusing cached token until {ExpiryUtc}.",
                            _sharedTokenExpiryTime);
                        return _sharedAccessToken;
                    }

                    var waitDuration = _sharedTokenRefreshBlockedUntilUtc - DateTime.UtcNow;
                    if (waitDuration > TimeSpan.Zero)
                    {
                        _logger.LogWarning(
                            "Zoho token refresh is rate-limited and no valid cached token is available. Waiting {WaitSeconds}s before retry.",
                            Math.Ceiling(waitDuration.TotalSeconds));
                        await Task.Delay(waitDuration);
                    }
                }

                var timeSinceLastRefresh = DateTime.UtcNow - _sharedLastTokenRefreshTime;
                if (timeSinceLastRefresh < TimeSpan.FromSeconds(2))
                    await Task.Delay(TimeSpan.FromSeconds(2) - timeSinceLastRefresh);

                using var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(30);

                var request = new Dictionary<string, string>
                {
                    { "grant_type",    "refresh_token" },
                    { "client_id",     _zohoSettings.ClientId },
                    { "client_secret", _zohoSettings.ClientSecret },
                    { "refresh_token", _zohoSettings.RefreshToken }
                };

                async Task<(bool ok, string body, System.Net.HttpStatusCode status)> SendRefreshAsync()
                {
                    var resp = await client.PostAsync(_zohoSettings.AuthUrl, new FormUrlEncodedContent(request));
                    var body = await resp.Content.ReadAsStringAsync();
                    return (resp.IsSuccessStatusCode, body, resp.StatusCode);
                }

                var (ok, body, status) = await SendRefreshAsync();

                if (!ok && IsZohoTokenRateLimit(body))
                {
                    var backoff = TimeSpan.FromSeconds(30);
                    _logger.LogWarning("Zoho token endpoint rate-limited. Backing off for {Seconds}s before one retry.", backoff.TotalSeconds);
                    await Task.Delay(backoff);
                    (ok, body, status) = await SendRefreshAsync();
                }

                if (!ok)
                {
                    if (IsZohoTokenRateLimit(body))
                    {
                        _sharedTokenRefreshBlockedUntilUtc = DateTime.UtcNow.AddMinutes(2);
                        _sharedLastTokenRefreshTime = DateTime.UtcNow;

                        if (!string.IsNullOrEmpty(_sharedAccessToken) && _sharedTokenExpiryTime > DateTime.UtcNow.AddSeconds(30))
                        {
                            _logger.LogWarning(
                                "Zoho token refresh rate-limited; reusing cached token until {ExpiryUtc}.",
                                _sharedTokenExpiryTime);
                            return _sharedAccessToken;
                        }

                        var waitDuration = _sharedTokenRefreshBlockedUntilUtc - DateTime.UtcNow;
                        if (waitDuration > TimeSpan.Zero)
                        {
                            _logger.LogWarning(
                                "Zoho token refresh rate-limited with no valid cached token. Waiting {WaitSeconds}s before one final retry.",
                                Math.Ceiling(waitDuration.TotalSeconds));
                            await Task.Delay(waitDuration);
                        }

                        (ok, body, status) = await SendRefreshAsync();
                        if (!ok && IsZohoTokenRateLimit(body))
                            throw new Exception("Zoho token refresh is still rate-limited after waiting for the cooldown window.");
                    }

                    throw new Exception($"Failed to refresh Zoho token. Status: {status}, Body: {body}");
                }

                if (string.IsNullOrWhiteSpace(body))
                    throw new Exception("Failed to refresh Zoho token: empty response body returned from auth endpoint.");

                var tokenResponse = JsonSerializer.Deserialize<ZohoTokenResponse>(body,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (tokenResponse == null || string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
                    throw new Exception("Failed to refresh Zoho token: response did not contain a valid access token.");

                _sharedAccessToken = tokenResponse.AccessToken;
                _sharedTokenExpiryTime = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
                _sharedLastTokenRefreshTime = DateTime.UtcNow;
                _sharedTokenRefreshBlockedUntilUtc = DateTime.MinValue;

                return _sharedAccessToken;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing Zoho access token.");
                throw;
            }
            finally
            {
                _tokenSemaphore.Release();
            }
        }

        private async Task<HttpClient> GetAuthenticatedHttpClientAsync()
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(30);
            var token = await GetAccessTokenAsync();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Zoho-oauthtoken", token);
            return client;
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // Utility helpers
        // ═══════════════════════════════════════════════════════════════════════════

        private string BuildApiUrl(string endpoint)
        {
            if (string.IsNullOrWhiteSpace(_zohoSettings?.ApiBaseUrl))
                throw new InvalidOperationException("Zoho API base URL is not configured.");

            if (string.IsNullOrWhiteSpace(endpoint))
                throw new InvalidOperationException("Zoho API endpoint is not configured.");

            var configuredBaseUrl = _zohoSettings.ApiBaseUrl.Trim();
            if (!configuredBaseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !configuredBaseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                configuredBaseUrl = "https://" + configuredBaseUrl.TrimStart('/');
            }

            if (!Uri.TryCreate(configuredBaseUrl, UriKind.Absolute, out var baseUri))
                throw new InvalidOperationException($"Invalid Zoho:ApiBaseUrl configuration: '{_zohoSettings.ApiBaseUrl}'");

            if (Uri.TryCreate(endpoint, UriKind.Absolute, out var absoluteEndpoint))
                return absoluteEndpoint.ToString();

            var normalizedEndpoint = endpoint.TrimStart('/');
            if (!Uri.TryCreate(baseUri, normalizedEndpoint, out var fullUri) || !fullUri.IsAbsoluteUri)
                throw new InvalidOperationException($"Invalid Zoho API endpoint '{endpoint}' with base '{baseUri}'");

            return fullUri.ToString();
        }

        private static string FirstNonEmpty(params string[] values)
        {
            if (values == null) return null;
            foreach (var v in values)
                if (!string.IsNullOrWhiteSpace(v)) return v.Trim();
            return null;
        }

        private static string GenerateTempPassword(int length = 8)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789@#";
            var rng = new Random();
            return new string(Enumerable.Repeat(chars, length).Select(s => s[rng.Next(s.Length)]).ToArray());
        }

        private static string GetImagePath(Dictionary<string, string> images, string key)
        {
            if (images == null || string.IsNullOrWhiteSpace(key)) return null;
            return images.TryGetValue(key, out var value) ? value : null;
        }

        private async Task<string> TryUploadSavedImageToBlobAsync(string localFilePath, string blobFolder, string extension)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(localFilePath) || !File.Exists(localFilePath))
                    return null;

                var connectionString = _configuration["AzureBlob:ConnectionString"];
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    _logger.LogWarning("AzureBlob:ConnectionString is missing; skipping blob upload.");
                    return null;
                }

                var containerName = _configuration["AzureBlob:ContainerName"];
                if (string.IsNullOrWhiteSpace(containerName))
                    containerName = "images";

                var normalizedExt = string.IsNullOrWhiteSpace(extension) ? ".jpg" : extension.Trim().ToLowerInvariant();
                var blobPath = $"{blobFolder.Trim('/')}/{Guid.NewGuid():N}{normalizedExt}";

                var containerClient = new BlobContainerClient(connectionString, containerName);
                await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

                var blobClient = containerClient.GetBlobClient(blobPath);
                await using var stream = File.OpenRead(localFilePath);
                await blobClient.UploadAsync(stream, new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders
                    {
                        ContentType = GuessContentType(normalizedExt)
                    }
                });

                _logger.LogInformation("Uploaded image to Azure Blob successfully. BlobPath: {BlobPath}", blobPath);
                return blobClient.Uri.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to upload image to Azure Blob. LocalFilePath: {LocalFilePath}", localFilePath);
                return null;
            }
        }

        private static string GuessContentType(string ext)
        {
            if (string.IsNullOrWhiteSpace(ext))
                return "application/octet-stream";

            return ext.ToLowerInvariant() switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                ".gif" => "image/gif",
                ".pdf" => "application/pdf",
                _ => "application/octet-stream"
            };
        }

        private static string GetExtensionFromResponse(HttpResponseMessage response)
        {
            var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                           ?? response.Content.Headers.ContentDisposition?.FileName;

            if (!string.IsNullOrWhiteSpace(fileName))
            {
                fileName = fileName.Trim('"');
                var extByName = Path.GetExtension(fileName);
                if (!string.IsNullOrWhiteSpace(extByName))
                    return extByName;
            }

            return (response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant()) switch
            {
                "image/jpeg" => ".jpg",
                "image/jpg"  => ".jpg",
                "image/png"  => ".png",
                "image/webp" => ".webp",
                "image/gif"  => ".gif",
                "application/pdf" => ".pdf",
                _ => ".bin"
            };
        }

        private static string ResolveImageStorageBasePath()
        {
            try { return AppContext.BaseDirectory; }
            catch { return Directory.GetCurrentDirectory(); }
        }

        private static string GetJsonStringProp(JsonElement obj, params string[] names)
        {
            if (obj.ValueKind != JsonValueKind.Object) return null;
            foreach (var name in names)
                if (obj.TryGetProperty(name, out var prop) && prop.ValueKind == JsonValueKind.String)
                    return prop.GetString();
            return null;
        }

        private static string GetJsonPropAsString(JsonElement obj, params string[] names)
        {
            if (obj.ValueKind != JsonValueKind.Object || names == null)
                return null;

            foreach (var name in names)
            {
                if (!obj.TryGetProperty(name, out var prop))
                    continue;

                if (prop.ValueKind == JsonValueKind.String)
                    return prop.GetString();

                if (prop.ValueKind == JsonValueKind.Number)
                    return prop.GetRawText();
            }

            return null;
        }

        private string ResolveZohoDownloadUrl(string downloadUrl)
        {
            if (string.IsNullOrWhiteSpace(downloadUrl))
                return downloadUrl;

            if (Uri.TryCreate(downloadUrl, UriKind.Absolute, out _))
                return downloadUrl;

            if (!downloadUrl.StartsWith("/"))
                downloadUrl = "/" + downloadUrl;

            try
            {
                var authUri = new Uri(_zohoSettings.AuthUrl);
                return $"{authUri.Scheme}://{authUri.Host}{downloadUrl}";
            }
            catch
            {
                return "https://accounts.zoho.com" + downloadUrl;
            }
        }

        private static bool IsZohoUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            return url.Contains("zohoapis.com", StringComparison.OrdinalIgnoreCase)
                   || url.Contains("zoho.com", StringComparison.OrdinalIgnoreCase)
                   || url.Contains("zohocloud", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsZohoTokenRateLimit(string responseContent)
        {
            if (string.IsNullOrWhiteSpace(responseContent))
                return false;

            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    if (doc.RootElement.TryGetProperty("error_description", out var desc) && desc.ValueKind == JsonValueKind.String)
                    {
                        var s = desc.GetString();
                        if (!string.IsNullOrWhiteSpace(s) && s.Contains("too many requests", StringComparison.OrdinalIgnoreCase))
                            return true;

                        if (!string.IsNullOrWhiteSpace(s) && s.Contains("made too many requests continuously", StringComparison.OrdinalIgnoreCase))
                            return true;
                    }
                }
            }
            catch
            {
                // ignore parse errors; fallback to plain text check
            }

            return responseContent.Contains("too many requests", StringComparison.OrdinalIgnoreCase)
                   || responseContent.Contains("made too many requests continuously", StringComparison.OrdinalIgnoreCase);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // Push PolyClinic Data to Zoho (Reverse Sync)
        // ═══════════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Pushes PolyClinic data to Zoho CRM with pagination.
        /// Includes owner (CustomModule1), clinics (CustomModule3), doctors (CustomModule4),
        /// and certificates (CustomModule9).
        /// </summary>
        public async Task<PolyClinicPushBatchResultDto> PushPolyClinicDataToZhoAsync(int skip, int take)
        {
            var result = new PolyClinicPushBatchResultDto();

            try
            {
                var pagedPolyInfos = _polyInfoRepository.GetAllAsNoTracking()
                    .OrderBy(x => x.Id)
                    .Skip(skip)
                    .Take(take)
                    .ToList();

                result.TotalProcessed = pagedPolyInfos.Count;

                foreach (var polyInfo in pagedPolyInfos)
                {
                    var polyResult = await PushSinglePolyClinicToZohoAsync(polyInfo);
                    result.PolyClinicResults.Add(polyResult);

                    if (IsPolyClinicPushSuccessful(polyResult))
                        result.SuccessCount++;
                    else
                        result.FailureCount++;
                }

                result.Success = result.FailureCount == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PushPolyClinicDataToZhoAsync failed");
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        private async Task<PolyClinicPushResultDto> PushSinglePolyClinicToZohoAsync(Poly_info polyInfo)
       {
            var result = new PolyClinicPushResultDto
            {
                PolyInfoId = polyInfo.Id,
                PolyInfoCode = polyInfo.Code.ToString()
            };

            result.PolyOwnerPushSuccess = await PushPolyClinicOwnerToZohoAsync(polyInfo);
            result.PolyOwnerZohoId = polyInfo.ZohoId;
            result.PolyOwnerPushMessage = result.PolyOwnerPushSuccess
                ? "Pushed"
                : (string.IsNullOrWhiteSpace(result.PolyOwnerZohoId)
                    ? "Owner push failed"
                    : "Owner pushed but one or more owner attachments failed");
            result.ImagesPushed = PushPolyClinicImagesCount(polyInfo);

            var clinics = _healthEntityRepository.GetAllIncluding(x => x.City, x => x.Area, x => x.HealthEntityPhones, x => x.HealthEntityGalleries)
                .Where(x => x.Poly_infoID == polyInfo.Id)
                .ToList();

            foreach (var clinic in clinics)
            {
                var clinicResult = await PushHealthEntityToZohoAsync(clinic, polyInfo.ZohoId);
                result.ClinicResults.Add(clinicResult);
            }

            var clinicIds = clinics.Select(c => c.Id).ToHashSet();
            var clinicZohoById = clinics.ToDictionary(c => c.Id, c => c.ZohoRecordId);

            foreach (var clinicResult in result.ClinicResults)
            {
                if (!string.IsNullOrWhiteSpace(clinicResult.ZohoId))
                    clinicZohoById[clinicResult.HealthEntityId] = clinicResult.ZohoId;
            }

            var links = _healthEntityDoctorRepository.GetAllIncluding(
                x => x.Doctor,
                x => x.Doctor.Gender,
                x => x.Doctor.Specialist,
                x => x.Doctor.SeniorityLevel,
                x => x.Doctor.DoctorSubSpecialists)
                .Where(x => clinicIds.Contains(x.HealthEntityId))
                .ToList();

            foreach (var link   in links)
            {
                if (link.Doctor == null)
                    continue;

                clinicZohoById.TryGetValue(link.HealthEntityId, out var clinicZohoId);
                result.DoctorResults.Add(await PushDoctorToZohoAsync(link.Doctor, clinicZohoId));
            }

            return result;
        }

        private static bool IsPolyClinicPushSuccessful(PolyClinicPushResultDto polyResult)
        {
            if (polyResult == null)
                return false;

            if (!polyResult.PolyOwnerPushSuccess)
                return false;

            if (polyResult.ClinicResults != null && polyResult.ClinicResults.Any(c => !c.Success))
                return false;

            if (polyResult.DoctorResults != null && polyResult.DoctorResults.Any(d => !d.Success))
                return false;

            return true;
        }

        private async Task<bool> PushPolyClinicOwnerToZohoAsync(Poly_info polyInfo)
        {
            try
            {
                var owner = _polyOwnerRepository.Get(x => x.Id == polyInfo.OwnerID);
                if (owner == null)
                    return false;

                var user = _userRepository.Get(x => x.Id == owner.UserID);

                var hasExistingZohoId = !string.IsNullOrWhiteSpace(polyInfo.ZohoId);
                var payload = BuildOwnerPushPayload(polyInfo, owner, user, hasExistingZohoId ? polyInfo.ZohoId : null);

                var url = hasExistingZohoId
                    ? BuildApiUrl($"{Module}/{Uri.EscapeDataString(polyInfo.ZohoId)}")
                    : BuildApiUrl(Module);

                _logger.LogInformation(
                    "PushPolyClinicOwnerToZohoAsync: PolyInfoId={PolyInfoId}, ZohoId={ZohoId}, Method={Method}, Url={Url}",
                    polyInfo.Id,
                    hasExistingZohoId ? polyInfo.ZohoId : "(new)",
                    hasExistingZohoId ? "PUT" : "POST",
                    url);

                using var client = await GetAuthenticatedHttpClientAsync();
                var body = JsonSerializer.Serialize(new { data = new[] { payload } }, ZohoPayloadJsonOptions);
                using var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

                var response = hasExistingZohoId
                    ? await client.PutAsync(url, content)
                    : await client.PostAsync(url, content);

                var responseBody = await response.Content.ReadAsStringAsync();
                var usedFallbackCreate = false;

                if (!response.IsSuccessStatusCode && hasExistingZohoId && IsInvalidZohoIdError(responseBody))
                {
                    _logger.LogWarning(
                        "PushPolyClinicOwnerToZohoAsync: existing ZohoId is invalid for PolyInfoId={PolyInfoId}. Retrying as create (POST). InvalidZohoId={ZohoId}",
                        polyInfo.Id,
                        polyInfo.ZohoId);

                    payload.Id = null;

                    var createUrl = BuildApiUrl(Module);
                    var createBody = JsonSerializer.Serialize(new { data = new[] { payload } }, ZohoPayloadJsonOptions);
                    using var createContent = new StringContent(createBody, System.Text.Encoding.UTF8, "application/json");

                    response = await client.PostAsync(createUrl, createContent);
                    responseBody = await response.Content.ReadAsStringAsync();
                    url = createUrl;
                    usedFallbackCreate = true;
                }

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "PushPolyClinicOwnerToZohoAsync failed. PolyInfoId={PolyInfoId}, Url={Url}, Status={Status}, Body={Body}",
                        polyInfo.Id,
                        url,
                        response.StatusCode,
                        string.IsNullOrWhiteSpace(responseBody)
                            ? "(empty)"
                            : (responseBody.Length > 1000 ? responseBody.Substring(0, 1000) + "..." : responseBody));

                    return false;
                }

                var zohoRecordId = hasExistingZohoId && !usedFallbackCreate
                    ? polyInfo.ZohoId
                    : ExtractZohoRecordIdFromUpsertResponse(responseBody);

                if (!string.IsNullOrWhiteSpace(zohoRecordId) &&
                    !string.Equals(polyInfo.ZohoId, zohoRecordId, StringComparison.Ordinal))
                {
                    polyInfo.ZohoId = zohoRecordId;
                    _polyInfoRepository.Update(polyInfo);
                    _unitOfWork.Commit();
                }

                if (string.IsNullOrWhiteSpace(zohoRecordId))
                {
                    _logger.LogWarning("PushPolyClinicOwnerToZohoAsync succeeded but no Zoho record id was returned. PolyInfoId={PolyInfoId}", polyInfo.Id);
                    return true;
                }

                var attachmentsSuccess = await UploadOwnerImagesAsAttachmentsAsync(zohoRecordId, owner, polyInfo);
                if (!attachmentsSuccess)
                    _logger.LogWarning("PushPolyClinicOwnerToZohoAsync completed but one or more attachments failed. PolyInfoId={PolyInfoId}, ZohoId={ZohoId}", polyInfo.Id, zohoRecordId);

                return attachmentsSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PushPolyClinicOwnerToZohoAsync failed for PolyInfoId={PolyInfoId}", polyInfo.Id);
                return false;
            }
        }

        private ZohoPolyClinicOwnerPushDto BuildOwnerPushPayload(Poly_info polyInfo, Poly_owner owner, SalamTech.Core.Entities.User user, string zohoId)
        {
            return new ZohoPolyClinicOwnerPushDto
            {
                Id = zohoId,
                Name = owner.Name,
                FullNameAr = owner.NameAr,
                UserEmail = user?.Email,
                PolyPhone = owner.Phone,
                NationalIdOwner = owner.IdNumber,
                Mobile2 = owner.Mobile2,
                TitleInEnglish = polyInfo.Name,
                TitleInArabic = polyInfo.NameAr,
                CommercialRegisterNumber = polyInfo.CommercialRecNo,
                TaxIdentificationNumber = polyInfo.TaxCertificateNo,
                StatusPoly = MapPolyInfoStatusToZohoStatus(polyInfo.Status)
            };
        }

        private async Task<bool> UploadOwnerImagesAsAttachmentsAsync(string zohoRecordId, Poly_owner owner, Poly_info polyInfo)
        {
            var allSucceeded = true;

            var uploads = new List<(Func<string> Getter, Action<string> Setter, string FieldApiName)>
            {
                (() => owner.IdImageFront, v => owner.IdImageFront = v, "Front_National_ID_Owner"),
                (() => owner.IdImageFront, v => owner.IdImageFront = v, "National_ID_Owner1"),
                (() => owner.IdImageBack, v => owner.IdImageBack = v, "Back_National_ID_Owner"),
                (() => polyInfo.TaxCertificateImage1, v => polyInfo.TaxCertificateImage1 = v, "Commercial_register_Photo"),
                (() => polyInfo.TaxCertificateImage2, v => polyInfo.TaxCertificateImage2 = v, "Tax_identification_Photo")
            };

            var hasEntityUpdates = false;

            foreach (var (getter, setter, fieldApiName) in uploads)
            {
                var imageValue = getter();
                if (string.IsNullOrWhiteSpace(imageValue))
                    continue;

                var normalizedValue = NormalizeStoredImageValue(imageValue);
                if (!string.Equals(imageValue, normalizedValue, StringComparison.Ordinal))
                {
                    setter(normalizedValue);
                    imageValue = normalizedValue;
                    hasEntityUpdates = true;
                }

                var uploaded = await UploadImageAttachmentAsync(Module, zohoRecordId, imageValue, fieldApiName);
                if (!uploaded)
                    allSucceeded = false;
            }

            if (hasEntityUpdates)
            {
                _polyOwnerRepository.Update(owner);
                _polyInfoRepository.Update(polyInfo);
                _unitOfWork.Commit();
            }

            return allSucceeded;
        }

        private async Task<bool> UploadImageAttachmentAsync(string moduleApiName, string recordId, string storedValue, string fieldApiName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(moduleApiName) || string.IsNullOrWhiteSpace(recordId) || string.IsNullOrWhiteSpace(storedValue))
                    return true;

                var (bytes, fileName, contentType) = await ResolveFileContentForZohoUploadAsync(storedValue, fieldApiName);
                if (bytes == null || bytes.Length == 0)
                {
                    _logger.LogWarning("Attachment upload skipped for {Field}; unable to resolve file bytes from value {Value}", fieldApiName, storedValue);
                    return false;
                }

                using var client = await GetAuthenticatedHttpClientAsync();
                var uploadUrl = BuildApiUrl($"{moduleApiName}/{recordId}/Attachments");

                using var form = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(bytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                form.Add(fileContent, "file", fileName);

                var response = await client.PostAsync(uploadUrl, form);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    if (IsZohoStorageExceededError(responseBody))
                    {
                        var attachmentUrl = NormalizeStoredImageValue(storedValue);
                        if (Uri.TryCreate(attachmentUrl, UriKind.Absolute, out _))
                        {
                            _logger.LogWarning(
                                "Zoho attachment storage exceeded for field {Field}. Retrying as attachmentUrl. Module={Module}, RecordId={RecordId}",
                                fieldApiName,
                                moduleApiName,
                                recordId);

                            var urlAttached = await TryUploadAttachmentUrlAsync(client, uploadUrl, attachmentUrl, fieldApiName, moduleApiName, recordId);
                            if (urlAttached)
                                return true;
                        }
                    }

                    _logger.LogError(
                        "Attachment upload failed. Module={Module}, RecordId={RecordId}, Field={Field}, Status={Status}, Body={Body}",
                        moduleApiName,
                        recordId,
                        fieldApiName,
                        response.StatusCode,
                        string.IsNullOrWhiteSpace(responseBody)
                            ? "(empty)"
                            : (responseBody.Length > 1000 ? responseBody.Substring(0, 1000) + "..." : responseBody));
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading attachment. Module={Module}, RecordId={RecordId}, Field={Field}", moduleApiName, recordId, fieldApiName);
                return false;
            }
        }

        private async Task<bool> TryUploadAttachmentUrlAsync(HttpClient client, string uploadUrl, string attachmentUrl, string fieldApiName, string moduleApiName, string recordId)
        {
            try
            {
                using var form = new MultipartFormDataContent();
                form.Add(new StringContent(attachmentUrl), "attachmentUrl");

                var response = await client.PostAsync(uploadUrl, form);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "Attachment URL upload failed. Module={Module}, RecordId={RecordId}, Field={Field}, Status={Status}, Body={Body}",
                        moduleApiName,
                        recordId,
                        fieldApiName,
                        response.StatusCode,
                        string.IsNullOrWhiteSpace(responseBody)
                            ? "(empty)"
                            : (responseBody.Length > 1000 ? responseBody.Substring(0, 1000) + "..." : responseBody));
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Attachment URL upload threw exception. Module={Module}, RecordId={RecordId}, Field={Field}",
                    moduleApiName,
                    recordId,
                    fieldApiName);
                return false;
            }
        }

        private static string ExtractZohoRecordIdFromUpsertResponse(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return null;

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object)
                    return null;

                if (!root.TryGetProperty("data", out var dataElement) ||
                    dataElement.ValueKind != JsonValueKind.Array ||
                    dataElement.GetArrayLength() == 0)
                {
                    return null;
                }

                var first = dataElement[0];
                if (first.ValueKind != JsonValueKind.Object)
                    return null;

                if (first.TryGetProperty("details", out var details) && details.ValueKind == JsonValueKind.Object)
                {
                    var id = GetJsonPropAsString(details, "id", "Id", "ID");
                    if (!string.IsNullOrWhiteSpace(id))
                        return id;
                }

                return GetJsonPropAsString(first, "id", "Id", "ID");
            }
            catch
            {
                return null;
            }
        }

        private int PushPolyClinicImagesCount(Poly_info polyInfo)
        {
            var count = 0;
            if (!string.IsNullOrWhiteSpace(polyInfo.TaxCertificateImage1)) count++;
            if (!string.IsNullOrWhiteSpace(polyInfo.TaxCertificateImage2)) count++;
            return count;
        }

        private async Task<HealthEntityPushResultDto> PushHealthEntityToZohoAsync(HealthEntity clinic, string polyClinicZohoId)
        {
            var result = new HealthEntityPushResultDto
            {
                HealthEntityId = clinic.Id,
                HealthEntityCode = clinic.Code.ToString(),
                ZohoId = clinic.ZohoRecordId
            };

            try
            {
                var hasExistingZohoId = !string.IsNullOrWhiteSpace(clinic.ZohoRecordId);
                var recordImageRef = await BuildZohoImageRefForUploadAsync(clinic.Logo, "Record_Image");
                var clinicPhones = clinic.HealthEntityPhones?
                    .Where(x => !string.IsNullOrWhiteSpace(x.Phone))
                    .Select(x => x.Phone.Trim())
                    .Take(3)
                    .ToList() ?? new List<string>();

                var payload = new ZohoPolyClinicHealthEntityPushDto
                {
                    Id = hasExistingZohoId ? clinic.ZohoRecordId : null,
                    Code = clinic.Code.ToString(),
                    Name = clinic.Name,
                    HealthEntityNameArabic = clinic.NameAr,
                    Address = clinic.Address,
                    Street = clinic.Street,
                    BuildingNumber = clinic.BlockNo,
                    BuildingNumber1 = clinic.BlockNo,
                    ApartmentNo = clinic.ApartmentNo,
                    ApartmentNumber = clinic.ApartmentNo,
                    FloorNumber = clinic.FloorNo?.ToString(),
                    City = clinic.City?.Name,
                    AreaName = clinic.Area?.Name,
                    PhoneNumber1 = clinicPhones.ElementAtOrDefault(0),
                    PhoneNumber2 = clinicPhones.ElementAtOrDefault(1),
                    PhoneNumber3 = clinicPhones.ElementAtOrDefault(2),
                    Email = clinic.Email,
                    RecordImage = recordImageRef,
                    PolyClinic = string.IsNullOrWhiteSpace(polyClinicZohoId) ? null : new { id = polyClinicZohoId }
                };

                var url = hasExistingZohoId
                    ? BuildApiUrl($"{PolyClinicHealthEntityModule}/{Uri.EscapeDataString(clinic.ZohoRecordId)}")
                    : BuildApiUrl(PolyClinicHealthEntityModule);

                using var client = await GetAuthenticatedHttpClientAsync();
                var body = JsonSerializer.Serialize(new { data = new[] { payload } });
                using var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

                var response = hasExistingZohoId
                    ? await client.PutAsync(url, content)
                    : await client.PostAsync(url, content);

                var responseBody = await response.Content.ReadAsStringAsync();
                var usedFallbackCreate = false;

                if (!response.IsSuccessStatusCode && hasExistingZohoId && IsInvalidZohoIdError(responseBody))
                {
                    _logger.LogWarning(
                        "PushHealthEntityToZohoAsync: existing ZohoRecordId is invalid for HealthEntityId={HealthEntityId}. Retrying as create (POST). InvalidZohoId={ZohoId}",
                        clinic.Id,
                        clinic.ZohoRecordId);

                    payload.Id = null;
                    var createUrl = BuildApiUrl(PolyClinicHealthEntityModule);
                    var createBody = JsonSerializer.Serialize(new { data = new[] { payload } });
                    using var createContent = new StringContent(createBody, System.Text.Encoding.UTF8, "application/json");

                    response = await client.PostAsync(createUrl, createContent);
                    responseBody = await response.Content.ReadAsStringAsync();
                    url = createUrl;
                    usedFallbackCreate = true;
                }

                result.Success = response.IsSuccessStatusCode;
                result.Message = response.IsSuccessStatusCode ? "Pushed" : response.StatusCode.ToString();
                var clinicGalleryImages = GetClinicGalleryImages(clinic);
                var attachmentImages = new List<string>();
                if (!string.IsNullOrWhiteSpace(clinic.Logo))
                    attachmentImages.Add(clinic.Logo);
                attachmentImages.AddRange(clinicGalleryImages);
                attachmentImages = attachmentImages
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                result.ImagesPushed = attachmentImages.Count;

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "PushHealthEntityToZohoAsync failed. HealthEntityId={HealthEntityId}, Url={Url}, Status={Status}, Body={Body}",
                        clinic.Id,
                        url,
                        response.StatusCode,
                        string.IsNullOrWhiteSpace(responseBody)
                            ? "(empty)"
                            : (responseBody.Length > 1000 ? responseBody.Substring(0, 1000) + "..." : responseBody));

                    return result;
                }

                var zohoRecordId = hasExistingZohoId && !usedFallbackCreate
                    ? clinic.ZohoRecordId
                    : ExtractZohoRecordIdFromUpsertResponse(responseBody);

                if (!string.IsNullOrWhiteSpace(zohoRecordId) &&
                    !string.Equals(clinic.ZohoRecordId, zohoRecordId, StringComparison.Ordinal))
                {
                    clinic.ZohoRecordId = zohoRecordId;
                    _healthEntityRepository.Update(clinic);
                    _unitOfWork.Commit();
                    result.ZohoId = zohoRecordId;
                }

                if (!string.IsNullOrWhiteSpace(zohoRecordId) && attachmentImages.Any())
                {
                    var allAttachmentsUploaded = true;

                    foreach (var image in attachmentImages)
                    {
                        var fieldName = string.Equals(image, clinic.Logo, StringComparison.OrdinalIgnoreCase)
                            ? "Record_Image"
                            : "Clinic_Gallery_Image";

                        var uploaded = await UploadImageAttachmentAsync(
                            PolyClinicHealthEntityModule,
                            zohoRecordId,
                            image,
                            fieldName);

                        if (!uploaded)
                            allAttachmentsUploaded = false;
                    }

                    if (!allAttachmentsUploaded)
                    {
                        result.Success = false;
                        result.Message = "Record pushed but one or more clinic attachments failed";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(ex, "PushHealthEntityToZohoAsync failed for HealthEntityId={HealthEntityId}", clinic.Id);
            }

            return result;
        }

        private static List<string> GetClinicGalleryImages(HealthEntity clinic)
        {
            if (clinic?.HealthEntityGalleries == null || !clinic.HealthEntityGalleries.Any())
                return new List<string>();

            var images = clinic.HealthEntityGalleries
                .Where(g => !string.IsNullOrWhiteSpace(g.ImageUrl))
                .Select(g => g.ImageUrl)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            return images;
        }

        private async Task<DoctorPushResultDto> PushDoctorToZohoAsync(Doctor doctor, string clinicZohoId)
        {
            var result = new DoctorPushResultDto
            {
                DoctorId = doctor.Id,
                DoctorCode = doctor.Code,
                ZohoId = doctor.ZohoId
            };

            try
            {
                var user = _userRepository.Get(x => x.Id == doctor.UserId);
                var hasExistingZohoId = !string.IsNullOrWhiteSpace(doctor.ZohoId);
                var nameParts = SplitDoctorNameParts(doctor.FullName);
                var namePartsAr = SplitDoctorNameParts(doctor.FullNameAr);
                var doctorDisplayName = BuildHumanName(nameParts.FirstName, nameParts.MiddleName, nameParts.LastName)
                    ?? FirstNonEmpty(doctor.FullName?.Replace("*", " "), doctor.FullName, doctor.Code, $"Doctor-{doctor.Id}");
                var normalizedPhone = NormalizePhone(user?.Phone);
                var birthday = doctor.Birthday?.Date;
                var birthdayIsoDate = birthday?.ToString("yyyy-MM-dd");
                var syndicateId = ParseNullableLong(doctor.SyndicateId);
                var licenseNumber = ParseNullableLong(doctor.LicenseNumber);

                var payload = new ZohoPolyClinicDoctorPushDto
                {
                    Id = hasExistingZohoId ? doctor.ZohoId : null,
                    Code = doctor.Code,
                    Name = nameParts.FirstName,
                    FirstNameArabic = namePartsAr.FirstName,
                    MiddleName = nameParts.MiddleName,
                    MiddleNameArabic = namePartsAr.MiddleName,
                    LastName = nameParts.LastName,
                    LastName1 = nameParts.LastName,
                    LastNameArabic = namePartsAr.LastName,
                    NickNameEnglish = doctor.NickName,
                    NickNameArabic = doctor.NickNameAr,
                    NationalId = doctor.NationalId,
                    Phone = normalizedPhone,
                    PhoneNumber = normalizedPhone,
                    Email = user?.Email,
                    Email1 = user?.Email,
                    Gender = FormatZohoBilingualValue(doctor.Gender?.Name, doctor.Gender?.NameAr),
                    Speciality = FormatZohoBilingualValue(doctor.Specialist?.Name, doctor.Specialist?.NameAr),
                    SeniorityLevel = FormatZohoBilingualValue(doctor.SeniorityLevel?.Name, doctor.SeniorityLevel?.NameAr),
                    Subspecialties = BuildSubspecialtiesString(doctor.DoctorSubSpecialists),
                    SubspecialtiesMulti = BuildSubspecialtiesList(doctor.DoctorSubSpecialists),
                    DoctorStage = MapDoctorStatusToZohoStage(doctor.StatusId),
                    DoctorInfo = doctor.DoctorInfo,
                    DoctorInfoArabic = doctor.DoctorInfoAr,
                    SyndicateId = syndicateId,
                    LicenseNumber = licenseNumber,
                    BirthDate = birthdayIsoDate,
                    BirthDate1 = birthdayIsoDate,
                };

                // Fetch and map all doctor images
                await MapAllDoctorImagesToPayloadAsync(payload, doctor);

                payload.PolyClinic = string.IsNullOrWhiteSpace(clinicZohoId) ? null : new { id = clinicZohoId };

                var url = hasExistingZohoId
                    ? BuildApiUrl($"{DoctorPolyClinicModule}/{Uri.EscapeDataString(doctor.ZohoId)}")
                    : BuildApiUrl(DoctorPolyClinicModule);

                async Task<(HttpResponseMessage Response, string Body)> SendDoctorRequestAsync()
                {
                    using var client = await GetAuthenticatedHttpClientAsync();
                    var requestBody = JsonSerializer.Serialize(new { data = new[] { payload } }, ZohoPayloadJsonOptions);

                    _logger.LogInformation(
                        "PushDoctorToZohoAsync sending request. DoctorId={DoctorId}, ZohoId={ZohoId}, Method={Method}, Url={Url}, Body={Body}",
                        doctor.Id,
                        hasExistingZohoId ? doctor.ZohoId : "(new)",
                        hasExistingZohoId ? "PUT" : "POST",
                        url,
                        requestBody.Length > 2000 ? requestBody.Substring(0, 2000) + "..." : requestBody);

                    using var requestContent = new StringContent(requestBody, System.Text.Encoding.UTF8, "application/json");

                    var resp = hasExistingZohoId
                        ? await client.PutAsync(url, requestContent)
                        : await client.PostAsync(url, requestContent);

                    var respBody = await resp.Content.ReadAsStringAsync();
                    return (resp, respBody);
                }

                var (response, responseBody) = await SendDoctorRequestAsync();

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    _logger.LogWarning(
                        "PushDoctorToZohoAsync received 401 for DoctorId={DoctorId}. Refreshing token and retrying once.",
                        doctor.Id);

                    await RefreshAccessTokenAsync();
                    response.Dispose();
                    (response, responseBody) = await SendDoctorRequestAsync();
                }

                var usedFallbackCreate = false;

                if (!response.IsSuccessStatusCode && hasExistingZohoId && IsInvalidZohoIdError(responseBody))
                {
                    _logger.LogWarning(
                        "PushDoctorToZohoAsync: existing ZohoId is invalid for DoctorId={DoctorId}. Retrying as create (POST). InvalidZohoId={ZohoId}, OriginalStatus={Status}, OriginalBody={Body}",
                        doctor.Id,
                        doctor.ZohoId,
                        response.StatusCode,
                        responseBody.Length > 500 ? responseBody.Substring(0, 500) + "..." : responseBody);

                    payload.Id = null;

                    var createUrl = BuildApiUrl(DoctorPolyClinicModule);
                    var createBody = JsonSerializer.Serialize(new { data = new[] { payload } }, ZohoPayloadJsonOptions);
                    using var createContent = new StringContent(createBody, System.Text.Encoding.UTF8, "application/json");

                    using var client = await GetAuthenticatedHttpClientAsync();
                    response.Dispose();
                    response = await client.PostAsync(createUrl, createContent);
                    responseBody = await response.Content.ReadAsStringAsync();
                    url = createUrl;
                    usedFallbackCreate = true;

                    _logger.LogInformation(
                        "PushDoctorToZohoAsync fallback POST completed. DoctorId={DoctorId}, Status={Status}, Success={Success}, Body={Body}",
                        doctor.Id,
                        response.StatusCode,
                        response.IsSuccessStatusCode,
                        responseBody.Length > 500 ? responseBody.Substring(0, 500) + "..." : responseBody);
                }

                result.Success = response.IsSuccessStatusCode;
                result.Message = response.IsSuccessStatusCode
                    ? "Pushed"
                    : (ExtractZohoErrorMessage(responseBody) ?? response.StatusCode.ToString());
                result.ImagesPushed = await CountDoctorImagesAsync(doctor.Id, doctor.Image);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "PushDoctorToZohoAsync failed. DoctorId={DoctorId}, Url={Url}, Status={Status}, Body={Body}",
                        doctor.Id,
                        url,
                        response.StatusCode,
                        string.IsNullOrWhiteSpace(responseBody)
                            ? "(empty)"
                            : (responseBody.Length > 1000 ? responseBody.Substring(0, 1000) + "..." : responseBody));

                    return result;
                }

                if (!hasExistingZohoId || usedFallbackCreate)
                {
                    var createdZohoId = ExtractZohoRecordIdFromUpsertResponse(responseBody);
                    if (!string.IsNullOrWhiteSpace(createdZohoId))
                    {
                        if (doctor.ZohoId != createdZohoId)
                        {
                            doctor.ZohoId = createdZohoId;
                            _doctorRepository.Update(doctor);
                            _unitOfWork.Commit();
                        }
                        result.ZohoId = createdZohoId;
                    }
                }
                else if (hasExistingZohoId && response.IsSuccessStatusCode)
                {
                    result.ZohoId = doctor.ZohoId;
                }

                var doctorZohoRecordId = result.ZohoId ?? doctor.ZohoId;
                if (!string.IsNullOrWhiteSpace(doctorZohoRecordId))
                {
                    var allAttachmentsUploaded = true;

                    if (!string.IsNullOrWhiteSpace(doctor.Image))
                    {
                        var profileUploaded = await UploadImageAttachmentAsync(
                            DoctorPolyClinicModule,
                            doctorZohoRecordId,
                            doctor.Image,
                            "Record_Image");

                        if (!profileUploaded)
                            allAttachmentsUploaded = false;
                    }

                    var allDocs = _doctorDocumentRepository.GetAll()
                        .Where(x => x.DoctorId == doctor.Id && !string.IsNullOrWhiteSpace(x.DocumentUrl))
                        .OrderBy(x => x.LegalDocumentTypeId)
                        .ThenBy(x => x.DocumentOrder ?? 0)
                        .ToList();

                    foreach (var doc in allDocs)
                    {
                        var uploaded = await UploadImageAttachmentAsync(
                            DoctorPolyClinicModule,
                            doctorZohoRecordId,
                            doc.DocumentUrl,
                            $"Doctor_Document_{doc.Id}_{doc.DocumentOrder ?? 0}");

                        if (!uploaded)
                            allAttachmentsUploaded = false;
                    }

                    if (!allAttachmentsUploaded)
                    {
                        result.Success = false;
                        result.Message = "Doctor record pushed but one or more doctor attachments failed";
                    }

                    var certAttachments = _doctorCertificateRepository.GetAll()
                        .Where(x => x.DoctorId == doctor.Id && !string.IsNullOrWhiteSpace(x.CertificateUrl))
                        .ToList();

                    foreach (var certAttachment in certAttachments)
                    {
                        var uploaded = await UploadImageAttachmentAsync(
                            DoctorPolyClinicModule,
                            doctorZohoRecordId,
                            certAttachment.CertificateUrl,
                            $"Doctor_Certificate_{certAttachment.Id}");

                        if (!uploaded)
                            allAttachmentsUploaded = false;
                    }

                    if (!allAttachmentsUploaded)
                    {
                        result.Success = false;
                        result.Message = "Doctor record pushed but one or more doctor attachments failed";
                    }
                }

                var certs = _doctorCertificateRepository.GetAll()
                    .Where(x => x.DoctorId == doctor.Id)
                    .ToList();

                foreach (var cert in certs)
                {
                    var certResult = await PushCertificateToZohoAsync(cert, result.ZohoId ?? doctor.ZohoId, clinicZohoId);
                    result.CertificateResults.Add(certResult);
                    if (certResult.Success)
                        result.CertificatesPushed++;
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(ex, "PushDoctorToZohoAsync failed for DoctorId={DoctorId}", doctor.Id);
            }

            return result;
        }

        private async Task<int> CountDoctorImagesAsync(int doctorId, string profileImage)
        {
            var count = string.IsNullOrWhiteSpace(profileImage) ? 0 : 1;
            var docs = _doctorDocumentRepository.GetAll().Where(x => x.DoctorId == doctorId).ToList();
            count += docs.Count(x => !string.IsNullOrWhiteSpace(x.DocumentUrl));
            return await Task.FromResult(count);
        }

     
        private async Task MapAllDoctorImagesToPayloadAsync(ZohoPolyClinicDoctorPushDto payload, Doctor doctor)
        {
            try
            {
                // Set profile/record image
            payload.RecordImage = await BuildZohoImageRefForUploadAsync(doctor.Image, "Record_Image");

                // Fetch all doctor documents
                var allDocs = _doctorDocumentRepository.GetAll()
                    .Where(x => x.DoctorId == doctor.Id && !string.IsNullOrWhiteSpace(x.DocumentUrl))
                    .OrderBy(x => x.LegalDocumentTypeId)
                    .ThenBy(x => x.DocumentOrder ?? 0)
                    .ToList();

                if (!allDocs.Any())
                    return;

                // Map documents to specific fields by type and order
                foreach (var doc in allDocs)
                {
                    _ = await BuildZohoImageRefForUploadAsync(
                        doc.DocumentUrl,
                        $"Doctor_Document_{doc.Id}_{doc.DocumentOrder ?? 0}");
                }

                _logger.LogInformation(
                    "MapAllDoctorImagesToPayloadAsync: DoctorId={DoctorId}, TotalDocuments={TotalDocs}, " +
                    "National_Front={NatFront}, National_Back={NatBack}, Syndicate={Syn}, MedicalLic={MedLic}, ClinicLic={ClinicLic}, Approval={App}, Certificate={Cert}",
                    doctor.Id,
                    allDocs.Count,
                    payload.NationalIdFront != null ? "✓" : "✗",
                    payload.NationalIdBack != null ? "✓" : "✗",
                    payload.SyndicatePhoto != null ? "✓" : "✗",
                    payload.MedicalLicensePhoto != null ? "✓" : "✗",
                    payload.ClinicLicensePhoto != null ? "✓" : "✗",
                    payload.ApprovalPhoto != null ? "✓" : "✗",
                    payload.CertificatePhoto != null ? "✓" : "✗");

                return;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "MapAllDoctorImagesToPayloadAsync failed for DoctorId={DoctorId}. Payload images may be incomplete.", doctor.Id);
                return;
            }
        }

        private List<(string FieldApiName, string StoredValue)> GetDoctorAttachmentSources(int doctorId, string profileImage)
        {
            var uploads = new List<(string FieldApiName, string StoredValue)>();

            if (!string.IsNullOrWhiteSpace(profileImage))
                uploads.Add(("Record_Image", profileImage));

            var allDocs = _doctorDocumentRepository.GetAll()
                .Where(x => x.DoctorId == doctorId && !string.IsNullOrWhiteSpace(x.DocumentUrl))
                .OrderBy(x => x.LegalDocumentTypeId)
                .ThenBy(x => x.DocumentOrder ?? 0)
                .ToList();

            foreach (var doc in allDocs)
            {
                var fieldApiName = doc.LegalDocumentTypeId switch
                {
                    1 when doc.DocumentOrder == 1 => "National_ID_Front",
                    1 when doc.DocumentOrder == 2 => "National_ID_Back",
                    2 => "Syndicate",
                    3 when doc.DocumentOrder == 1 => "Medical_License_or_Clinic_License_Photo1",
                    3 when doc.DocumentOrder == 2 => "Clinic_License_Photo",
                    6 => "Approvel",
                    5 => "Certificate_Photo",
                    _ => $"Doctor_Document_{doc.LegalDocumentTypeId}_{doc.DocumentOrder ?? 0}"
                };

                uploads.Add((fieldApiName, doc.DocumentUrl));
            }

            return uploads
                .Where(x => !string.IsNullOrWhiteSpace(x.StoredValue))
                .Distinct()
                .ToList();
        }

        private async Task<CertificatePushResultDto> PushCertificateToZohoAsync(DoctorCertificate certificate, string doctorZohoId, string clinicZohoId)
        {
            var result = new CertificatePushResultDto
            {
                CertificateId = certificate.Id,
                CertificateCode = certificate.Code,
                ZohoId = certificate.ZohoCertificateId
            };

            try
            {
                var payload = new ZohoPolyClinicCertificateDto
                {
                    Id = certificate.ZohoCertificateId,
                    Code = certificate.Code,
                    CertificateTitle = certificate.Title,
                    CertificateTitleArabic = certificate.TitleAr,
                    CertificateDescription = certificate.Description,
                    CertificateDescriptionArabic = certificate.DescriptionAr,
                    Year = certificate.Year?.ToString(),
                    CertificatePhoto = BuildZohoImageRef(certificate.CertificateUrl),
                    PolyDoctor = string.IsNullOrWhiteSpace(doctorZohoId) ? null : new { id = doctorZohoId },
                    PolyClinicName = string.IsNullOrWhiteSpace(clinicZohoId) ? null : new { id = clinicZohoId }
                };

                var url = string.IsNullOrWhiteSpace(certificate.ZohoCertificateId)
                    ? BuildApiUrl(DoctorPolyClinicCertificateModule)
                    : BuildApiUrl($"{DoctorPolyClinicCertificateModule}/{Uri.EscapeDataString(certificate.ZohoCertificateId)}");

                using var client = await GetAuthenticatedHttpClientAsync();
                var body = JsonSerializer.Serialize(new { data = new[] { payload } });
                using var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

                var response = string.IsNullOrWhiteSpace(certificate.ZohoCertificateId)
                    ? await client.PostAsync(url, content)
                    : await client.PutAsync(url, content);

                result.Success = response.IsSuccessStatusCode;
                result.Message = response.IsSuccessStatusCode ? "Pushed" : response.StatusCode.ToString();
                result.ImagePushed = !string.IsNullOrWhiteSpace(certificate.CertificateUrl);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(ex, "PushCertificateToZohoAsync failed for CertificateId={CertificateId}", certificate.Id);
            }

            return result;
        }

        private static object BuildZohoImageRef(string storedValue)
        {
            if (string.IsNullOrWhiteSpace(storedValue))
                return null;

            var trimmed = storedValue.Trim();

            // Zoho file upload fields in records API expect Encrypted_Id.
            // Local DB values are usually URLs/paths, which are not valid here.
            // If no encrypted token is available, skip sending the field.
            if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("/"))
            {
                return null;
            }

            if (TryExtractEncryptedId(trimmed, out var encryptedId))
                return new[] { new { Encrypted_Id = encryptedId } };

            // Accept a raw token-like value as encrypted id.
            if (!trimmed.Contains("/") && !trimmed.Contains("\\") && !trimmed.Contains(" "))
                return new[] { new { Encrypted_Id = trimmed } };

            return null;
        }

        private async Task<object> BuildZohoImageRefForUploadAsync(string storedValue, string fieldApiName)
        {
            if (string.IsNullOrWhiteSpace(storedValue))
                return null;

            // Reuse existing value if it already looks like an encrypted-id payload.
            var existingRef = BuildZohoImageRef(storedValue);
            if (existingRef != null)
                return existingRef;

            var encryptedId = await UploadFileAndGetEncryptedIdAsync(storedValue, fieldApiName);
            if (string.IsNullOrWhiteSpace(encryptedId))
                return null;

            return new[] { new { Encrypted_Id = encryptedId } };
        }

        private async Task<string> UploadFileAndGetEncryptedIdAsync(string storedValue, string fieldApiName)
        {
            try
            {
                var (bytes, fileName, contentType) = await ResolveFileContentForZohoUploadAsync(storedValue, fieldApiName);
                if (bytes == null || bytes.Length == 0)
                {
                    _logger.LogWarning("PushPolyClinicOwnerToZohoAsync: could not resolve file content for field {Field}. Value={Value}",
                        fieldApiName,
                        string.IsNullOrWhiteSpace(storedValue) ? "(empty)" : storedValue);
                    return null;
                }

                using var client = await GetAuthenticatedHttpClientAsync();
                var uploadUrl = BuildApiUrl("files");

                using var form = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(bytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                form.Add(fileContent, "file", fileName);

                var response = await client.PostAsync(uploadUrl, form);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "Zoho file upload failed for field {Field}. Status={Status}, Body={Body}",
                        fieldApiName,
                        response.StatusCode,
                        string.IsNullOrWhiteSpace(responseBody)
                            ? "(empty)"
                            : (responseBody.Length > 1000 ? responseBody.Substring(0, 1000) + "..." : responseBody));
                    return null;
                }

                var encryptedId = ExtractEncryptedIdFromFileUploadResponse(responseBody);
                if (string.IsNullOrWhiteSpace(encryptedId))
                {
                    _logger.LogWarning("Zoho file upload succeeded but Encrypted_Id not found for field {Field}. Body={Body}",
                        fieldApiName,
                        string.IsNullOrWhiteSpace(responseBody)
                            ? "(empty)"
                            : (responseBody.Length > 1000 ? responseBody.Substring(0, 1000) + "..." : responseBody));
                }

                return encryptedId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file to Zoho for field {Field}", fieldApiName);
                return null;
            }
        }

        private async Task<(byte[] Bytes, string FileName, string ContentType)> ResolveFileContentForZohoUploadAsync(string storedValue, string fieldApiName)
        {
            if (string.IsNullOrWhiteSpace(storedValue))
                return (null, null, null);

            var trimmed = NormalizeStoredImageValue(storedValue);
            var fallbackStoredValue = storedValue;

            if (Uri.TryCreate(trimmed, UriKind.Absolute, out var absoluteUri))
            {
                try
                {
                    var httpClient = _httpClientFactory.CreateClient();
                    using var response = await httpClient.GetAsync(absoluteUri, HttpCompletionOption.ResponseHeadersRead);
                    if (response.IsSuccessStatusCode)
                    {
                        var bytes = await response.Content.ReadAsByteArrayAsync();
                        if (bytes != null && bytes.Length > 0)
                        {
                            var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                                           ?? response.Content.Headers.ContentDisposition?.FileName
                                           ?? Path.GetFileName(absoluteUri.LocalPath);

                            fileName = string.IsNullOrWhiteSpace(fileName)
                                ? $"{fieldApiName}_{Guid.NewGuid():N}.bin"
                                : fileName.Trim('"');

                            var extension = Path.GetExtension(fileName);
                            var contentType = response.Content.Headers.ContentType?.MediaType;
                            if (string.IsNullOrWhiteSpace(contentType))
                                contentType = GuessContentType(extension);

                            return (bytes, fileName, contentType);
                        }
                    }
                }
                catch
                {
                    // Fallback to blob SDK/local file probing below.
                }

                // If absolute URL could not be fetched directly (for example private blob),
                // attempt blob SDK resolution using the original stored value.
                fallbackStoredValue = storedValue;
            }

            var blobFile = await TryResolveFileContentFromBlobAsync(fallbackStoredValue, fieldApiName);
            if (blobFile.Bytes != null && blobFile.Bytes.Length > 0)
                return blobFile;

            var candidatePaths = new List<string>();
            if (Path.IsPathRooted(trimmed))
            {
                candidatePaths.Add(trimmed);
            }
            else
            {
                var normalizedRelative = trimmed.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
                candidatePaths.Add(Path.Combine(ResolveImageStorageBasePath(), normalizedRelative));
                candidatePaths.Add(Path.Combine(Directory.GetCurrentDirectory(), normalizedRelative));
            }

            foreach (var path in candidatePaths.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (!File.Exists(path))
                    continue;

                var bytes = await File.ReadAllBytesAsync(path);
                if (bytes == null || bytes.Length == 0)
                    continue;

                var fileName = Path.GetFileName(path);
                var contentType = GuessContentType(Path.GetExtension(path));
                return (bytes, fileName, contentType);
            }

            return (null, null, null);
        }

        private string NormalizeStoredImageValue(string storedValue)
        {
            if (string.IsNullOrWhiteSpace(storedValue))
                return storedValue;

            var trimmed = storedValue.Trim();
            if (Uri.TryCreate(trimmed, UriKind.Absolute, out _))
                return trimmed;

            var blobBaseUrl = ResolveAzureBlobPublicBaseUrl();
            if (string.IsNullOrWhiteSpace(blobBaseUrl))
                return trimmed;

            var relativePath = NormalizeBlobRelativePath(trimmed);
            if (string.IsNullOrWhiteSpace(relativePath))
                return trimmed;

            return $"{blobBaseUrl.TrimEnd('/')}/{relativePath}";
        }

        private static string NormalizeBlobRelativePath(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var normalized = value.Trim().TrimStart('/', '\\').Replace('\\', '/');
            if (string.IsNullOrWhiteSpace(normalized))
                return null;

            // Stored DB paths may start with "Images/" while container already equals "images".
            if (normalized.StartsWith("Images/", StringComparison.OrdinalIgnoreCase))
                normalized = normalized.Substring("Images/".Length);

            return normalized;
        }

        private string ResolveAzureBlobPublicBaseUrl()
        {
            try
            {
                var configuredBaseUrl = _configuration["AzureBlob:PublicBaseUrl"];
                if (!string.IsNullOrWhiteSpace(configuredBaseUrl))
                    return configuredBaseUrl.Trim();

                var connectionString = _configuration["AzureBlob:ConnectionString"];
                if (string.IsNullOrWhiteSpace(connectionString))
                    return null;

                var entries = connectionString
                    .Split(';', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Split('=', 2))
                    .Where(x => x.Length == 2)
                    .ToDictionary(x => x[0].Trim(), x => x[1].Trim(), StringComparer.OrdinalIgnoreCase);

                if (entries.TryGetValue("BlobEndpoint", out var blobEndpoint) && !string.IsNullOrWhiteSpace(blobEndpoint))
                {
                    var container = _configuration["AzureBlob:ContainerName"];
                    if (string.IsNullOrWhiteSpace(container))
                        container = "images";

                    return $"{blobEndpoint.TrimEnd('/')}/{container.Trim('/')}";
                }

                if (!entries.TryGetValue("AccountName", out var accountName) || string.IsNullOrWhiteSpace(accountName))
                    return null;

                entries.TryGetValue("EndpointSuffix", out var endpointSuffix);
                if (string.IsNullOrWhiteSpace(endpointSuffix))
                    endpointSuffix = "core.windows.net";

                var containerName = _configuration["AzureBlob:ContainerName"];
                if (string.IsNullOrWhiteSpace(containerName))
                    containerName = "images";

                return $"https://{accountName}.blob.{endpointSuffix}/{containerName.Trim('/')}";
            }
            catch
            {
                return null;
            }
        }

        private async Task<(byte[] Bytes, string FileName, string ContentType)> TryResolveFileContentFromBlobAsync(string storedValue, string fieldApiName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(storedValue))
                    return (null, null, null);

                var connectionString = _configuration["AzureBlob:ConnectionString"];
                if (string.IsNullOrWhiteSpace(connectionString))
                    return (null, null, null);

                var containerName = _configuration["AzureBlob:ContainerName"];
                if (string.IsNullOrWhiteSpace(containerName))
                    containerName = "images";

                var normalizedBlobPath = NormalizeBlobRelativePath(storedValue);
                if (string.IsNullOrWhiteSpace(normalizedBlobPath))
                    return (null, null, null);

                var containerClient = new BlobContainerClient(connectionString, containerName);
                var legacyBlobPath = storedValue.Trim().TrimStart('/', '\\').Replace('\\', '/');
                var candidatePaths = new[] { normalizedBlobPath, legacyBlobPath }
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (var blobPath in candidatePaths)
                {
                    var blobClient = containerClient.GetBlobClient(blobPath);
                    var exists = await blobClient.ExistsAsync();
                    if (!exists.Value)
                        continue;

                    var download = await blobClient.DownloadContentAsync();
                    var bytes = download.Value.Content.ToArray();
                    if (bytes == null || bytes.Length == 0)
                        continue;

                    var fileName = Path.GetFileName(blobPath);
                    if (string.IsNullOrWhiteSpace(fileName))
                        fileName = $"{fieldApiName}_{Guid.NewGuid():N}.bin";

                    var contentType = download.Value.Details.ContentType;
                    if (string.IsNullOrWhiteSpace(contentType))
                        contentType = GuessContentType(Path.GetExtension(fileName));

                    _logger.LogInformation("Resolved attachment file from Azure Blob for field {Field}. BlobPath={BlobPath}", fieldApiName, blobPath);
                    return (bytes, fileName, contentType);
                }

                return (null, null, null);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Failed to resolve attachment file from Azure Blob for field {Field}. StoredValue={StoredValue}",
                    fieldApiName,
                    string.IsNullOrWhiteSpace(storedValue) ? "(empty)" : storedValue);
                return (null, null, null);
            }
        }

        private static string ExtractEncryptedIdFromFileUploadResponse(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return null;

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;

                if (root.ValueKind != JsonValueKind.Object)
                    return null;

                if (!root.TryGetProperty("data", out var dataElement) ||
                    dataElement.ValueKind != JsonValueKind.Array ||
                    dataElement.GetArrayLength() == 0)
                {
                    return null;
                }

                var first = dataElement[0];

                if (first.ValueKind == JsonValueKind.Object)
                {
                    if (first.TryGetProperty("details", out var details) && details.ValueKind == JsonValueKind.Object)
                    {
                        var fromDetails = GetJsonPropAsString(details,
                            "encrypted_id", "Encrypted_Id", "encryptedId", "id");
                        if (!string.IsNullOrWhiteSpace(fromDetails))
                            return fromDetails;
                    }

                    var fromFirst = GetJsonPropAsString(first,
                        "encrypted_id", "Encrypted_Id", "encryptedId", "id");
                    if (!string.IsNullOrWhiteSpace(fromFirst))
                        return fromFirst;
                }
            }
            catch
            {
                return null;
            }

            return null;
        }

        private static string MapPolyInfoStatusToZohoStatus(int? status)
        {
            if (!status.HasValue)
                return null;

            return status.Value switch
            {
                (int)DoctorStatus.Approve => "Approved",
                (int)DoctorStatus.Reject => "Rejected",
                (int)DoctorStatus.Inactive => "In Active",
                (int)DoctorStatus.InReview => "In Review",
                _ => null
            };
        }

        private static bool IsInvalidZohoIdError(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return false;

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object)
                    return false;

                // Check root level error
                var code = GetJsonPropAsString(root, "code", "Code");
                var message = GetJsonPropAsString(root, "message", "Message");

                if (string.Equals(code, "INVALID_DATA", StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrWhiteSpace(message)
                    && message.Contains("id given seems to be invalid", StringComparison.OrdinalIgnoreCase))
                    return true;

                // Check nested data[0] error structure
                if (root.TryGetProperty("data", out var dataElement) && dataElement.ValueKind == JsonValueKind.Array)
                {
                    if (dataElement.GetArrayLength() > 0)
                    {
                        var firstItem = dataElement[0];
                        if (firstItem.ValueKind == JsonValueKind.Object)
                        {
                            var nestedCode = GetJsonPropAsString(firstItem, "code", "Code");
                            var nestedMessage = GetJsonPropAsString(firstItem, "message", "Message");

                            if (string.Equals(nestedCode, "INVALID_DATA", StringComparison.OrdinalIgnoreCase)
                                && !string.IsNullOrWhiteSpace(nestedMessage)
                                && nestedMessage.Contains("id given seems to be invalid", StringComparison.OrdinalIgnoreCase))
                                return true;
                        }
                    }
                }

                return false;
            }
            catch
            {
                return responseBody.Contains("id given seems to be invalid", StringComparison.OrdinalIgnoreCase);
            }
        }

        private static bool IsZohoStorageExceededError(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return false;

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object)
                    return false;

                var code = GetJsonPropAsString(root, "code", "Code");
                var message = GetJsonPropAsString(root, "message", "Message");

                return string.Equals(code, "INVALID_DATA", StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrWhiteSpace(message)
                    && message.Contains("storage space exceeds", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return responseBody.Contains("storage space exceeds", StringComparison.OrdinalIgnoreCase);
            }
        }

        private static string ExtractZohoErrorMessage(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return null;

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object)
                    return null;

                if (root.TryGetProperty("data", out var dataElement) &&
                    dataElement.ValueKind == JsonValueKind.Array &&
                    dataElement.GetArrayLength() > 0)
                {
                    var first = dataElement[0];
                    if (first.ValueKind == JsonValueKind.Object)
                    {
                        var dataCode = GetJsonPropAsString(first, "code", "Code");
                        var dataMessage = GetJsonPropAsString(first, "message", "Message");

                        if (!string.IsNullOrWhiteSpace(dataCode) && !string.IsNullOrWhiteSpace(dataMessage))
                            return $"{dataCode}: {dataMessage}";

                        if (!string.IsNullOrWhiteSpace(dataMessage))
                            return dataMessage;
                    }
                }

                var code = GetJsonPropAsString(root, "code", "Code");
                var message = GetJsonPropAsString(root, "message", "Message");

                if (!string.IsNullOrWhiteSpace(code) && !string.IsNullOrWhiteSpace(message))
                    return $"{code}: {message}";

                return message ?? code;
            }
            catch
            {
                return null;
            }
        }

        private static bool TryExtractEncryptedId(string value, out string encryptedId)
        {
            encryptedId = null;
            if (string.IsNullOrWhiteSpace(value))
                return false;

            try
            {
                using var doc = JsonDocument.Parse(value);
                var root = doc.RootElement;

                if (root.ValueKind == JsonValueKind.Object)
                {
                    encryptedId = GetJsonPropAsString(root, "Encrypted_Id", "encrypted_id", "encryptedId");
                    return !string.IsNullOrWhiteSpace(encryptedId);
                }

                if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
                {
                    var first = root[0];
                    if (first.ValueKind == JsonValueKind.Object)
                    {
                        encryptedId = GetJsonPropAsString(first, "Encrypted_Id", "encrypted_id", "encryptedId");
                        return !string.IsNullOrWhiteSpace(encryptedId);
                    }
                }
            }
            catch
            {
                return false;
            }

            return false;
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // Private response DTOs (local to this service)
        // ═══════════════════════════════════════════════════════════════════════════

        private class ZohoSingleRecordResponse<T>
        {
            [JsonPropertyName("data")]
            public List<T> Data { get; set; }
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
