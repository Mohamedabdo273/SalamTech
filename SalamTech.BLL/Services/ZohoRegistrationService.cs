using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using SalamTech.BLL.Enums;
using SalamTech.BLL.Extensions;
using SalamTech.BLL.Interfaces;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.ZohoCRM;
using SalamTech.Repositroy.Base;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace SalamTech.BLL.Services
{
    /// <summary>
    /// Zoho CRM service targeting the Registration module (CustomModule22).
    /// URL: https://crm.zoho.com/crm/org886526684/tab/CustomModule22/begin
    /// Inherits all methods from ZohoCrmService but routes API calls to CustomModule22.
    /// </summary>
    public class ZohoRegistrationService : IZohoRegistrationService
    {
        protected readonly ILogger<ZohoCrmService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly SalamTech.DTO.ZohoCRM.ZohoSettings _zohoSettings;
        private readonly IUnitOfWork unitOfWork;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<SalamTech.Core.Entities.User> _userRepository;
        private readonly IRepository<LegalDocumentType> _legalDocumentTypeRepository;
        private readonly IRepository<DoctorDocument> _doctorDocumentRepository;
        private readonly IRepository<Specialist> _specialistRepository;
        private readonly IRepository<SeniorityLevel> _seniorityLevelRepository;
        private readonly IRepository<SalamTech.Core.Entities.Gender> _genderRepository;
        private readonly IRepository<SalamTech.Core.Entities.Country> _countryRepository;
        private readonly IDoctorBLL _doctorBLL;
        private readonly IRepository<DoctorSubSpecialist> _doctorSubSpecialistRepository;
        private readonly IRepository<DoctorCertificate> _doctorCertificateRepository;
        private readonly IRepository<HealthEntity> _healthEntityRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<HealthEntityPhone> _healthEntityPhoneRepository;
        private readonly IRepository<HealthEntityFeatures> _healthEntityFeaturesRepository;
        private readonly IRepository<HealthEntityService> _healthEntityServiceRepository;
        private readonly IRepository<HealthEntity_InsuranceCompanies> _healthEntityInsuranceCompaniesRepository;
        private readonly IRepository<Service> _serviceRepository;
        private readonly IRepository<features> _featuresRepository;
        private readonly IRepository<Insurance_Companies> _insuranceCompaniesRepository;
        private readonly IRepository<City> _cityRepository;
        private readonly IRepository<Area> _areaRepository;
        private readonly IRepository<DoctorWorkingDay> _doctorWorkingDayRepository;
        private readonly IRepository<DoctorWorkingDayTime> _doctorWorkingDayTimeRepository;
        private readonly IRepository<Day> _dayRepository;
        private readonly IRepository<MedicalExaminationType> _medicalExaminationTypeRepository;
        private readonly IRepository<DoctorMedicalExaminationType> _doctorMedicalExaminationTypeRepository;
        private readonly IUserBLL _userBLL;

        protected virtual string DoctorsEndpoint => "CustomModule22";
        private static string DoctorRegistrationFetchFields => string.Join(",", new[]
        {
            "id",
            "First_Name",
            "BirthDay",
            "Clinic_License_Photo",
            "Code",
            "Connected_To__s",
            "Pick_List_1",
            "Created_By",
            "Doctor_Info",
            "Doctor_Info_Arabic",
            "Doctor_Stage1",
            "Owner",
            "Email",
            "Email_1",
            "Email_Opt_Out",
            "Facebook_Account",
            "Name",
            "Full_Name",
            "Gender_Name",
            "LastName",
            "License_Number",
            "Medical_License_Photo",
            "Middel_Name",
            "Modified_By",
            "National_ID",
            "National_Id_Photo1",
            "National_Id_Photo2",
            "NickName",
            "Password",
            "Phone_Number",
            "Record_Image",
            "Secondary_Email",
            "Seniority_Level",
            "Specialty_Name",
            "Subspecialties",
            "Syndicate_ID",
            "Syndicate_Id_Photo",
            "Tag",
            "Website",
            "field1",
            "field2",
            "field3",
            "field4",
            "field"
        });
        private const string DoctorCertificatesEndpoint = "CustomModule5";
        private const string ClinicRegistrationEndpoint = "CustomModule6";
        private const string ScheduleRegistrationEndpoint = "CustomModule7";
        private const string UpsertAction = "/upsert";

        private readonly IZohoTokenService _zohoTokenService;
        // Zoho record id returned by the last successful upsert, keyed by doctor Code (see SyncDoctorToZohoAndSaveZohoIdAsync).
        private readonly Dictionary<string, string> _upsertedZohoIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public ZohoRegistrationService(
                ILogger<ZohoCrmService> logger,
                IHttpClientFactory httpClientFactory,
                IOptions<SalamTech.DTO.ZohoCRM.ZohoSettings> zohoOptions,
                IConfiguration configuration,
                IUnitOfWork unitOfWork,
                IRepository<Doctor> doctorRepository,
                IRepository<SalamTech.Core.Entities.User> userRepository,
                IRepository<LegalDocumentType> legalDocumentTypeRepository,
                IRepository<DoctorDocument> doctorDocumentRepository,
                IRepository<Specialist> specialistRepository,
                IRepository<SeniorityLevel> seniorityLevelRepository,
                IRepository<SalamTech.Core.Entities.Gender> genderRepository,
                IRepository<SalamTech.Core.Entities.Country> countryRepository,
                IRepository<DoctorSubSpecialist> doctorSubSpecialistRepository,
                IRepository<DoctorCertificate> doctorCertificateRepository,
                IRepository<HealthEntity> healthEntityRepository,
                IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
                IRepository<HealthEntityPhone> healthEntityPhoneRepository,
                IRepository<HealthEntityFeatures> healthEntityFeaturesRepository,
                IRepository<HealthEntityService> healthEntityServiceRepository,
                IRepository<HealthEntity_InsuranceCompanies> healthEntityInsuranceCompaniesRepository,
                IRepository<Service> serviceRepository,
                IRepository<features> featuresRepository,
                IRepository<Insurance_Companies> insuranceCompaniesRepository,
                IRepository<City> cityRepository,
                IRepository<Area> areaRepository,
                IRepository<DoctorWorkingDay> doctorWorkingDayRepository,
                IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepository,
                IRepository<Day> dayRepository,
                IRepository<MedicalExaminationType> medicalExaminationTypeRepository,
                IRepository<DoctorMedicalExaminationType> doctorMedicalExaminationTypeRepository,
                IDoctorBLL doctorBLL,
                IUserBLL userBLL,
                IZohoTokenService zohoTokenService)
            {
                _logger = logger;
                _httpClientFactory = httpClientFactory;
                _zohoTokenService = zohoTokenService;
                _configuration = configuration;
                _zohoSettings = zohoOptions?.Value ?? new SalamTech.DTO.ZohoCRM.ZohoSettings();
                this.unitOfWork = unitOfWork;
                _doctorRepository = doctorRepository;
                _userRepository = userRepository;
                _legalDocumentTypeRepository = legalDocumentTypeRepository;
                _doctorDocumentRepository = doctorDocumentRepository;
                _specialistRepository = specialistRepository;
                _seniorityLevelRepository = seniorityLevelRepository;
                _genderRepository = genderRepository;
                _countryRepository = countryRepository;
                _doctorBLL = doctorBLL;
                _doctorSubSpecialistRepository = doctorSubSpecialistRepository;
                _doctorCertificateRepository = doctorCertificateRepository;
                _healthEntityRepository = healthEntityRepository;
                _healthEntityDoctorRepository = healthEntityDoctorRepository;
                _healthEntityPhoneRepository = healthEntityPhoneRepository;
                _healthEntityFeaturesRepository = healthEntityFeaturesRepository;
                _healthEntityServiceRepository = healthEntityServiceRepository;
                _healthEntityInsuranceCompaniesRepository = healthEntityInsuranceCompaniesRepository;
                _serviceRepository = serviceRepository;
                _featuresRepository = featuresRepository;
                _insuranceCompaniesRepository = insuranceCompaniesRepository;
                _cityRepository = cityRepository;
                _areaRepository = areaRepository;
                _doctorWorkingDayRepository = doctorWorkingDayRepository;
                _doctorWorkingDayTimeRepository = doctorWorkingDayTimeRepository;
                _dayRepository = dayRepository;
                _medicalExaminationTypeRepository = medicalExaminationTypeRepository;
                _doctorMedicalExaminationTypeRepository = doctorMedicalExaminationTypeRepository;
                _userBLL = userBLL;
            } 

            // ===== DoctorDocument helpers (download & save from Zoho fields) =====
            private async Task SaveDoctorDocumentsFromZohoAsync(Doctor doctor, ZohoRegistrationDoctorDto c)
            {
                if (doctor == null || string.IsNullOrWhiteSpace(c?.Id)) return;

                // Fixed LegalDocumentTypeId mapping supplied by business
                int? nationalTypeId = 1;
                int? syndicateTypeId = ResolveLegalDocTypeIdByNames("Syndicate");
                int? licenseTypeId = 3;
                int? formTypeId = 5;
                int? approvelTypeId = 6;

                // Medical/Clinic License image-upload fields (CustomModule22)
                await TryUpsertImageUploadFieldAsync(doctor, c.Id, c.MedicalLicensePhoto, "Medical_License_Photo", licenseTypeId, 1, 3, 4, 5);
                await TryUpsertImageUploadFieldAsync(doctor, c.Id, c.ClinicLicensePhoto, "Clinic_License_Photo", licenseTypeId, 2);

                // National ID (up to 2 images)
                await TryUpsertDocAsync(doctor, c.Id, c.NationalIdPhoto1, nationalTypeId, 1);
                await TryUpsertDocAsync(doctor, c.Id, c.NationalIdPhoto2, nationalTypeId, 2);

                // Syndicate ID (single)
                await TryUpsertDocAsync(doctor, c.Id, c.SyndicateIdPhoto, syndicateTypeId, 1);

                // Form and Approvel (singles)
                await TryUpsertDocAsync(doctor, c.Id, c.Form, formTypeId, 1);
                await TryUpsertDocAsync(doctor, c.Id, c.Approval, approvelTypeId, 1);
            }

            /// <summary>
            /// Map Zoho image/document field names to LegalDocumentTypeId and DocumentOrder
            /// </summary>
            private (int? LegalDocTypeId, int DocumentOrder) MapImageFieldToDocumentType(string fieldName)
            {
                return fieldName switch
                {
                    "National_Id_Photo1" => (1, 1),
                    "National_Id_Photo2" => (1, 2),
                    "Syndicate_Id_Photo" => (ResolveLegalDocTypeIdByNames("Syndicate"), 1),
                    "Medical_License_Photo" => (3, 1),
                    "Clinic_License_Photo" => (3, 2),
                    "Medical_License_Photo_1" => (3, 1),
                    "Medical_License_Photo_2" => (3, 2),
                    "Medical_License_Photo_3" => (3, 3),
                    "Medical_License_Photo_4" => (3, 4),
                    "Form" => (5, 1),
                    "Approvel" => (6, 1),
                    _ => (null, 0)
                };
            }



            private async Task CreateDoctorSubSpecialistsFromZohoAsync(Doctor doctor, IEnumerable<string> subspecialties)
            {
                if (doctor == null)
                    return;

                try
                {
                    var existingSubSpecs = await _doctorSubSpecialistRepository
                        .Where(ds => ds.DoctorId == doctor.Id)
                        .ToListAsync();

                    foreach (var existing in existingSubSpecs)
                    {
                        _doctorSubSpecialistRepository.Delete(existing);
                    }

                    var subspecialtyNames = (subspecialties ?? Enumerable.Empty<string>())
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Select(s => s.Trim())
                        .ToList();

                    if (!subspecialtyNames.Any())
                        return;

                    var allSpecialists = _specialistRepository.GetAll().ToList();

                    foreach (var name in subspecialtyNames)
                    {
                        var englishName = ExtractEnglishPart(name);
                        var specialist = allSpecialists.FirstOrDefault(s =>
                            !s.Inactive &&
                            !string.IsNullOrWhiteSpace(s.Name) &&
                            s.Name.Equals(englishName, StringComparison.OrdinalIgnoreCase));

                        if (specialist != null)
                        {
                            var doctorSubSpec = new DoctorSubSpecialist
                            {
                                DoctorId = doctor.Id,
                                SubSpecialistId = specialist.Id
                            };
                            await _doctorSubSpecialistRepository.AddAsync(doctorSubSpec);

                            _logger.LogInformation("Created DoctorSubSpecialist: DoctorId={DoctorId}, SubSpecialistId={SubSpecialistId}, Name={Name}",
                                doctor.Id, specialist.Id, name);
                        }
                        else
                        {
                            _logger.LogWarning("Subspecialty not found in Specialist table: {Name}", name);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating DoctorSubSpecialists for DoctorId {DoctorId}", doctor.Id);
                }
            }

            private int? ResolveLegalDocTypeIdByNames(params string[] names)
            {
                try
                {
                    if (names == null || names.Length == 0) return null;
                    // Materialize to memory to allow StringComparison in .Contains()
                    var all = _legalDocumentTypeRepository.GetAll().ToList();
                    var item = all.FirstOrDefault(t =>
                        names.Any(n => (!string.IsNullOrWhiteSpace(t.Name) && t.Name.Contains(n, StringComparison.OrdinalIgnoreCase)) ||
                                       (!string.IsNullOrWhiteSpace(t.NameAr) && t.NameAr.Contains(n, StringComparison.OrdinalIgnoreCase))));
                    return item?.Id;
                }
                catch { return null; }
            }

            private async Task TryUpsertImageUploadFieldAsync(
                Doctor doctor,
                string contactId,
                IEnumerable<ZohoImageUploadDto> images,
                string fieldApiName,
                int? legalTypeId,
                params int[] documentOrders)
            {
                if (legalTypeId == null || doctor == null || string.IsNullOrWhiteSpace(contactId) || images == null || documentOrders == null || documentOrders.Length == 0)
                    return;

                if (doctor.Id <= 0)
                {
                    _logger.LogWarning("Cannot save {FieldApiName} documents before doctor is persisted", fieldApiName);
                    return;
                }

                var imageList = images.Where(i => i != null).ToList();
                if (!imageList.Any())
                {
                    _logger.LogDebug("No images found in Zoho field {FieldApiName} for record {RecordId}", fieldApiName, contactId);
                    return;
                }

                for (int i = 0; i < imageList.Count && i < documentOrders.Length; i++)
                {
                    var singleImage = new List<ZohoImageUploadDto> { imageList[i] };
                    var path = await DownloadImageUploadFieldAsync(DoctorsEndpoint, contactId, fieldApiName, singleImage);
                    if (string.IsNullOrWhiteSpace(path))
                    {
                        path = await TryDownloadImageUploadAsync(singleImage, contactId);
                    }

                    if (string.IsNullOrWhiteSpace(path))
                    {
                        _logger.LogWarning(
                            "Failed to download {FieldApiName} image {ImageIndex} for doctor {DoctorId}. Image: {Image}",
                            fieldApiName, i + 1, doctor.Id, imageList[i]);
                        continue;
                    }

                    await UpsertDoctorDocumentByPathAsync(doctor, legalTypeId.Value, documentOrders[i], path);
                }
            }

            private async Task TryUpsertDocAsync(Doctor doctor, string contactId, object zohoFieldValue, int? legalTypeId, int order)
            {
                if (legalTypeId == null || doctor == null || string.IsNullOrWhiteSpace(contactId) || zohoFieldValue == null) return;

                var newPath = await TryDownloadFromFieldAsync(contactId, zohoFieldValue);
                if (string.IsNullOrWhiteSpace(newPath)) return;

                await UpsertDoctorDocumentByPathAsync(doctor, legalTypeId.Value, order, newPath);
            }

            private async Task UpsertDoctorDocumentByPathAsync(Doctor doctor, int legalTypeId, int order, string newPath)
            {
                if (doctor == null || doctor.Id <= 0 || string.IsNullOrWhiteSpace(newPath))
                    return;

                var exists = await _doctorDocumentRepository
                    .Where(d => d.DoctorId == doctor.Id && d.LegalDocumentTypeId == legalTypeId && d.DocumentOrder == order)
                    .FirstOrDefaultAsync();

                if (exists == null)
                {
                    var doc = new DoctorDocument
                    {
                        DoctorId = doctor.Id,
                        LegalDocumentTypeId = legalTypeId,
                        DocumentOrder = order,
                        DocumentUrl = newPath,
                        CrreatedDate = DateTime.UtcNow
                    };
                    await _doctorDocumentRepository.AddAsync(doc);
                    _logger.LogInformation(
                        "Created DoctorDocument for doctor {DoctorId}, type {LegalTypeId}, order {Order}",
                        doctor.Id, legalTypeId, order);
                }
                else
                {
                    try
                    {
                        var oldPhysical = GetPhysicalPathFromDbUrl(exists.DocumentUrl, Path.Combine("Images", "Doctor", "Document"));
                        if (!string.IsNullOrWhiteSpace(oldPhysical) && File.Exists(oldPhysical) &&
                            !string.Equals(exists.DocumentUrl, newPath, StringComparison.OrdinalIgnoreCase))
                        {
                            File.Delete(oldPhysical);
                        }
                    }
                    catch { /* ignore */ }

                    exists.DocumentUrl = newPath;
                    exists.CrreatedDate = DateTime.UtcNow;
                }
            }

            private async Task<string> TryDownloadFromFieldAsync(string recordId, object fieldValue)
            {
                if (fieldValue == null) return null;

                if (fieldValue is ZohoImageUploadDto uploadDto)
                {
                    return await TryDownloadImageUploadAsync(new List<ZohoImageUploadDto> { uploadDto }, recordId);
                }

                var (fieldsAttachmentId, fileId, downloadUrl) = ExtractZohoImageIds(fieldValue);
                string savedPath = null;
                if (!string.IsNullOrWhiteSpace(downloadUrl))
                    savedPath = await DownloadAndSaveDocumentFromUrlAsync(downloadUrl);
                if (string.IsNullOrWhiteSpace(savedPath) && !string.IsNullOrWhiteSpace(fieldsAttachmentId))
                    savedPath = await DownloadAndSaveFieldAttachmentDocAsync(recordId, fieldsAttachmentId);
                if (string.IsNullOrWhiteSpace(savedPath) && !string.IsNullOrWhiteSpace(fileId))
                    savedPath = await DownloadAndSaveFileByFileIdDocAsync(fileId);
                return savedPath;
            }

            // Document-specific downloaders (store under Images/Doctor/Document)
            private async Task<string> DownloadAndSaveDocumentFromUrlAsync(
                string documentUrl,
                string storageFolder = "Images/Doctor/Document",
                string blobFolder = "Doctor/Document")
            {
                try
                {
                    _logger.LogInformation("DownloadAndSaveDocumentFromUrlAsync started. URL: {DocumentUrl}", documentUrl);

                    if (!LooksLikeHttpUrl(documentUrl))
                    {
                        _logger.LogWarning("URL failed LooksLikeHttpUrl check: {DocumentUrl}", documentUrl);
                        return null;
                    }

                    // Use authenticated client if it's a Zoho URL, otherwise use regular HttpClient
                    HttpClient client = null;
                    bool isZohoUrl = documentUrl.Contains("zohoapis.com");

                    if (isZohoUrl)
                    {
                        _logger.LogInformation("Detected Zoho URL, using authenticated client");
                        client = await GetAuthenticatedHttpClientAsync();
                    }
                    else
                    {
                        _logger.LogInformation("Non-Zoho URL, using regular HttpClient");
                        client = new HttpClient();
                    }

                    _logger.LogInformation("Sending GET request to: {Url}", documentUrl);
                    var response = await client.GetAsync(documentUrl, HttpCompletionOption.ResponseHeadersRead);

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("Failed to download document from URL. Status: {Status}, Reason: {Reason}, URL: {Url}",
                            response.StatusCode, response.ReasonPhrase, documentUrl);
                        return null;
                    }

                    _logger.LogInformation("HTTP response successful (Status: {Status}). Reading content type...", response.StatusCode);

                    var mediaType = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                    _logger.LogInformation("Media type from response: {MediaType}", mediaType ?? "null");

                    var isBinaryContent = string.IsNullOrWhiteSpace(mediaType) ||
                                          mediaType == "application/octet-stream" ||
                                          mediaType == "binary/octet-stream";

                    if (!isBinaryContent && (!mediaType.StartsWith("image/") || mediaType.Contains("svg")))
                    {
                        _logger.LogError("Invalid media type for document. MediaType: {MediaType}", mediaType ?? "null");
                        return null;
                    }

                    var ext = GuessImageExtension(mediaType);
                    _logger.LogInformation("Guessed image extension: {Extension}", ext);

                    await using var stream = await response.Content.ReadAsStreamAsync();
                    _logger.LogInformation("Reading stream...");

                    Image image;
                    try
                    {
                        image = Image.Load(stream);
                        _logger.LogInformation("Image loaded successfully from stream. Size: {Width}x{Height}", image.Width, image.Height);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to load image from URL stream. URL: {Url}", documentUrl);
                        return null;
                    }

                    image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));
                    _logger.LogInformation("Image resized to max 700x700");

                    var folderName = storageFolder.Replace('/', Path.DirectorySeparatorChar);
                    var pathToSave = Path.Combine(ResolveImageStorageBasePath(), folderName);
                    Directory.CreateDirectory(pathToSave);
                    _logger.LogInformation("Save directory ensured: {PathToSave}", pathToSave);

                    var fileName = Guid.NewGuid().ToString() + ext;
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = "/" + storageFolder.Trim('/').Replace('\\', '/') + "/" + fileName;

                    await using (var fs = new FileStream(fullPath, FileMode.Create))
                    {
                        if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase))
                            image.SaveAsPng(fs);
                        else
                            image.SaveAsJpeg(fs);
                    }

                    _logger.LogInformation("? Successfully saved document from URL. DBPath: {DbPath}, PhysicalPath: {PhysicalPath}", dbPath, fullPath);
                    var blobUrl = await TryUploadSavedImageToBlobAsync(fullPath, blobFolder, ext);
                    if (!string.IsNullOrWhiteSpace(blobUrl))
                    {
                        return blobUrl;
                    }
                    return ImagePathHelper.ToBlobImageUrl(dbPath.Replace("\\", "/"));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error downloading document from URL: {DocumentUrl}", documentUrl);
                    return null;
                }
            }

            private async Task<string> DownloadAndSaveFieldAttachmentDocAsync(
                string recordId,
                string fieldsAttachmentId,
                string module = null,
                string storageFolder = "Images/Doctor/Document",
                string blobFolder = "Doctor/Document")
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var resolvedModule = string.IsNullOrWhiteSpace(module) ? DoctorsEndpoint : module;
                var url = BuildApiUrl($"{resolvedModule}/{recordId}/actions/download_fields_attachment?fields_attachment_id={Uri.EscapeDataString(fieldsAttachmentId)}");
                _logger.LogInformation("?? Downloading field attachment from URL: {Url}, RecordId: {RecordId}, AttachmentId: {AttachmentId}",
                    url, recordId, fieldsAttachmentId);

                var resp = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorBody = await resp.Content.ReadAsStringAsync();
                    if (errorBody?.Length > 500) errorBody = errorBody.Substring(0, 500) + "...";
                    _logger.LogWarning("? Field attachment download failed. RecordId: {RecordId}, AttachmentId: {AttachmentId}, Status: {Status}, Reason: {Reason}, Body: {Body}",
                        recordId, fieldsAttachmentId, resp.StatusCode, resp.ReasonPhrase, errorBody);
                    return null;
                }

                var mediaType = resp.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                _logger.LogInformation("?? Field attachment Content-Type: {MediaType} for AttachmentId: {AttachmentId}",
                    mediaType ?? "null", fieldsAttachmentId);

                // ? Allow binary/octet-stream (Zoho sometimes returns this for images)
                var isBinaryContent = string.IsNullOrWhiteSpace(mediaType) ||
                                      mediaType == "application/octet-stream" ||
                                      mediaType == "binary/octet-stream";

                if (!isBinaryContent && (!mediaType.StartsWith("image/") || mediaType.Contains("svg")))
                {
                    _logger.LogWarning("?? Invalid media type for field attachment. RecordId: {RecordId}, AttachmentId: {AttachmentId}, MediaType: {MediaType}",
                        recordId, fieldsAttachmentId, mediaType ?? "null");
                    return null;
                }

                if (isBinaryContent)
                {
                    _logger.LogInformation("?? Binary content detected, will attempt to load as image. AttachmentId: {AttachmentId}", fieldsAttachmentId);
                }

                var ext = GuessImageExtension(mediaType);
                await using var stream = await resp.Content.ReadAsStreamAsync();
                Image image;
                try
                {
                    image = Image.Load(stream);
                    _logger.LogInformation("? Successfully loaded image from field attachment. AttachmentId: {AttachmentId}, Size: {Width}x{Height}",
                        fieldsAttachmentId, image.Width, image.Height);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "? Failed to load image from field attachment stream. RecordId: {RecordId}, AttachmentId: {AttachmentId}",
                        recordId, fieldsAttachmentId);
                    return null;
                }

                image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                var folderName = storageFolder.Replace('/', Path.DirectorySeparatorChar);
                var pathToSave = Path.Combine(ResolveImageStorageBasePath(), folderName);
                Directory.CreateDirectory(pathToSave);

                var fileName = Guid.NewGuid().ToString() + ext;
                var fullPath = Path.Combine(pathToSave, fileName);
                var dbPath = "/" + storageFolder.Trim('/').Replace('\\', '/') + "/" + fileName;

                await using (var fs = new FileStream(fullPath, FileMode.Create))
                {
                    if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase)) image.SaveAsPng(fs);
                    else image.SaveAsJpeg(fs);
                }

                _logger.LogInformation("?? Successfully saved field attachment. AttachmentId: {AttachmentId}, Path: {DbPath}",
                    fieldsAttachmentId, dbPath);
                var blobUrl = await TryUploadSavedImageToBlobAsync(fullPath, blobFolder, ext);
                if (!string.IsNullOrWhiteSpace(blobUrl))
                {
                    return blobUrl;
                }
                return ImagePathHelper.ToBlobImageUrl(dbPath.Replace("\\", "/"));
            }

            private async Task<string> DownloadAndSaveFileByFileIdDocAsync(string fileId)
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var url = BuildApiUrl($"files?id={Uri.EscapeDataString(fileId)}");
                _logger.LogInformation("?? Downloading file by ID from URL: {Url}, FileId: {FileId}", url, fileId);

                var resp = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorBody = await resp.Content.ReadAsStringAsync();
                    if (errorBody?.Length > 500) errorBody = errorBody.Substring(0, 500) + "...";
                    _logger.LogWarning("? File download by ID failed. FileId: {FileId}, Status: {Status}, Reason: {Reason}, Body: {Body}",
                        fileId, resp.StatusCode, resp.ReasonPhrase, errorBody);
                    return null;
                }

                var mediaType = resp.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                _logger.LogInformation("?? File Content-Type: {MediaType} for FileId: {FileId}",
                    mediaType ?? "null", fileId);

                // ? Allow binary/octet-stream (Zoho sometimes returns this for images)
                var isBinaryContent = string.IsNullOrWhiteSpace(mediaType) ||
                                      mediaType == "application/octet-stream" ||
                                      mediaType == "binary/octet-stream";

                if (!isBinaryContent && (!mediaType.StartsWith("image/") || mediaType.Contains("svg")))
                {
                    _logger.LogWarning("?? Invalid media type for file. FileId: {FileId}, MediaType: {MediaType}",
                        fileId, mediaType ?? "null");
                    return null;
                }

                if (isBinaryContent)
                {
                    _logger.LogInformation("?? Binary content detected, will attempt to load as image. FileId: {FileId}", fileId);
                }

                var ext = GuessImageExtension(mediaType);
                await using var stream = await resp.Content.ReadAsStreamAsync();
                Image image;
                try
                {
                    image = Image.Load(stream);
                    _logger.LogInformation("? Successfully loaded image from stream. FileId: {FileId}, Size: {Width}x{Height}",
                        fileId, image.Width, image.Height);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "? Failed to load image from file stream. FileId: {FileId}", fileId);
                    return null;
                }

                image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                var folderName = Path.Combine("Images", "Doctor", "Document");
                var pathToSave = Path.Combine(ResolveImageStorageBasePath(), folderName);
                Directory.CreateDirectory(pathToSave);

                var fileName = Guid.NewGuid().ToString() + ext;
                var fullPath = Path.Combine(pathToSave, fileName);
                var dbPath = "/Images/Doctor/Document/" + fileName;

                await using (var fs = new FileStream(fullPath, FileMode.Create))
                {
                    if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase)) image.SaveAsPng(fs);
                    else image.SaveAsJpeg(fs);
                }

                _logger.LogInformation("?? Successfully saved file. FileId: {FileId}, Path: {DbPath}", fileId, dbPath);
                var blobUrl = await TryUploadSavedImageToBlobAsync(fullPath, "Doctor/Document", ext);
                if (!string.IsNullOrWhiteSpace(blobUrl))
                {
                    return blobUrl;
                }
                return ImagePathHelper.ToBlobImageUrl(dbPath.Replace("\\", "/"));
            }

            // ===================== Auth =====================
            private async Task<string> GetAccessTokenAsync()
            {
                return await _zohoTokenService.GetAccessTokenAsync();
            }

            private async Task<HttpClient> GetAuthenticatedHttpClientAsync()
            {
                var client = _httpClientFactory.CreateClient();
                var token = await _zohoTokenService.GetAccessTokenAsync();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Zoho-oauthtoken", token);
                return client;
            }

        private string BuildApiUrl(string endpoint)
        {
            if (string.IsNullOrWhiteSpace(_zohoSettings?.ApiBaseUrl))
                throw new InvalidOperationException("Zoho API base URL is not configured");

            if (string.IsNullOrWhiteSpace(endpoint))
                throw new InvalidOperationException("Zoho API endpoint is not configured");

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

        private void ValidateZohoAuthSettings()
            {
                var missing = new List<string>();
                if (string.IsNullOrWhiteSpace(_zohoSettings?.ClientId)) missing.Add("Zoho:ClientId");
                if (string.IsNullOrWhiteSpace(_zohoSettings?.ClientSecret)) missing.Add("Zoho:ClientSecret");
                if (string.IsNullOrWhiteSpace(_zohoSettings?.RefreshToken)) missing.Add("Zoho:RefreshToken");
                if (string.IsNullOrWhiteSpace(_zohoSettings?.ApiBaseUrl)) missing.Add("Zoho:ApiBaseUrl");

                if (missing.Count > 0)
                    throw new InvalidOperationException("Missing Zoho configuration values: " + string.Join(", ", missing));
            }

            private string GetEffectiveAuthUrl()
            {
                var configured = _zohoSettings?.AuthUrl;
                if (string.IsNullOrWhiteSpace(configured))
                    configured = "https://accounts.zoho.com/oauth/v2/token";

                if (string.IsNullOrWhiteSpace(_zohoSettings?.ApiBaseUrl) ||
                    !Uri.TryCreate(_zohoSettings.ApiBaseUrl, UriKind.Absolute, out var apiUri))
                {
                    return configured;
                }

                var apiHost = apiUri.Host.ToLowerInvariant();
                string preferredAuthHost = null;

                if (apiHost.Contains("zohoapis.eu")) preferredAuthHost = "accounts.zoho.eu";
                else if (apiHost.Contains("zohoapis.in")) preferredAuthHost = "accounts.zoho.in";
                else if (apiHost.Contains("zohoapis.com.au")) preferredAuthHost = "accounts.zoho.com.au";
                else if (apiHost.Contains("zohoapis.jp")) preferredAuthHost = "accounts.zoho.jp";
                else if (apiHost.Contains("zohoapis.com.cn")) preferredAuthHost = "accounts.zoho.com.cn";
                else if (apiHost.Contains("zohoapis.sa")) preferredAuthHost = "accounts.zoho.sa";
                else if (apiHost.Contains("zohoapis.com")) preferredAuthHost = "accounts.zoho.com";

                if (string.IsNullOrWhiteSpace(preferredAuthHost))
                    return configured;

                if (Uri.TryCreate(configured, UriKind.Absolute, out var configuredUri) &&
                    string.Equals(configuredUri.Host, preferredAuthHost, StringComparison.OrdinalIgnoreCase))
                {
                    return configured;
                }

                var resolved = $"https://{preferredAuthHost}/oauth/v2/token";
                _logger.LogWarning("Zoho auth URL adjusted by API base URL datacenter. Configured: {ConfiguredAuthUrl}, Resolved: {ResolvedAuthUrl}",
                    configured, resolved);
                return resolved;
            }

            private static bool IsZohoTokenRateLimit(string responseContent)
            {
                if (string.IsNullOrWhiteSpace(responseContent))
                    return false;

                try
                {
                    using var doc = JsonDocument.Parse(responseContent);
                    if (doc.RootElement.TryGetProperty("error_description", out var desc) && desc.ValueKind == JsonValueKind.String)
                    {
                        var s = desc.GetString();
                        return !string.IsNullOrWhiteSpace(s) && s.Contains("too many requests", StringComparison.OrdinalIgnoreCase);
                    }
                }
                catch
                {
                    // Fall back to plain text check if response is not JSON.
                }

                return responseContent.Contains("too many requests", StringComparison.OrdinalIgnoreCase);
            }

            private static string ExtractZohoErrorSummary(string responseContent)
            {
                if (string.IsNullOrWhiteSpace(responseContent))
                    return "Empty response body";

                try
                {
                    using var doc = JsonDocument.Parse(responseContent);
                    var code = doc.RootElement.TryGetProperty("error", out var c) && c.ValueKind == JsonValueKind.String
                        ? c.GetString()
                        : null;
                    var description = doc.RootElement.TryGetProperty("error_description", out var d) && d.ValueKind == JsonValueKind.String
                        ? d.GetString()
                        : null;

                    if (!string.IsNullOrWhiteSpace(code) || !string.IsNullOrWhiteSpace(description))
                    {
                        return $"{code ?? "unknown_error"}: {description ?? "no description"}";
                    }
                }
                catch
                {
                    // Keep raw body fallback
                }

                return responseContent.Length > 500 ? responseContent.Substring(0, 500) + "..." : responseContent;
            }

            private static int? TryGetRetryAfterSeconds(HttpResponseMessage response)
            {
                if (response?.Headers?.RetryAfter == null)
                    return null;

                var retryAfter = response.Headers.RetryAfter;
                if (retryAfter.Delta.HasValue)
                {
                    return Math.Max(1, (int)Math.Ceiling(retryAfter.Delta.Value.TotalSeconds));
                }

                if (retryAfter.Date.HasValue)
                {
                    var seconds = (int)Math.Ceiling((retryAfter.Date.Value.UtcDateTime - DateTime.UtcNow).TotalSeconds);
                    return seconds > 0 ? seconds : 1;
                }

                return null;
            }

            // ===================== Sync/Upsert/Delete =====================
            public async Task<bool> SyncDoctorsToZohoAsync(int skip, int take)
            {
                var client = await GetAuthenticatedHttpClientAsync();
                int successCount = 0;
                int failCount = 0;

                try
                {
                    _logger.LogInformation("Starting doctor sync to Zoho CRM");

                    var baseDoctorsQuery = _doctorRepository.GetAllAsNoTracking()
                        .Where(d => d.StatusId == 1 && d.HealthEntityDoctors.Any(hed => hed.HealthEntity.HealthEntityTypeId == 1));

                    var totalMatchedDoctors = await baseDoctorsQuery.CountAsync();
                    _logger.LogInformation(
                        "Doctor sync filter matched {TotalMatchedDoctors} doctors before pagination. Filter: StatusId=1 AND has clinic HealthEntityTypeId=1. Skip={Skip}, Take={Take}",
                        totalMatchedDoctors,
                        skip,
                        take);

                    var doctors = await _doctorRepository.GetAllAsNoTracking()
                        .Include(d => d.User)
                        .Include(d => d.SeniorityLevel)
                        .Include(d => d.Specialist)
                        .Include(d => d.Gender)
                        .Include(d => d.Nationality)
                        .Include(d => d.DoctorCertificates)
                        .Include(d => d.DoctorDocuments)
                            .ThenInclude(dd => dd.LegalDocumentType)
                        .Include(d => d.DoctorSubSpecialists)
                            .ThenInclude(ds => ds.SubSpecialist)
                        .Where(d => d.StatusId == 1 && d.HealthEntityDoctors.Any(hed => hed.HealthEntity.HealthEntityTypeId == 1))
                        .Skip(skip).Take(take).ToListAsync();

                    _logger.LogInformation(
                        "Doctor sync pagination selected {SelectedDoctorsCount} doctors. Skip={Skip}, Take={Take}, TotalMatchedBeforePagination={TotalMatchedDoctors}",
                        doctors.Count,
                        skip,
                        take,
                        totalMatchedDoctors);

                    if (doctors.Count > 0)
                    {
                        _logger.LogInformation(
                            "Selected doctor codes for current sync batch: {DoctorCodes}",
                            string.Join(", ", doctors.Select(d => !string.IsNullOrWhiteSpace(d.Code) ? d.Code : $"DoctorId:{d.Id}")));
                    }

                    if (doctors.Count == 0)
                    {
                        if (totalMatchedDoctors > 0 && skip >= totalMatchedDoctors)
                        {
                            _logger.LogWarning(
                                "No doctors selected because pagination is out of range. TotalMatchedBeforePagination={TotalMatchedDoctors}, Skip={Skip}, Take={Take}",
                                totalMatchedDoctors,
                                skip,
                                take);
                        }
                        else
                        {
                            _logger.LogWarning(
                                "No doctors matched sync filter. Filter: StatusId=1 AND has clinic HealthEntityTypeId=1. Skip={Skip}, Take={Take}",
                                skip,
                                take);
                        }
                    }

                    var zohoDoctors = doctors.Select(doctor =>
                    {
                        // Split full name into parts by asterisk (*)
                        var nameParts = (doctor.FullName ?? string.Empty).Split('*');
                        var namePartsAr = (doctor.FullNameAr ?? string.Empty).Split('*');
                        var fullNameWithSpaces = (doctor.FullName ?? string.Empty).Replace('*', ' ');
                        var fullNameArWithSpaces = (doctor.FullNameAr ?? string.Empty).Replace('*', ' ');
                        var sortedCertificates = doctor.DoctorCertificates?
                            .OrderByDescending(c => c.CreatedDate)
                            .ToList() ?? new List<DoctorCertificate>();
                        var primaryCertificate = sortedCertificates.ElementAtOrDefault(0);
                        var certificatesSummary = doctor.DoctorCertificates == null
                            ? string.Empty
                            : string.Join(", ", doctor.DoctorCertificates
                                .OrderByDescending(c => c.CreatedDate)
                                .Where(c => !string.IsNullOrWhiteSpace(c.Title) || !string.IsNullOrWhiteSpace(c.TitleAr))
                                .Select(c => !string.IsNullOrWhiteSpace(c.Title) ? c.Title : c.TitleAr));

                        // Get document URLs by type
                        var nationalIdDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 1).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                        var syndicateDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentType?.Name?.Contains("Syndicate") == true).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                        var licenseDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 3).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                        var formDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 5).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                        var approvalDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 6).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                        var bilingualCountry = BuildBilingualValue(doctor.Nationality?.Name, doctor.Nationality?.NameAr);
                        var bilingualGender = BuildBilingualValue(doctor.Gender?.Name, doctor.Gender?.NameAr);
                        var bilingualSeniority = BuildBilingualValue(doctor.SeniorityLevel?.Name, doctor.SeniorityLevel?.NameAr);
                        var bilingualSpeciality = BuildBilingualValue(doctor.Specialist?.Name, doctor.Specialist?.NameAr);
                        var bilingualSubspecialties = doctor.DoctorSubSpecialists?
                            .Where(ds => ds.SubSpecialist != null)
                            .Select(ds => BuildBilingualValue(ds.SubSpecialist.Name, ds.SubSpecialist.NameAr))
                            .Where(name => !string.IsNullOrWhiteSpace(name))
                            .ToList() ?? new List<string>();

                        return new ZohoRegistrationDoctorDto
                        {
                            // IDs and Code
                            Id = doctor.Code,
                            DoctorCode = doctor.Code,
                            UserId = doctor.UserId,

                            // Names - English (split by *)
                            DoctorName = fullNameWithSpaces,
                            FullName = fullNameWithSpaces,
                            FirstName = nameParts.Length > 0 ? nameParts[0].Trim() : "Doctor",
                            MiddleName = nameParts.Length > 1 ? nameParts[1].Trim() : "",
                            LastName = nameParts.Length > 2 ? nameParts[2].Trim() : (nameParts.Length > 0 ? nameParts[0].Trim() : "Doctor"),
                            NickNameEnglish = doctor.NickName,
                            NickName = doctor.NickName,
                            Country = bilingualCountry,
                            // Names - Arabic (split by *)
                            FullNameAr = fullNameArWithSpaces,
                            FirstNameArabic = namePartsAr.Length > 0 ? namePartsAr[0].Trim() : "",
                            MiddleNameArabic = namePartsAr.Length > 1 ? namePartsAr[1].Trim() : "",
                            LastNameArabic = namePartsAr.Length > 2 ? namePartsAr[2].Trim() : (namePartsAr.Length > 0 ? namePartsAr[0].Trim() : ""),
                            NickNameArabic = doctor.NickNameAr,
                            NickNameAr = doctor.NickNameAr,

                            // Contact Information
                            Mobile = doctor.User?.Phone,
                            PhoneNumber = doctor.User?.Phone,
                            Email = SanitizeEmail(doctor.User?.Email),

                            // Personal Information
                            Salutation = GetSalutation(doctor.GenderId),
                            GenderId = doctor.GenderId,
                            GenderName = bilingualGender,
                            GenderNameAlt = !string.IsNullOrWhiteSpace(bilingualGender)
                                ? new List<string> { bilingualGender }
                                : null,
                            Birthday = doctor.Birthday,
                            BirthDay = doctor.Birthday,

                            // Professional Information
                            Description = doctor.DoctorInfo,
                            DoctorInfo = doctor.DoctorInfo,
                            DoctorInfoAr = doctor.DoctorInfoAr,
                            CertificateTitle = primaryCertificate?.Title,
                            CertificateTitleArabic = primaryCertificate?.TitleAr,
                            CertificateDescription = primaryCertificate?.Description,
                            CertificateDescriptionArabic = primaryCertificate?.DescriptionAr,
                            CertificateYear = primaryCertificate?.Year,
                            CertificatePhoto  = ImagePathHelper.ToBlobImageUrl(sortedCertificates.ElementAtOrDefault(0)?.CertificateUrl),
                            CertificatePhoto2 = ImagePathHelper.ToBlobImageUrl(sortedCertificates.ElementAtOrDefault(1)?.CertificateUrl),
                            CertificatePhoto3 = ImagePathHelper.ToBlobImageUrl(sortedCertificates.ElementAtOrDefault(2)?.CertificateUrl),
                            Certificates = certificatesSummary,
                            SeniorityLevel = bilingualSeniority,
                            SeniorityLevelId = doctor.SeniorityLevelId,
                            SpecializationName = bilingualSpeciality,
                            SpecialityName = bilingualSpeciality,
                            SpecialistId = doctor.SpecialistId,

                            // Subspecialties as comma-separated list
                            Subspecialties = bilingualSubspecialties,
                            SubSpecialists = string.Join(", ", bilingualSubspecialties),

                            // Official Documents
                            NationalId = doctor.NationalId,
                            NationalId2 = doctor.NationalId,
                            SyndicateId = doctor.SyndicateId,
                            SyndicateId2 = doctor.SyndicateId,
                            LicenseNumber = doctor.LicenseNumber,

                            // Nationality
                            NationalityId = doctor.NationalityId,
                            NationalityName = bilingualCountry,

                            // Social & Web
                            Website = doctor.Website,
                            FacebookAccount = doctor.FacebookAccount,

                            // Status & Dates
                            DoctorStage = GetDoctorStage(doctor.StatusId),
                            StatusId = doctor.StatusId,
                            ProfileStatus = doctor.ProfileStatus,
                            LastActivityTime = string.IsNullOrEmpty(doctor.Code) ? DateTime.UtcNow : (DateTime?)null,
                            CreatedDate = doctor.CreatedDate,
                            UpdatedDate = doctor.UpdatedDate,

                            // Profile Image
                            Image = !string.IsNullOrEmpty(doctor.Image) ? ImagePathHelper.ToBlobImageUrl(doctor.Image) : null,

                            // Document Images - National ID (2 photos)
                            NationalIdPhoto1 = ImagePathHelper.ToBlobImageUrl(nationalIdDocs.ElementAtOrDefault(0)?.DocumentUrl),
                            NationalIdPhoto2 = ImagePathHelper.ToBlobImageUrl(nationalIdDocs.ElementAtOrDefault(1)?.DocumentUrl),

                            // Document Images - Syndicate ID
                            SyndicateIdPhoto = ImagePathHelper.ToBlobImageUrl(syndicateDocs.FirstOrDefault()?.DocumentUrl),

                            // Document Images - Medical/Clinic License (4 photos)
                            MedicalLicensePhoto1 = licenseDocs.Count > 0 ? new List<ZohoImageUploadDto>
                        {
                            new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[0].DocumentUrl), FileName = "License1.jpg" }
                        } : null,
                            MedicalLicensePhoto2 = licenseDocs.Count > 1 ? new List<ZohoImageUploadDto>
                        {
                            new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[1].DocumentUrl), FileName = "License2.jpg" }
                        } : null,
                            MedicalLicensePhoto3 = licenseDocs.Count > 2 ? new List<ZohoImageUploadDto>
                        {
                            new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[2].DocumentUrl), FileName = "License3.jpg" }
                        } : null,
                            MedicalLicensePhoto4 = licenseDocs.Count > 3 ? new List<ZohoImageUploadDto>
                        {
                            new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[3].DocumentUrl), FileName = "License4.jpg" }
                        } : null,
                            ClinicLicensePhoto = licenseDocs.Any()
                                ? licenseDocs.Select((doc, index) => new ZohoImageUploadDto
                                {
                                    DownloadUrl = ImagePathHelper.ToBlobImageUrl(doc.DocumentUrl),
                                    FileName = $"ClinicLicense{index + 1}.jpg"
                                }).ToList()
                                : null,

                            // Document Images - Form and Approval
                            Form = ImagePathHelper.ToBlobImageUrl(formDocs.FirstOrDefault()?.DocumentUrl),
                            Approval = ImagePathHelper.ToBlobImageUrl(approvalDocs.FirstOrDefault()?.DocumentUrl),
                        };
                    }).ToList();

                    // Zoho API limits: 100 records/request, ~150 requests/minute
                    int batchSize = 4000;
                    var batches = zohoDoctors.Batch(batchSize);
                    int totalBatches = (int)Math.Ceiling((double)zohoDoctors.Count / batchSize);
                    int currentBatch = 0;

                    foreach (var batch in batches)
                    {
                        currentBatch++;
                        var batchList = batch.Cast<ZohoRegistrationDoctorDto>().ToList();
                        try
                        {
                            _logger.LogInformation("?? Processing batch {Current}/{Total} ({Count} doctors)",
                                currentBatch, totalBatches, batchList.Count);

                            var result = await UpsertDoctorsBulkAsync(batchList);

                            if (result)
                            {
                                successCount += batchList.Count;
                                _logger.LogInformation("? Successfully synced batch {Current}/{Total}", currentBatch, totalBatches);
                            }
                            else
                            {
                                failCount += batchList.Count;
                                _logger.LogWarning("?? Failed to sync batch {Current}/{Total}", currentBatch, totalBatches);
                            }

                            // Add delay between batches to avoid rate limiting (except last batch)
                            if (currentBatch < totalBatches)
                            {
                                int delaySeconds = 3;
                                _logger.LogInformation("? Waiting {Seconds}s before next batch to avoid rate limiting...", delaySeconds);
                                await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                            }
                        }
                        catch (Exception ex)
                        {
                            failCount += batchList.Count;
                            _logger.LogError(ex, "? Error syncing batch {Current}/{Total}", currentBatch, totalBatches);

                            // If rate limit error, wait longer
                            if (ex.Message.Contains("too many requests") || ex.Message.Contains("rate limit"))
                            {
                                _logger.LogWarning("?? Rate limit detected, waiting 60 seconds...");
                                await Task.Delay(TimeSpan.FromSeconds(60));
                            }
                        }
                    }

                    _logger.LogInformation("Sync completed. Success: {0}, Failed: {1}", successCount, failCount);
                    return successCount > 0;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Fatal error during doctor sync to Zoho CRM");
                    return false;
                }
            }

            /// <summary>
            /// Upserts the doctor to CustomModule22 and saves the Zoho record id in Doctor.ZohoId.
            /// knownZohoId: the id already found on Zoho (e.g. by mobile), used if the upsert response has none.
            /// Returns the saved ZohoId, or null if the upsert failed.
            /// </summary>
            public async Task<string> SyncDoctorToZohoAndSaveZohoIdAsync(int doctorId, string knownZohoId = null)
            {
                if (!await SyncDoctorsToZohoAsyncId(doctorId))
                    return null;

                try
                {
                    var doctor = await _doctorRepository.GetAll().FirstOrDefaultAsync(d => d.Id == doctorId);
                    if (doctor == null)
                        return null;

                    _upsertedZohoIds.TryGetValue(doctor.Code ?? string.Empty, out var zohoId);
                    if (string.IsNullOrWhiteSpace(zohoId))
                        zohoId = knownZohoId;
                    if (string.IsNullOrWhiteSpace(zohoId))
                    {
                        _logger.LogWarning("Doctor {Id} upserted to CustomModule22 but no Zoho id came back; ZohoId not updated", doctorId);
                        return null;
                    }

                    if (doctor.ZohoId != zohoId)
                    {
                        _logger.LogInformation("Doctor {Id}: ZohoId {Old} -> {New}", doctorId, doctor.ZohoId ?? "(none)", zohoId);
                        doctor.ZohoId = zohoId;
                        unitOfWork.Commit();
                    }
                    return zohoId;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Saving ZohoId failed for doctor {Id}", doctorId);
                    return null;
                }
            }

            public async Task<bool> SyncDoctorsToZohoAsyncId(int doctorId)
            {
                try
                {
                    var doctor = await _doctorRepository.GetAllAsNoTracking()
                        .Include(d => d.User)
                        .Include(d => d.SeniorityLevel)
                        .Include(d => d.Specialist)
                        .Include(d => d.Gender)
                        .Include(d => d.Nationality)
                        .Include(d => d.DoctorCertificates)
                        .Include(d => d.DoctorDocuments)
                            .ThenInclude(dd => dd.LegalDocumentType)
                        .Include(d => d.DoctorSubSpecialists)
                            .ThenInclude(ds => ds.SubSpecialist)
                        .FirstOrDefaultAsync(d => d.Id == doctorId);

                    if (doctor == null)
                    {
                        _logger.LogWarning("SyncDoctorsToZohoAsyncId — doctor Id={Id} not found", doctorId);
                        return false;
                    }

                    var nameParts   = (doctor.FullName   ?? string.Empty).Split('*');
                    var namePartsAr = (doctor.FullNameAr ?? string.Empty).Split('*');
                    var fullNameWithSpaces   = (doctor.FullName   ?? string.Empty).Replace('*', ' ');
                    var fullNameArWithSpaces = (doctor.FullNameAr ?? string.Empty).Replace('*', ' ');

                    var sortedCertificates = doctor.DoctorCertificates?.OrderByDescending(c => c.CreatedDate).ToList() ?? new List<DoctorCertificate>();
                    var primaryCertificate = sortedCertificates.ElementAtOrDefault(0);
                    var certificatesSummary = string.Join(", ", sortedCertificates
                        .Where(c => !string.IsNullOrWhiteSpace(c.Title) || !string.IsNullOrWhiteSpace(c.TitleAr))
                        .Select(c => !string.IsNullOrWhiteSpace(c.Title) ? c.Title : c.TitleAr));

                    var nationalIdDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 1).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                    var syndicateDocs  = doctor.DoctorDocuments?.Where(d => d.LegalDocumentType?.Name?.Contains("Syndicate") == true).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                    var licenseDocs    = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 3).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                    var formDocs       = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 5).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                    var approvalDocs   = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 6).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();

                    var bilingualCountry     = BuildBilingualValue(doctor.Nationality?.Name, doctor.Nationality?.NameAr);
                    var bilingualGender      = BuildBilingualValue(doctor.Gender?.Name, doctor.Gender?.NameAr);
                    var bilingualSeniority   = BuildBilingualValue(doctor.SeniorityLevel?.Name, doctor.SeniorityLevel?.NameAr);
                    var bilingualSpeciality  = BuildBilingualValue(doctor.Specialist?.Name, doctor.Specialist?.NameAr);
                    var bilingualSubspecialties = doctor.DoctorSubSpecialists?
                        .Where(ds => ds.SubSpecialist != null)
                        .Select(ds => BuildBilingualValue(ds.SubSpecialist.Name, ds.SubSpecialist.NameAr))
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .ToList() ?? new List<string>();

                    var dto = new ZohoRegistrationDoctorDto
                    {
                        Id = doctor.Code, DoctorCode = doctor.Code, UserId = doctor.UserId,
                        DoctorName = fullNameWithSpaces, FullName = fullNameWithSpaces,
                        FirstName  = nameParts.Length > 0 ? nameParts[0].Trim() : "Doctor",
                        MiddleName = nameParts.Length > 1 ? nameParts[1].Trim() : "",
                        LastName   = nameParts.Length > 2 ? nameParts[2].Trim() : (nameParts.Length > 0 ? nameParts[0].Trim() : "Doctor"),
                        NickNameEnglish = doctor.NickName, NickName = doctor.NickName,
                        FullNameAr = fullNameArWithSpaces,
                        FirstNameArabic  = namePartsAr.Length > 0 ? namePartsAr[0].Trim() : "",
                        MiddleNameArabic = namePartsAr.Length > 1 ? namePartsAr[1].Trim() : "",
                        LastNameArabic   = namePartsAr.Length > 2 ? namePartsAr[2].Trim() : (namePartsAr.Length > 0 ? namePartsAr[0].Trim() : ""),
                        NickNameArabic = doctor.NickNameAr, NickNameAr = doctor.NickNameAr,
                        Mobile = doctor.User?.Phone, PhoneNumber = doctor.User?.Phone,
                        Email = SanitizeEmail(doctor.User?.Email),
                        Salutation = GetSalutation(doctor.GenderId),
                        GenderId = doctor.GenderId, GenderName = bilingualGender,
                        GenderNameAlt = !string.IsNullOrWhiteSpace(bilingualGender) ? new List<string> { bilingualGender } : null,
                        Birthday = doctor.Birthday, BirthDay = doctor.Birthday,
                        Country = bilingualCountry,
                        Description = doctor.DoctorInfo, DoctorInfo = doctor.DoctorInfo, DoctorInfoAr = doctor.DoctorInfoAr,
                        CertificateTitle = primaryCertificate?.Title, CertificateTitleArabic = primaryCertificate?.TitleAr,
                        CertificateDescription = primaryCertificate?.Description, CertificateDescriptionArabic = primaryCertificate?.DescriptionAr,
                        CertificateYear = primaryCertificate?.Year,
                        CertificatePhoto  = ImagePathHelper.ToBlobImageUrl(sortedCertificates.ElementAtOrDefault(0)?.CertificateUrl),
                        CertificatePhoto2 = ImagePathHelper.ToBlobImageUrl(sortedCertificates.ElementAtOrDefault(1)?.CertificateUrl),
                        CertificatePhoto3 = ImagePathHelper.ToBlobImageUrl(sortedCertificates.ElementAtOrDefault(2)?.CertificateUrl),
                        Certificates = certificatesSummary,
                        SeniorityLevel = bilingualSeniority, SeniorityLevelId = doctor.SeniorityLevelId,
                        SpecializationName = bilingualSpeciality, SpecialityName = bilingualSpeciality, SpecialistId = doctor.SpecialistId,
                        Subspecialties = bilingualSubspecialties, SubSpecialists = string.Join(", ", bilingualSubspecialties),
                        NationalId = doctor.NationalId, NationalId2 = doctor.NationalId,
                        SyndicateId = doctor.SyndicateId, SyndicateId2 = doctor.SyndicateId,
                        LicenseNumber = doctor.LicenseNumber,
                        NationalityId = doctor.NationalityId, NationalityName = bilingualCountry,
                        Website = doctor.Website, FacebookAccount = doctor.FacebookAccount,
                        DoctorStage = GetDoctorStage(doctor.StatusId), StatusId = doctor.StatusId, ProfileStatus = doctor.ProfileStatus,
                        LastActivityTime = string.IsNullOrEmpty(doctor.Code) ? DateTime.UtcNow : (DateTime?)null,
                        CreatedDate = doctor.CreatedDate, UpdatedDate = doctor.UpdatedDate,
                        Image = !string.IsNullOrEmpty(doctor.Image) ? ImagePathHelper.ToBlobImageUrl(doctor.Image) : null,
                        NationalIdPhoto1 = ImagePathHelper.ToBlobImageUrl(nationalIdDocs.ElementAtOrDefault(0)?.DocumentUrl),
                        NationalIdPhoto2 = ImagePathHelper.ToBlobImageUrl(nationalIdDocs.ElementAtOrDefault(1)?.DocumentUrl),
                        SyndicateIdPhoto = ImagePathHelper.ToBlobImageUrl(syndicateDocs.FirstOrDefault()?.DocumentUrl),
                        MedicalLicensePhoto1 = licenseDocs.Count > 0 ? new List<ZohoImageUploadDto> { new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[0].DocumentUrl), FileName = "License1.jpg" } } : null,
                        MedicalLicensePhoto2 = licenseDocs.Count > 1 ? new List<ZohoImageUploadDto> { new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[1].DocumentUrl), FileName = "License2.jpg" } } : null,
                        MedicalLicensePhoto3 = licenseDocs.Count > 2 ? new List<ZohoImageUploadDto> { new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[2].DocumentUrl), FileName = "License3.jpg" } } : null,
                        MedicalLicensePhoto4 = licenseDocs.Count > 3 ? new List<ZohoImageUploadDto> { new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[3].DocumentUrl), FileName = "License4.jpg" } } : null,
                        ClinicLicensePhoto = licenseDocs.Any() ? licenseDocs.Select((doc, i) => new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(doc.DocumentUrl), FileName = $"ClinicLicense{i + 1}.jpg" }).ToList() : null,
                        Form     = ImagePathHelper.ToBlobImageUrl(formDocs.FirstOrDefault()?.DocumentUrl),
                        Approval = ImagePathHelper.ToBlobImageUrl(approvalDocs.FirstOrDefault()?.DocumentUrl),
                    };

                    var result = await UpsertDoctorsBulkAsync(new List<ZohoRegistrationDoctorDto> { dto });
                    _logger.LogInformation("SyncDoctorsToZohoAsyncId — doctorId={Id}, success={Result}", doctorId, result);
                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SyncDoctorsToZohoAsyncId error for doctorId={Id}", doctorId);
                    return false;
                }
            }

            public async Task<bool> PushDocumentImageToZohoAsync(string doctorCode, string imageUrl, string fieldName)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(doctorCode) || string.IsNullOrWhiteSpace(imageUrl))
                        return false;

                    // Try ZohoId stored locally first
                    var doctor = await _doctorRepository.GetAllAsNoTracking()
                        .Where(d => d.Code == doctorCode)
                        .Select(d => new { d.ZohoId })
                        .FirstOrDefaultAsync();

                    string zohoRecordId = doctor?.ZohoId;

                    // If not stored, search in Zoho by Code
                    if (string.IsNullOrWhiteSpace(zohoRecordId))
                    {
                        using var searchClient = await GetAuthenticatedHttpClientAsync();
                        var criteria = Uri.EscapeDataString($"(Code:equals:{doctorCode})");
                        var searchUrl = BuildApiUrl($"{DoctorsEndpoint}/search?criteria={criteria}&fields=id");
                        var searchResp = await searchClient.GetAsync(searchUrl);
                        if (searchResp.IsSuccessStatusCode)
                        {
                            var body = await searchResp.Content.ReadAsStringAsync();
                            using var doc = JsonDocument.Parse(body);
                            if (doc.RootElement.TryGetProperty("data", out var data) && data.GetArrayLength() > 0)
                                zohoRecordId = data[0].TryGetProperty("id", out var id) ? id.GetString() : null;
                        }
                    }

                    if (string.IsNullOrWhiteSpace(zohoRecordId))
                    {
                        _logger.LogWarning("PushDocumentImageToZoho — Zoho record not found for doctorCode={Code}", doctorCode);
                        return false;
                    }

                    var blobUrl = ImagePathHelper.ToBlobImageUrl(imageUrl);
                    return await UploadImageAttachmentAsync(DoctorsEndpoint, zohoRecordId, blobUrl, fieldName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "PushDocumentImageToZohoAsync error for doctorCode={Code}", doctorCode);
                    return false;
                }
            }

            public async Task<bool> UpsertDoctorAsync(ZohoRegistrationDoctorDto doctor) =>
                await UpsertDoctorsBulkAsync(new List<ZohoRegistrationDoctorDto> { doctor });

            public async Task<bool> DeleteDoctorAsync(string doctorId) =>
                await DeleteDoctorsBulkAsync(new[] { doctorId });

            public async Task<bool> DeleteDoctorsBulkAsync(IEnumerable<string> doctorIds)
            {
                if (doctorIds == null || !doctorIds.Any())
                {
                    _logger.LogWarning("No doctor IDs provided for bulk delete");
                    return true;
                }

                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var success = true;
                var batchSize = 100;

                foreach (var batch in doctorIds.Batch(batchSize))
                {
                    var batchList = batch.ToList();
                    try
                    {
                        var idsParam = string.Join(",", batchList);
                        var url = BuildApiUrl($"{DoctorsEndpoint}?ids={Uri.EscapeDataString(idsParam)}");

                        _logger.LogInformation("Deleting {Count} doctors with IDs: {Ids}", batchList.Count, idsParam);

                        var response = await client.DeleteAsync(url);
                        var responseContent = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                        {
                            _logger.LogError("Failed to delete doctors. Status: {StatusCode}, Response: {Response}",
                                response.StatusCode, responseContent);
                            success = false;
                            continue;
                        }

                        var result = JsonSerializer.Deserialize<ZohoDeleteResponse>(responseContent);
                        if (result?.Data?[0]?.Status != "success")
                        {
                            _logger.LogError("Failed to delete doctors. Response indicates failure: {Response}", responseContent);
                            success = false;
                            continue;
                        }

                        _logger.LogInformation("Successfully deleted {Count} doctors", batchList.Count);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Exception while deleting doctors batch");
                        success = false;
                    }

                    if (batchList.Count >= batchSize)
                        await Task.Delay(1000);
                }

                return success;
            }

            public async Task<bool> UpsertDoctorsBulkAsync(IEnumerable<ZohoRegistrationDoctorDto> doctors)
            {
                //if (doctors == null || !doctors.Any())
                //{
                //    _logger.LogWarning("No doctors provided for bulk upsert");
                //    return true;
                //}

                if (doctors == null || !doctors.Any())
                {
                    _logger.LogWarning("No doctors provided for bulk upsert");
                    return true;
                }

                var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                int successCount = 0;
                int failCount = 0;
                string lastZohoError = null;
                List<string> zohoSubspecialtyValues = null;
                HashSet<string> zohoSubspecialtyLookup = null;

                try
                {
                    var subspecialtiesFieldId = await GetFieldIdAsync("Subspecialties");
                    zohoSubspecialtyValues = await GetExistingPickListValuesAsync(subspecialtiesFieldId);

                    if (zohoSubspecialtyValues != null && zohoSubspecialtyValues.Any())
                    {
                        zohoSubspecialtyLookup = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        foreach (var item in zohoSubspecialtyValues.Where(v => !string.IsNullOrWhiteSpace(v)))
                        {
                            var trimmed = item.Trim();
                            zohoSubspecialtyLookup.Add(trimmed);

                            var english = ExtractEnglishPart(trimmed)?.Trim();
                            if (!string.IsNullOrWhiteSpace(english))
                                zohoSubspecialtyLookup.Add(english);
                        }

                        _logger.LogInformation("Loaded {Count} Zoho Subspecialties values for upsert filtering", zohoSubspecialtyValues.Count);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Could not preload Zoho Subspecialties values. Upsert will proceed without subspecialty filtering.");
                }

                foreach (var doctor in doctors)
                {
                    var upsertStage = "start";
                    try
                    {
                        upsertStage = "sanitize-input";
                        var sanitizedEmail = SanitizeEmail(doctor.Email);
                        var sanitizedFacebookAccount = SanitizeEmail(doctor.FacebookAccount);
                        var sanitizedWebsite = SanitizeWebsite(doctor.Website);
                        var resolvedPhoneNumber = !string.IsNullOrWhiteSpace(doctor.PhoneNumber)
                            ? doctor.PhoneNumber
                            : (!string.IsNullOrWhiteSpace(doctor.Mobile)
                                ? doctor.Mobile
                                : (doctor.Phone ?? string.Empty));
                        var fullName = FirstNonEmpty(doctor.FullName, doctor.DoctorName, $"{doctor.FirstName} {doctor.MiddleName} {doctor.LastName}".Replace("  ", " ").Trim());
                        var fullNameAr = FirstNonEmpty(doctor.FullNameAr, $"{doctor.FirstNameArabic} {doctor.MiddleNameArabic} {doctor.LastNameArabic}".Replace("  ", " ").Trim());
                        var genderName = FirstNonEmpty(doctor.GenderName, doctor.GenderNameAlt?.FirstOrDefault());
                        var specialtyName = FirstNonEmpty(doctor.SpecialityName, doctor.SpecializationName);
                        var seniorityLevel = FirstNonEmpty(doctor.SeniorityLevel);
                        var countryName = FirstNonEmpty(doctor.Country, doctor.NationalityName);
                        var syndicateNumber = ParseNullableInt(FirstNonEmpty(doctor.SyndicateId2, doctor.SyndicateId));
                        var licenseNumber = ParseNullableInt(doctor.LicenseNumber);
                        var doctorStage = FirstNonEmpty(
                            doctor.DoctorStage1,
                            doctor.DoctorStage,
                            doctor.StatusId > 0 ? GetDoctorStage(doctor.StatusId) : null);
                        var ownerId = doctor.Owner?.Id?.ToString();
                        var subspecialties = doctor.Subspecialties?
                            .Where(s => !string.IsNullOrWhiteSpace(s))
                            .Select(s => s.Trim())
                            .ToList() ?? new List<string>();

                        var validSubspecialties = new List<string>(subspecialties);
                        if (zohoSubspecialtyLookup != null && zohoSubspecialtyLookup.Count > 0)
                        {
                            validSubspecialties = new List<string>();
                            var skippedSubspecialties = new List<string>();

                            foreach (var input in subspecialties.Distinct(StringComparer.OrdinalIgnoreCase))
                            {
                                var candidate = input?.Trim();
                                if (string.IsNullOrWhiteSpace(candidate))
                                    continue;

                                if (zohoSubspecialtyLookup.Contains(candidate))
                                {
                                    validSubspecialties.Add(candidate);
                                    continue;
                                }

                                var englishCandidate = ExtractEnglishPart(candidate)?.Trim();
                                var matchedExisting = zohoSubspecialtyValues?
                                    .FirstOrDefault(v =>
                                        !string.IsNullOrWhiteSpace(v) &&
                                        string.Equals(ExtractEnglishPart(v)?.Trim(), englishCandidate, StringComparison.OrdinalIgnoreCase));

                                if (!string.IsNullOrWhiteSpace(matchedExisting))
                                {
                                    validSubspecialties.Add(matchedExisting.Trim());
                                }
                                else
                                {
                                    skippedSubspecialties.Add(candidate);
                                }
                            }

                            validSubspecialties = validSubspecialties
                                .Where(s => !string.IsNullOrWhiteSpace(s))
                                .Distinct(StringComparer.OrdinalIgnoreCase)
                                .ToList();

                            if (skippedSubspecialties.Any())
                            {
                                _logger.LogWarning(
                                    "Skipping unknown Subspecialties for doctor {DoctorCode}: {SkippedValues}",
                                    doctor.DoctorCode,
                                    string.Join(", ", skippedSubspecialties));
                            }
                        }

                        var existingZohoId = IsLikelyZohoRecordId(doctor.Id) ? doctor.Id : null;

                        upsertStage = "build-doctor-data";
                        var doctorData = new Dictionary<string, object>
                        {
                            // Basic Identification
                            ["Code"] = doctor.DoctorCode ?? doctor.Id ?? string.Empty,

                            // Name fields (Zoho API names)
                            ["Name"] = !string.IsNullOrWhiteSpace(doctor.FirstNameValue) ? doctor.FirstNameValue : (doctor.FirstName ?? string.Empty),
                            ["Middel_Name"] = doctor.MiddleName ?? string.Empty,
                            ["LastName"] = doctor.LastName ?? string.Empty,
                            ["NickName"] = doctor.NickNameEnglish ?? doctor.NickName ?? string.Empty,

                            // Arabic name custom fields
                            ["field1"] = doctor.NickNameArabic ?? doctor.NickNameAr ?? string.Empty,
                            ["field3"] = doctor.FirstNameArabic ?? string.Empty,
                            ["field4"] = doctor.MiddleNameArabic ?? string.Empty,
                            ["field"] = doctor.LastNameArabic ?? string.Empty,

                            // Contact Information
                            ["Phone_Number"] = resolvedPhoneNumber,
                            ["Email"] = sanitizedEmail,
                            ["Email_1"] = sanitizedEmail,
                            ["Secondary_Email"] = sanitizedEmail,

                            // Personal Information
                            ["Gender_Name"] = genderName ?? string.Empty,
                            ["BirthDay"] = doctor.Birthday.HasValue ? doctor.Birthday.Value.ToString("yyyy-MM-dd") : null,
                            ["Pick_List_1"] = countryName ?? string.Empty,
                            ["Doctor_Stage1"] = doctorStage ?? string.Empty,

                            // Professional Information
                            ["Doctor_Info"] = TruncateString(doctor.DoctorInfo, 255),
                            ["Doctor_Info_Arabic"] = TruncateString(doctor.DoctorInfoAr, 255),
                            ["Seniority_Level"] = seniorityLevel ?? string.Empty,
                            ["Specialty_Name"] = specialtyName ?? string.Empty,
                            ["Connected_To__s"] = doctor.ConnectedTo,
                            ["Email_Opt_Out"] = doctor.EmailOptOut,
                            ["Tag"] = doctor.Tag,

                            // Subspecialties & Certificates
                            ["Subspecialties"] = validSubspecialties,

                            // Official Documents
                            ["National_ID"] = doctor.NationalId2 ?? doctor.NationalId ?? string.Empty,
                            ["Syndicate_ID"] = syndicateNumber,
                            ["License_Number"] = licenseNumber,

                            // Social & Web
                            ["Website"] = sanitizedWebsite,
                            ["Facebook_Account"] = sanitizedFacebookAccount,

                           
                        };

                        // Owner in Zoho must be a Zoho user record id, not local numeric id.
                        if (IsLikelyZohoRecordId(ownerId))
                        {
                            doctorData["Owner"] = new { id = ownerId };
                        }

                        if (!string.IsNullOrWhiteSpace(existingZohoId))
                        {
                            // Force update when record already exists in Zoho.
                            doctorData["id"] = existingZohoId;
                        }

                        if (sanitizedEmail == null)
                        {
                            doctorData.Remove("Email");
                            doctorData.Remove("Email_1");
                            doctorData.Remove("Secondary_Email");
                        }

                        if (string.IsNullOrWhiteSpace(sanitizedWebsite))
                        {
                            doctorData.Remove("Website");
                        }

                        if (string.IsNullOrWhiteSpace(sanitizedFacebookAccount))
                        {
                            doctorData.Remove("Facebook_Account");
                        }

                        // Zoho "Syndicate_ID" is a Number field with at most 9 digits — a longer number fails the whole upsert
                        if (!syndicateNumber.HasValue || syndicateNumber.Value < 0 || syndicateNumber.Value > 999_999_999)
                        {
                            if (syndicateNumber.HasValue)
                                _logger.LogWarning("Doctor {DoctorCode}: syndicate number {SyndicateId} has more than 9 digits — Syndicate_ID not sent",
                                    doctor.DoctorCode, syndicateNumber.Value);
                            doctorData.Remove("Syndicate_ID");
                        }

                        if (!licenseNumber.HasValue)
                        {
                            doctorData.Remove("License_Number");
                        }

                        if (doctor.ConnectedTo == null)
                        {
                            doctorData.Remove("Connected_To__s");
                        }

                        if (!doctor.EmailOptOut.HasValue)
                        {
                            doctorData.Remove("Email_Opt_Out");
                        }

                        if (string.IsNullOrWhiteSpace(doctor.Tag))
                        {
                            doctorData.Remove("Tag");
                        }

                        if (!validSubspecialties.Any())
                        {
                            doctorData.Remove("Subspecialties");
                        }

                        // Note: Image/File fields (National_Id_Photo1, National_Id_Photo2, Syndicate_Id_Photo, 
                        // Medical_License photos, Form, Approvel, Record_Image) cannot be uploaded via upsert API.
                        // These must be handled separately using Zoho's Attachments API or Photo API after record creation.
                        // See separate methods: UploadDoctorPhotoAsync, UploadAttachmentAsync, etc.

                        var requestData = new Dictionary<string, object>
                        {
                            ["data"] = new[] { doctorData },
                            ["duplicate_check_fields"] = new[] { "Code", "National_ID", "Phone_Number" }
                        };

                    upsertStage = "serialize-request";
                    var payload = JsonSerializer.Serialize(requestData);

                    upsertStage = "build-http-content";
                    var content = new StringContent(payload, Encoding.UTF8, "application/json");

                    upsertStage = "build-url";
                    var url = BuildApiUrl(DoctorsEndpoint + UpsertAction)?.Trim();

                    if (string.IsNullOrWhiteSpace(url))
                        throw new InvalidOperationException("Zoho upsert URL could not be resolved");

                    upsertStage = "log-upsert-request";
                    var fieldNames = string.Join(", ", doctorData.Keys);

                    _logger.LogInformation(
                        "Posting doctor upsert to Zoho URL: {Url}. DoctorCode={DoctorCode}, DoctorId={DoctorId}, Fields={FieldNames}",
                        url,
                        doctor.DoctorCode,
                        doctor.Id,
                        fieldNames);

                    _logger.LogDebug(
                        "Zoho upsert payload for DoctorCode={DoctorCode}: {Payload}",
                        doctor.DoctorCode,
                        payload.Length > 4000 ? payload.Substring(0, 4000) + "..." : payload);

                    upsertStage = "post-upsert";
                    var response = await client.PostAsync(url, content);

                    upsertStage = "read-upsert-response";
                    var responseContent = await response.Content.ReadAsStringAsync();

                    _logger.LogInformation(
                        "Zoho upsert response received. DoctorCode={DoctorCode}, StatusCode={StatusCode}, BodyPreview={BodyPreview}",
                        doctor.DoctorCode,
                        (int)response.StatusCode,
                        string.IsNullOrWhiteSpace(responseContent)
                            ? "[empty]"
                            : (responseContent.Length > 2000 ? responseContent.Substring(0, 2000) + "..." : responseContent));

                    if (!response.IsSuccessStatusCode)
                        {
                            lastZohoError = responseContent;
                            _logger.LogError("Failed to upsert doctor {DoctorCode}. Status: {StatusCode}, Error: {Error}",
                                doctor.DoctorCode, response.StatusCode, responseContent);
                            failCount++;
                            continue;
                        }

                        // Extract Zoho Contact ID from response
                        var zohoContactId = ExtractZohoContactIdFromResponse(responseContent);

                        _logger.LogInformation("Successfully upserted doctor {DoctorCode} with Zoho ID {ZohoId}", doctor.DoctorCode, zohoContactId);
                        successCount++;
                        if (!string.IsNullOrWhiteSpace(zohoContactId))
                            _upsertedZohoIds[doctor.DoctorCode ?? string.Empty] = zohoContactId;

                        Doctor localDoctorWithCertificates = null;
                        if (!string.IsNullOrWhiteSpace(doctor.DoctorCode))
                        {
                            localDoctorWithCertificates = await _doctorRepository.GetAllAsNoTracking()
                                .Include(d => d.User)
                                .Include(d => d.DoctorCertificates)
                                .FirstOrDefaultAsync(d => d.Code == doctor.DoctorCode);
                        }

                        if (localDoctorWithCertificates == null && doctor.UserId.HasValue)
                        {
                            localDoctorWithCertificates = await _doctorRepository.GetAllAsNoTracking()
                                .Include(d => d.User)
                                .Include(d => d.DoctorCertificates)
                                .FirstOrDefaultAsync(d => d.UserId == doctor.UserId.Value);
                        }

                        // Upload images if contact ID was retrieved
                        if (!string.IsNullOrEmpty(zohoContactId))
                        {
                            await UploadDoctorImagesAsync(zohoContactId, doctor);

                            if (string.IsNullOrWhiteSpace(existingZohoId))
                            {
                                // New doctor — create cert records AND upload photos
                                await UpsertDoctorCertificatesToCustomModuleAsync(client, localDoctorWithCertificates, zohoContactId);
                            }
                            else
                            {
                                // Existing doctor — skip cert record creation to prevent duplicates,
                                // but still upload photos to existing Zoho cert records
                                _logger.LogInformation("Existing doctor {DoctorCode} (Zoho ID: {ZohoId}) — skipping cert creation, uploading cert photos only",
                                    doctor.DoctorCode, existingZohoId);
                                await UploadCertificatePhotosAsync(client, localDoctorWithCertificates, zohoContactId);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        lastZohoError = ex.Message;
                        _logger.LogError(ex, "Exception while upserting doctor {DoctorCode} at stage {Stage}", doctor.DoctorCode, upsertStage);
                        failCount++;
                    }
                }

                _logger.LogInformation("Bulk upsert completed. Success={SuccessCount}, Failed={FailCount}", successCount, failCount);
                if (successCount == 0 && !string.IsNullOrWhiteSpace(lastZohoError))
                {
                    _logger.LogWarning("All doctor upserts failed. Last Zoho error: {LastZohoError}", lastZohoError);
                }
                return successCount > 0;
            }

            private async Task UpsertDoctorCertificatesToCustomModuleAsync(HttpClient client, Doctor doctor, string zohoContactId)
            {
                if (doctor == null || string.IsNullOrWhiteSpace(zohoContactId))
                {
                    return;
                }

                var certificates = doctor.DoctorCertificates?
                    .Where(c => c != null)
                    .OrderByDescending(c => c.CreatedDate)
                    .ToList();

                if (certificates == null || certificates.Count == 0)
                {
                    return;
                }

                var doctorFullName = (doctor.FullName ?? string.Empty).Replace('*', ' ').Trim();
                var doctorEmail = SanitizeEmail(doctor.User?.Email);

                foreach (var certificate in certificates)
                {
                    try
                    {
                        var certificateName = !string.IsNullOrWhiteSpace(certificate.Title)
                            ? certificate.Title
                            : (!string.IsNullOrWhiteSpace(certificate.TitleAr)
                                ? certificate.TitleAr
                                : $"Certificate {certificate.Id}");

                        var certImageUrl = !string.IsNullOrWhiteSpace(certificate.CertificateUrl)
                            ? ImagePathHelper.ToBlobImageUrl(certificate.CertificateUrl)
                            : null;

                        var certificateData = new Dictionary<string, object>
                        {
                            ["Name"] = certificateName,
                            ["Certificate_Title_Arabic"] = certificate.TitleAr ?? string.Empty,
                            ["Certificate_Description"] = certificate.Description ?? string.Empty,
                            ["Certificate_Description_Arabic"] = certificate.DescriptionAr ?? string.Empty,
                            ["Doctors_Name"] = new Dictionary<string, object>
                            {
                                ["id"] = zohoContactId
                            },
                            ["FullName"] = doctorFullName,
                            ["Year"] = certificate.Year,
                            ["Code"] = certificate.Code ?? string.Empty,
                        };


                        if (!string.IsNullOrWhiteSpace(doctorEmail))
                        {
                            certificateData["Email"] = doctorEmail;
                            certificateData["Secondary_Email"] = doctorEmail;
                        }

                        // Search for existing record using AND across all three fields to avoid false matches
                        var existingRecordId = await SearchCertificateInZohoAsync(client, zohoContactId, certificateName, certificate.Year);

                        var requestData = new Dictionary<string, object>
                        {
                            ["data"] = new[] { certificateData }
                        };
                        var content = new StringContent(JsonSerializer.Serialize(requestData), Encoding.UTF8, "application/json");

                        HttpResponseMessage response;
                        string responseContent;

                        if (!string.IsNullOrWhiteSpace(existingRecordId))
                        {
                            // Update existing record directly by ID (avoids Zoho OR-based duplicate matching)
                            var updateUrl = BuildApiUrl($"{DoctorCertificatesEndpoint}/{existingRecordId}");
                            response = await client.PutAsync(updateUrl, content);
                            responseContent = await response.Content.ReadAsStringAsync();
                        }
                        else
                        {
                            // Create new record
                            var createUrl = BuildApiUrl(DoctorCertificatesEndpoint);
                            response = await client.PostAsync(createUrl, content);
                            responseContent = await response.Content.ReadAsStringAsync();
                        }

                        if (!response.IsSuccessStatusCode)
                        {
                            _logger.LogWarning(
                                "Failed to upsert doctor certificate to {Module}. DoctorId={DoctorId}, CertificateId={CertificateId}, Status={StatusCode}, Response={Response}",
                                DoctorCertificatesEndpoint,
                                doctor.Id,
                                certificate.Id,
                                response.StatusCode,
                                responseContent.Length > 500 ? responseContent.Substring(0, 500) + "..." : responseContent);
                            continue;
                        }

                        var zohoCertificateRecordId = !string.IsNullOrWhiteSpace(existingRecordId)
                            ? existingRecordId
                            : ExtractZohoContactIdFromResponse(responseContent);

                        // Persist the Zoho cert record ID locally so future syncs can find it without searching
                        if (!string.IsNullOrWhiteSpace(zohoCertificateRecordId) && certificate.ZohoCertificateId != zohoCertificateRecordId)
                        {
                            var localCert = await _doctorCertificateRepository
                                .Where(c => c.Id == certificate.Id)
                                .FirstOrDefaultAsync();
                            if (localCert != null)
                            {
                                localCert.ZohoCertificateId = zohoCertificateRecordId;
                                unitOfWork.Commit();
                                _logger.LogInformation("Stored ZohoCertificateId={ZohoId} for local cert {CertId}", zohoCertificateRecordId, certificate.Id);
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(zohoCertificateRecordId) && !string.IsNullOrWhiteSpace(certificate.CertificateUrl))
                        {
                            var blobUrl = ImagePathHelper.ToBlobImageUrl(certificate.CertificateUrl);
                            await UploadImageAttachmentAsync(DoctorCertificatesEndpoint, zohoCertificateRecordId, blobUrl, "Certificate_Photo");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex,
                            "Failed to sync certificate to {Module}. DoctorId={DoctorId}, CertificateId={CertificateId}",
                            DoctorCertificatesEndpoint,
                            doctor.Id,
                            certificate.Id);
                    }
                }
            }

            public async Task<bool> PushDoctorCertificatesToZohoAsync(int doctorId)
            {
                try
                {
                    var doctor = await _doctorRepository.GetAllAsNoTracking()
                        .Where(d => d.Id == doctorId)
                        .Include(d => d.DoctorCertificates)
                        .Include(d => d.User)
                        .FirstOrDefaultAsync();

                    if (doctor == null)
                    {
                        _logger.LogWarning("PushDoctorCertificatesToZoho — doctor Id={Id} not found", doctorId);
                        return false;
                    }

                    using var client = await GetAuthenticatedHttpClientAsync();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    await UpsertDoctorCertificatesToCustomModuleAsync(client, doctor, doctor.ZohoId ?? doctor.Code);
                    _logger.LogInformation("PushDoctorCertificatesToZoho done — doctorId={Id}", doctorId);
                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "PushDoctorCertificatesToZohoAsync error for doctorId={Id}", doctorId);
                    return false;
                }
            }

            /// <summary>
            /// For an existing doctor already in Zoho, upload certificate photos to their existing Zoho cert records.
            /// Uses ZohoCertificateId if stored locally; otherwise searches by doctor + title + year.
            /// </summary>
            private async Task UploadCertificatePhotosAsync(HttpClient client, Doctor doctor, string zohoContactId)
            {
                if (doctor == null || string.IsNullOrWhiteSpace(zohoContactId))
                    return;

                var certificates = doctor.DoctorCertificates?
                    .Where(c => c != null && !string.IsNullOrWhiteSpace(c.CertificateUrl))
                    .ToList();

                if (certificates == null || certificates.Count == 0)
                    return;

                foreach (var certificate in certificates)
                {
                    try
                    {
                        // Resolve the Zoho cert record ID
                        string zohoCertId = certificate.ZohoCertificateId;

                        if (string.IsNullOrWhiteSpace(zohoCertId))
                        {
                            var certName = !string.IsNullOrWhiteSpace(certificate.Title)
                                ? certificate.Title
                                : certificate.TitleAr;
                            zohoCertId = await SearchCertificateInZohoAsync(client, zohoContactId, certName, certificate.Year);
                        }

                        if (string.IsNullOrWhiteSpace(zohoCertId))
                        {
                            _logger.LogWarning("Cannot find Zoho cert record for doctor {DoctorCode}, cert {CertId} — skipping photo upload",
                                doctor.Code, certificate.Id);
                            continue;
                        }

                        var blobUrl = ImagePathHelper.ToBlobImageUrl(certificate.CertificateUrl);
                        await UploadZohoPhotoFieldAsync(DoctorCertificatesEndpoint, zohoCertId, blobUrl, "Certificate_Photo");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to upload cert photo for doctor {DoctorCode}, cert {CertId}",
                            doctor.Code, certificate.Id);
                    }
                }
            }

            /// <summary>
            /// Uploads an image to a Zoho CRM Image Upload field.
            /// Strategy:
            ///   1. POST /crm/v3/files  — upload bytes, get file_id
            ///   2. PUT /crm/v3/{module}/{recordId} with {"data":[{fieldApiName:[{"file_id":"..."}]}]}
            ///      — this is the correct Zoho v3 way to set an Image Upload field.
            ///   3. Fallback: upload to Attachments tab if steps 1-2 fail.
            /// </summary>
            private async Task<bool> UploadZohoPhotoFieldAsync(string moduleApiName, string recordId, string imageUrl, string fieldApiName)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(imageUrl) || string.IsNullOrWhiteSpace(recordId))
                        return false;

                    var (imageBytes, fileName, contentType) = await DownloadImageBytesAsync(imageUrl);
                    if (imageBytes == null || imageBytes.Length == 0)
                    {
                        _logger.LogWarning("Cannot upload {FieldName}: empty bytes for URL={Url}", fieldApiName, imageUrl);
                        return false;
                    }

                    string timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
                    string uniqueId = Guid.NewGuid().ToString().Substring(0, 8);
                    string extension = string.IsNullOrWhiteSpace(Path.GetExtension(fileName)) ? ".jpg" : Path.GetExtension(fileName);
                    string uploadFileName = $"{fieldApiName}_{timestamp}_{uniqueId}{extension}";

                    using var client = await GetAuthenticatedHttpClientAsync();

                    // ── Step 1: Upload file to Zoho Files API → get file_id ──
                    var filesUrl = BuildApiUrl("files");
                    string fileId = null;

                    using (var uploadForm = new MultipartFormDataContent())
                    {
                        var fileContent = new ByteArrayContent(imageBytes);
                        fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                        uploadForm.Add(fileContent, "file", uploadFileName);

                        _logger.LogInformation("Step 1: Uploading {FieldName} to Zoho Files API for {Module}/{RecordId}", fieldApiName, moduleApiName, recordId);
                        var uploadResp = await client.PostAsync(filesUrl, uploadForm);
                        var uploadBody = await uploadResp.Content.ReadAsStringAsync();

                        if (uploadResp.IsSuccessStatusCode)
                        {
                            // Response: {"data":[{"code":"SUCCESS","details":{"id":"file_id_here"},...}]}
                            using var doc = JsonDocument.Parse(uploadBody);
                            if (doc.RootElement.TryGetProperty("data", out var dataArr) && dataArr.GetArrayLength() > 0)
                            {
                                var first = dataArr[0];
                                if (first.TryGetProperty("details", out var details) && details.TryGetProperty("id", out var idProp))
                                    fileId = idProp.GetString();
                            }
                            _logger.LogInformation("Step 1 succeeded. file_id={FileId}", fileId ?? "<not found in response>");
                        }
                        else
                        {
                            _logger.LogWarning("Step 1 failed (Status={Status}): {Body}", uploadResp.StatusCode,
                                uploadBody.Length > 300 ? uploadBody.Substring(0, 300) + "..." : uploadBody);
                        }
                    }

                    // ── Step 2: Update the record's Image Upload field with the file_id ──
                    if (!string.IsNullOrWhiteSpace(fileId))
                    {
                        var updateUrl = BuildApiUrl($"{moduleApiName}/{recordId}");
                        var updatePayload = JsonSerializer.Serialize(new
                        {
                            data = new[] { new Dictionary<string, object>
                            {
                                [fieldApiName] = new[] { new Dictionary<string, string> { ["file_id"] = fileId } }
                            }}
                        });

                        using var client2 = await GetAuthenticatedHttpClientAsync();
                        var updateContent = new StringContent(updatePayload, Encoding.UTF8, "application/json");
                        _logger.LogInformation("Step 2: Setting {FieldName}=[file_id={FileId}] on {Module}/{RecordId}", fieldApiName, fileId, moduleApiName, recordId);

                        var updateResp = await client2.PutAsync(updateUrl, updateContent);
                        var updateBody = await updateResp.Content.ReadAsStringAsync();

                        if (updateResp.IsSuccessStatusCode)
                        {
                            _logger.LogInformation("Successfully set {FieldName} on {Module}/{RecordId}. Response: {Response}",
                                fieldApiName, moduleApiName, recordId,
                                updateBody.Length > 200 ? updateBody.Substring(0, 200) + "..." : updateBody);
                            return true;
                        }

                        _logger.LogWarning("Step 2 failed (Status={Status}): {Body}. Falling back to Attachments.",
                            updateResp.StatusCode, updateBody.Length > 300 ? updateBody.Substring(0, 300) + "..." : updateBody);
                    }

                    // ── Fallback: upload to Attachments tab ──
                    _logger.LogInformation("Fallback: uploading {FieldName} to Attachments tab for {Module}/{RecordId}", fieldApiName, moduleApiName, recordId);
                    return await UploadImageAttachmentAsync(moduleApiName, recordId, imageUrl, fieldApiName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error uploading {FieldName} for {Module}/{RecordId}", fieldApiName, moduleApiName, recordId);
                    return false;
                }
            }

            private async Task<string> SearchCertificateInZohoAsync(HttpClient client, string zohoContactId, string certificateName, int? year)
            {
                try
                {
                    var criteriaBuilder = new System.Text.StringBuilder();
                    criteriaBuilder.Append($"(Doctors_Name:equals:{zohoContactId})");
                    criteriaBuilder.Append($"and(Name:equals:{certificateName.Trim()})");
                    if (year.HasValue)
                        criteriaBuilder.Append($"and(Year:equals:{year.Value})");

                    var url = BuildApiUrl($"{DoctorCertificatesEndpoint}/search?criteria={Uri.EscapeDataString(criteriaBuilder.ToString())}&fields=id");
                    var response = await client.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                        return null;

                    var body = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(body);
                    if (doc.RootElement.TryGetProperty("data", out var data) && data.GetArrayLength() > 0)
                    {
                        var first = data[0];
                        if (first.TryGetProperty("id", out var idProp))
                            return idProp.GetString();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to search for existing certificate in Zoho. ContactId={ContactId}, Name={Name}", zohoContactId, certificateName);
                }
                return null;
            }

            private async Task<string> ResolveExistingZohoContactIdAsync(
                HttpClient client,
                ZohoRegistrationDoctorDto doctor,
                string resolvedPhoneNumber,
                string sanitizedEmail)
            {
                if (doctor == null)
                {
                    return null;
                }

                if (IsLikelyZohoRecordId(doctor.Id))
                {
                    return doctor.Id;
                }

                var doctorCode = !string.IsNullOrWhiteSpace(doctor.DoctorCode)
                    ? doctor.DoctorCode
                    : doctor.Id;

                var byCode = await SearchZohoContactIdByFieldAsync(client, "Code", doctorCode);
                if (!string.IsNullOrWhiteSpace(byCode))
                {
                    return byCode;
                }

                var nationalId = !string.IsNullOrWhiteSpace(doctor.NationalId2)
                    ? doctor.NationalId2
                    : doctor.NationalId;

                var byNationalId = await SearchZohoContactIdByFieldAsync(client, "National_ID", nationalId);
                if (!string.IsNullOrWhiteSpace(byNationalId))
                {
                    return byNationalId;
                }

                byNationalId = await SearchZohoContactIdByFieldAsync(client, "National_ID2", nationalId);
                if (!string.IsNullOrWhiteSpace(byNationalId))
                {
                    return byNationalId;
                }

                var byPhone = await SearchZohoContactIdByFieldAsync(client, "Phone_Number", resolvedPhoneNumber);
                if (!string.IsNullOrWhiteSpace(byPhone))
                {
                    return byPhone;
                }

                byPhone = await SearchZohoContactIdByFieldAsync(client, "PhoneNumber", resolvedPhoneNumber);
                if (!string.IsNullOrWhiteSpace(byPhone))
                {
                    return byPhone;
                }

                var byEmail = await SearchZohoContactIdByFieldAsync(client, "Email", sanitizedEmail);
                if (!string.IsNullOrWhiteSpace(byEmail))
                {
                    return byEmail;
                }

                byEmail = await SearchZohoContactIdByFieldAsync(client, "Email_1", sanitizedEmail);
                if (!string.IsNullOrWhiteSpace(byEmail))
                {
                    return byEmail;
                }

                return null;
            }

            private async Task<string> SearchZohoContactIdByFieldAsync(HttpClient client, string fieldApiName, string value)
            {
                if (string.IsNullOrWhiteSpace(fieldApiName) || string.IsNullOrWhiteSpace(value))
                {
                    return null;
                }

                try
                {
                    var criteria = $"({fieldApiName}:equals:{value.Trim()})";
                    var url = BuildApiUrl($"{DoctorsEndpoint}/search?criteria={Uri.EscapeDataString(criteria)}&fields=id");
                    var response = await client.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                    {
                        return null;
                    }

                    var body = await response.Content.ReadAsStringAsync();
                    if (string.IsNullOrWhiteSpace(body))
                    {
                        _logger.LogDebug("Zoho search returned empty body. Field={Field}, Value={Value}", fieldApiName, value);
                        return null;
                    }

                    var trimmedBody = body.TrimStart();
                    if (!(trimmedBody.StartsWith("{") || trimmedBody.StartsWith("[")))
                    {
                        _logger.LogWarning("Zoho search returned non-JSON body. Field={Field}, Value={Value}, BodyPreview={BodyPreview}",
                            fieldApiName,
                            value,
                            body.Length > 200 ? body.Substring(0, 200) + "..." : body);
                        return null;
                    }

                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoRegistrationDoctorDto>>(body,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = false });

                    return result?.Data?.FirstOrDefault()?.Id;
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "Failed to parse Zoho search response. Field={Field}, Value={Value}", fieldApiName, value);
                    return null;
                }
                catch
                {
                    return null;
                }
            }

            private static bool IsLikelyZohoRecordId(string value)
            {
                return !string.IsNullOrWhiteSpace(value)
                       && value.Length >= 10
                       && value.All(char.IsDigit);
            }

            // ===================== Reading from Zoho =====================

            public async Task<List<ZohoRegistrationDoctorDto>> GetDoctorsLightAsync()
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var doctors = new List<ZohoRegistrationDoctorDto>();
                string pageToken = null;
                bool moreRecords = true;
                const string fields = "id,Code,Full_Name,Phone_Number,Email,Doctor_Stage1";

                while (moreRecords)
                {
                    var url = BuildApiUrl($"{DoctorsEndpoint}?per_page=200&fields={fields}" +
                                         (pageToken != null ? $"&page_token={pageToken}" : ""));

                    var response = await client.GetAsync(url);
                    var body = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                        throw new HttpRequestException($"Zoho API error {response.StatusCode}: {body}");

                    var result = System.Text.Json.JsonSerializer.Deserialize<ZohoApiResponse<ZohoRegistrationDoctorDto>>(
                        body, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = false });

                    if (result?.Data != null && result.Data.Any())
                    {
                        doctors.AddRange(result.Data);
                        pageToken   = result.Info?.NextPageToken;
                        moreRecords = result.Info?.MoreRecords ?? false;
                    }
                    else
                    {
                        moreRecords = false;
                    }

                    await Task.Delay(300); // avoid rate limit
                }

                return doctors;
            }

            public async Task<IEnumerable<ZohoRegistrationDoctorDto>> GetDoctorsFromZohoAsync()
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var doctors = new List<ZohoRegistrationDoctorDto>();
                string pageToken = null;
                bool moreRecords = true;

                var fields = "id,Doctor_Name,First_Name,Last_Name,FullName,FullNameAr,PhoneNumber,Phone,Phone_Number,Email,Password,GenderName,Seniority_Level,SpecialityName,National_ID2,Syndicate_ID,License_Number,BirthDay,Description,Doctor_Stage,Salutation,Last_Activity_Time,Record_Image,Medical_License_or_Clinic_License_Photo1,Medical_License_or_Clinic_License_Photo2,Medical_License_or_Clinic_License_Photo3,Medical_License_or_Clinic_License_Photo4,National_Id_Photo1,National_Id_Photo2,Syndicate_Id_Photo,Form,Approvel";
                fields += ",Medical_License_Photo,Clinic_License_Photo";

                try
                {
                    while (moreRecords)
                    {
                        var url = BuildApiUrl($"{DoctorsEndpoint}?per_page=200&fields={fields}" +
                                              (pageToken != null ? $"&page_token={pageToken}" : ""));

                        _logger.LogInformation("Fetching doctors from Zoho CRM - PageToken: {PageToken}", pageToken);

                        var response = await client.GetAsync(url);
                        var responseContent = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                        {
                            _logger.LogError("Zoho API Error - Status: {StatusCode}, Response: {Response}",
                                response.StatusCode, responseContent);
                            throw new HttpRequestException(
                                $"Zoho API request failed with status code {response.StatusCode}: {responseContent}");
                        }

                        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                        var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoRegistrationDoctorDto>>(responseContent, options);

                        if (result?.Data != null && result.Data.Any())
                        {
                            doctors.AddRange(result.Data);
                            _logger.LogInformation("Retrieved {Count} doctors", result.Data.Count);
                            pageToken = result.Info?.NextPageToken;
                            moreRecords = result.Info?.MoreRecords ?? false;
                        }
                        else
                        {
                            moreRecords = false;
                        }
                    }

                    _logger.LogInformation("Successfully retrieved {Count} doctors from Zoho CRM", doctors.Count);
                    return doctors;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error getting doctors from Zoho CRM");
                    throw;
                }
            }

            public async Task<IEnumerable<ZohoRegistrationCertificateDto>> GetDoctorCertificatesFromZohoAsync(string zohoId)
            {
                if (string.IsNullOrWhiteSpace(zohoId))
                    throw new ArgumentException("ZohoId is required", nameof(zohoId));

                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var fields = "id,Code,Certificate_Description,Certificate_Description_Arabic,Year,Certificate_Photo,Name,Certificate_Title_Arabic,Doctors_Name,Doctors_Name.National_ID2,Doctors_Name.National_ID,Doctor_Stage1,Doctor_Stage";
                var url = BuildApiUrl($"{DoctorCertificatesEndpoint}/{zohoId}?fields={fields}");

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == System.Net.HttpStatusCode.NoContent || string.IsNullOrWhiteSpace(responseContent))
                {
                    _logger.LogInformation("Zoho returned no certificates for ZohoId {ZohoId}", zohoId);
                    return new List<ZohoRegistrationCertificateDto>();
                }

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Zoho certificate API error for ZohoId {ZohoId} - Status: {StatusCode}, Response: {Response}",
                        zohoId, response.StatusCode, responseContent);
                    throw new HttpRequestException($"Zoho certificate request failed with status code {response.StatusCode}: {responseContent}");
                }

                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoRegistrationCertificateDto>>(responseContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = false });

                return result?.Data ?? new List<ZohoRegistrationCertificateDto>();
            }

            public async Task<IEnumerable<ZohoClinicRegistrationDto>> GetClinicRegistrationsFromZohoAsync(string zohoId)
            {
                if (string.IsNullOrWhiteSpace(zohoId))
                    throw new ArgumentException("ZohoId is required", nameof(zohoId));

                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var fields = "id,Appartment_Number,Appartment,Owner,Area,Building,Building1,City,Name,Connected_To__s,Created_By,Doctor_Nme,Email,Email_Opt_Out,Feature,FixedFee,Floor,Formula_8,Insurance_Companies,Land_Line,Land_Line_2,Land_Mark,Modified_By,Phone_1,Phone_Number_2,Record_Image,Secondary_Email,Service,Street,Street1,Tag,field6,field5,field9,field,field15,field11,field10,field3,field2,field8,field13,field4,field14,field7,field12,field1";
                var url = BuildApiUrl($"{ClinicRegistrationEndpoint}/{zohoId}?fields={fields}");

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == System.Net.HttpStatusCode.NoContent || string.IsNullOrWhiteSpace(responseContent))
                {
                    _logger.LogInformation("Zoho returned no clinic registration for ZohoId {ZohoId}", zohoId);
                    return new List<ZohoClinicRegistrationDto>();
                }

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Zoho clinic registration API error for ZohoId {ZohoId} - Status: {StatusCode}, Response: {Response}",
                        zohoId, response.StatusCode, responseContent);
                    throw new HttpRequestException($"Zoho clinic registration request failed with status code {response.StatusCode}: {responseContent}");
                }

                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoClinicRegistrationDto>>(responseContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = false });

                return result?.Data ?? new List<ZohoClinicRegistrationDto>();
            }

            public async Task<int?> CreateHealthEntityFromClinicRegistrationAsync(string zohoId)
            {
                if (string.IsNullOrWhiteSpace(zohoId))
                    throw new ArgumentException("ZohoId is required", nameof(zohoId));

                var clinics = await GetClinicRegistrationsFromZohoAsync(zohoId);
                var clinic = clinics?.FirstOrDefault();
                if (clinic == null)
                {
                    _logger.LogWarning("No clinic registration found in Zoho for ZohoId {ZohoId}", zohoId);
                    return null;
                }

                var (nationalId, zohoDoctorId, doctorCode) = await ResolveNationalIdFromClinicLookupAsync(clinic.DoctorNme);

                Doctor doctorCandidate = null;

                // 1. ZohoId — fastest, no ambiguity
                if (!string.IsNullOrWhiteSpace(zohoDoctorId))
                    doctorCandidate = await _doctorRepository.GetAll().FirstOrDefaultAsync(d => d.ZohoId == zohoDoctorId);

                // 2. Code
                if (doctorCandidate == null && !string.IsNullOrWhiteSpace(doctorCode))
                    doctorCandidate = await _doctorRepository.GetAll().FirstOrDefaultAsync(d => d.Code == doctorCode);

              
                if (doctorCandidate == null)
                {
                    _logger.LogWarning("No active doctor found for ZohoId={ZId}, Code={Code}, NationalId={NatId} while importing clinic {ZohoId}",
                        zohoDoctorId, doctorCode, nationalId, zohoId);
                    return null;
                }

                var cityId = await ResolveCityIdFromLookupAsync(clinic.City);
                var areaId = await ResolveAreaIdFromLookupAsync(clinic.Area, cityId);
                var featureIds = await ResolveFeatureIdsAsync(clinic.Feature);
                var serviceIds = await ResolveServiceIdsAsync(clinic.Service);
                var insuranceIds = await ResolveInsuranceCompanyIdsAsync(clinic.InsuranceCompanies);
                var fixedFee = ParseNullableDecimal(FirstNonEmpty(clinic.FixedFee, clinic.FixedFeeAr)?.ToString());
                var floorText = FirstNonEmpty(ConvertZohoValueToString(clinic.Floor), ConvertZohoValueToString(clinic.FloorAr));
                var phones = BuildClinicPhoneList(clinic);
                var logoPath = await TryDownloadClinicRegistrationLogoAsync(zohoId, clinic.RecordImage);

                var existing = await _healthEntityRepository.GetAll().FirstOrDefaultAsync(h => h.ZohoRecordId == zohoId);
                if (existing != null)
                {
                    ApplyClinicRegistrationScalars(existing, clinic, zohoId, cityId, areaId, fixedFee, floorText, logoPath);
                    _healthEntityRepository.Update(existing);
                    unitOfWork.Commit();

                    await SyncHealthEntityRelatedDataAsync(existing.Id, doctorCandidate.Id, phones, featureIds, serviceIds, insuranceIds);

                    _logger.LogInformation(
                        "Updated HealthEntity {HealthEntityId} from clinic registration ZohoId {ZohoId} for DoctorId {DoctorId}",
                        existing.Id, zohoId, doctorCandidate.Id);

                    return existing.Id;
                }

                var healthEntity = new HealthEntity
                {
                    HealthEntityTypeId = 1,
                    Inactive = false,
                    IsApproved = true,
                    CreatedDate = DateTime.UtcNow,
                    CountryId = 1
                };

                ApplyClinicRegistrationScalars(healthEntity, clinic, zohoId, cityId, areaId, fixedFee, floorText, logoPath);

                foreach (var phone in phones)
                {
                    healthEntity.HealthEntityPhones.Add(new HealthEntityPhone { Phone = phone });
                }

                foreach (var featureId in featureIds)
                {
                    healthEntity.HealthEntityFeatures.Add(new HealthEntityFeatures { featureID = featureId });
                }

                foreach (var serviceId in serviceIds)
                {
                    healthEntity.HealthEntityServices.Add(new HealthEntityService { ClinicServiceId = serviceId });
                }

                healthEntity.HealthEntityDoctors.Add(new HealthEntityDoctor
                {
                    DoctorId = doctorCandidate.Id,
                    Inactive = false
                });

                await _healthEntityRepository.AddAsync(healthEntity);
                unitOfWork.Commit();

                foreach (var insuranceId in insuranceIds)
                {
                    await _healthEntityInsuranceCompaniesRepository.AddAsync(new HealthEntity_InsuranceCompanies
                    {
                        HealthEntityID = healthEntity.Id,
                        InsCompanyID = insuranceId
                    });
                }

                if (insuranceIds.Any())
                {
                    unitOfWork.Commit();
                }

                _logger.LogInformation(
                    "Created HealthEntity {HealthEntityId} from clinic registration ZohoId {ZohoId} for DoctorId {DoctorId}",
                    healthEntity.Id, zohoId, doctorCandidate.Id);

                return healthEntity.Id;
            }

            private static List<string> BuildClinicPhoneList(ZohoClinicRegistrationDto clinic)
            {
                return new[]
                {
                    clinic.Phone1,
                    clinic.Phone2,
                    clinic.LandLine,
                    clinic.LandLine2
                }
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Select(p => p.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            }

            private void ApplyClinicRegistrationScalars(
                HealthEntity healthEntity,
                ZohoClinicRegistrationDto clinic,
                string zohoId,
                int? cityId,
                int? areaId,
                decimal? fixedFee,
                string floorText,
                string logoPath)
            {
                healthEntity.HealthEntityTypeId = 1;
                healthEntity.Name = FirstNonEmpty(clinic.Name);
                healthEntity.NameAr = FirstNonEmpty(clinic.ClinicNameAr);
                healthEntity.Email = FirstNonEmpty(clinic.Email, clinic.SecondaryEmail);
                healthEntity.CountryId = 1;
                healthEntity.CityId = cityId;
                healthEntity.AreaId = areaId;
                healthEntity.Address = FirstNonEmpty(ConvertZohoValueToString(clinic.FullAddressAr));
                healthEntity.BlockNo = FirstNonEmpty(clinic.Building, clinic.BuildingAr, ConvertZohoValueToString(clinic.Building1));
                healthEntity.Street = FirstNonEmpty(clinic.StreetAr);
                healthEntity.ApartmentNo = FirstNonEmpty(
                    ConvertZohoValueToString(clinic.AppartmentNumber),
                    ConvertZohoValueToString(clinic.Appartment),
                    ConvertZohoValueToString(clinic.AppartmentNumberAr));
                healthEntity.FloorNo = ExtractFirstInteger(floorText);
                healthEntity.FixedFee = fixedFee;
                healthEntity.Inactive = false;
                healthEntity.IsApproved = true;
                healthEntity.ZohoRecordId = zohoId;

                if (!string.IsNullOrWhiteSpace(logoPath))
                {
                    healthEntity.Logo = logoPath;
                }
            }

            private async Task SyncHealthEntityRelatedDataAsync(
                int healthEntityId,
                int doctorId,
                List<string> phones,
                List<int> featureIds,
                List<int> serviceIds,
                List<string> insuranceIds)
            {
                await EnsureDoctorHealthEntityLinkAsync(doctorId, healthEntityId);

                _healthEntityPhoneRepository.Delete(x => x.HealthEntityId == healthEntityId);
                _healthEntityFeaturesRepository.Delete(x => x.HealthEntityID == healthEntityId);
                _healthEntityServiceRepository.Delete(x => x.HealthEntityId == healthEntityId);
                _healthEntityInsuranceCompaniesRepository.Delete(x => x.HealthEntityID == healthEntityId);

                foreach (var phone in phones)
                {
                    await _healthEntityPhoneRepository.AddAsync(new HealthEntityPhone
                    {
                        HealthEntityId = healthEntityId,
                        Phone = phone
                    });
                }

                foreach (var featureId in featureIds)
                {
                    await _healthEntityFeaturesRepository.AddAsync(new HealthEntityFeatures
                    {
                        HealthEntityID = healthEntityId,
                        featureID = featureId
                    });
                }

                foreach (var serviceId in serviceIds)
                {
                    await _healthEntityServiceRepository.AddAsync(new HealthEntityService
                    {
                        HealthEntityId = healthEntityId,
                        ClinicServiceId = serviceId
                    });
                }

                foreach (var insuranceId in insuranceIds)
                {
                    await _healthEntityInsuranceCompaniesRepository.AddAsync(new HealthEntity_InsuranceCompanies
                    {
                        HealthEntityID = healthEntityId,
                        InsCompanyID = insuranceId
                    });
                }

                unitOfWork.Commit();
            }

            private async Task EnsureDoctorHealthEntityLinkAsync(int doctorId, int healthEntityId)
            {
                var link = await _healthEntityDoctorRepository.GetAsync(x =>
                    x.DoctorId == doctorId && x.HealthEntityId == healthEntityId);

                if (link == null)
                {
                    await _healthEntityDoctorRepository.AddAsync(new HealthEntityDoctor
                    {
                        DoctorId = doctorId,
                        HealthEntityId = healthEntityId,
                        Inactive = false
                    });
                    return;
                }

                if (link.Inactive)
                {
                    link.Inactive = false;
                    _healthEntityDoctorRepository.Update(link);
                }
            }

            private async Task<string> TryDownloadClinicRegistrationLogoAsync(string zohoId, object recordImage)
            {
                if (string.IsNullOrWhiteSpace(zohoId) || recordImage == null)
                    return null;

                const string storageFolder = "Images/HealthEntity/Logos";
                const string blobFolder = "HealthEntity/Logos";

                if (recordImage is ZohoImageUploadDto uploadDto)
                {
                    return await TryDownloadImageUploadAsync(
                        new List<ZohoImageUploadDto> { uploadDto },
                        zohoId,
                        ClinicRegistrationEndpoint,
                        storageFolder,
                        blobFolder);
                }

                if (recordImage is IEnumerable<ZohoImageUploadDto> uploadList && recordImage is not string)
                {
                    var images = uploadList.Where(i => i != null).ToList();
                    if (images.Any())
                    {
                        return await TryDownloadImageUploadAsync(
                            images, zohoId, ClinicRegistrationEndpoint, storageFolder, blobFolder);
                    }
                }

                if (recordImage is JsonElement jsonElement)
                {
                    try
                    {
                        if (jsonElement.ValueKind == JsonValueKind.Array)
                        {
                            var images = JsonSerializer.Deserialize<List<ZohoImageUploadDto>>(jsonElement.GetRawText());
                            if (images?.Any() == true)
                            {
                                return await TryDownloadImageUploadAsync(
                                    images, zohoId, ClinicRegistrationEndpoint, storageFolder, blobFolder);
                            }
                        }
                        else if (jsonElement.ValueKind == JsonValueKind.Object)
                        {
                            var image = JsonSerializer.Deserialize<ZohoImageUploadDto>(jsonElement.GetRawText());
                            if (image != null)
                            {
                                return await TryDownloadImageUploadAsync(
                                    new List<ZohoImageUploadDto> { image },
                                    zohoId,
                                    ClinicRegistrationEndpoint,
                                    storageFolder,
                                    blobFolder);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to deserialize clinic Record_Image for ZohoId {ZohoId}", zohoId);
                    }
                }

                var (fieldsAttachmentId, fileId, downloadUrl) = ExtractZohoImageIds(recordImage);

                if (!string.IsNullOrWhiteSpace(fieldsAttachmentId))
                {
                    var fromAttachment = await DownloadAndSaveFieldAttachmentDocAsync(
                        zohoId,
                        fieldsAttachmentId,
                        ClinicRegistrationEndpoint,
                        storageFolder,
                        blobFolder);
                    if (!string.IsNullOrWhiteSpace(fromAttachment))
                        return fromAttachment;
                }

                var fromPhotoEndpoint = await DownloadAndSaveModuleRecordPhotoAsync(
                    zohoId,
                    ClinicRegistrationEndpoint,
                    storageFolder,
                    blobFolder);
                if (!string.IsNullOrWhiteSpace(fromPhotoEndpoint))
                    return fromPhotoEndpoint;

                if (!string.IsNullOrWhiteSpace(downloadUrl))
                {
                    var fromUrl = await DownloadAndSaveDocumentFromUrlAsync(downloadUrl, storageFolder, blobFolder);
                    if (!string.IsNullOrWhiteSpace(fromUrl))
                        return fromUrl;
                }

                if (!string.IsNullOrWhiteSpace(fileId))
                {
                    var fromFileId = await DownloadAndSaveFileByFileIdDocAsync(fileId);
                    if (!string.IsNullOrWhiteSpace(fromFileId))
                        return fromFileId;
                }

                var rawString = recordImage.ToString();
                if (LooksLikeHttpUrl(rawString))
                {
                    return await DownloadAndSaveDocumentFromUrlAsync(rawString, storageFolder, blobFolder);
                }

                _logger.LogWarning(
                    "Could not download clinic logo for ZohoId {ZohoId}. RecordImageType={RecordImageType}",
                    zohoId,
                    recordImage.GetType().Name);
                return null;
            }

         

            public async Task<int> ImportDoctorCertificatesFromZohoAsync(string zohoId)
            {
                if (string.IsNullOrWhiteSpace(zohoId))
                    throw new ArgumentException("ZohoId is required", nameof(zohoId));

                _logger.LogInformation("Zoho certificate import started for doctor ZohoId {ZohoId}", zohoId);

                var zohoCertificates = await GetDoctorCertificatesFromZohoAsync(zohoId);
                int importedOrUpdated = 0;
                int skipped = 0;

                foreach (var certificate in zohoCertificates)
                {
                    try
                    {
                        if (certificate == null || string.IsNullOrWhiteSpace(certificate.Id))
                        {
                            skipped++;
                            continue;
                        }

                        var nationalId = await ResolveNationalIdFromCertificateLookupAsync(certificate.DoctorsName);
                        if (string.IsNullOrWhiteSpace(nationalId))
                        {
                            _logger.LogWarning("Skipping certificate {CertificateZohoId}: could not resolve doctor NationalId from Doctors_Name lookup", certificate.Id);
                            skipped++;
                            continue;
                        }

                        var doctorCandidate = await _doctorRepository.GetAll()
                            .FirstOrDefaultAsync(d => d.NationalId == nationalId);

                        if (doctorCandidate == null)
                        {
                            _logger.LogWarning("Skipping certificate {CertificateZohoId}: no local doctor found with NationalId {NationalId}", certificate.Id, nationalId);
                            skipped++;
                            continue;
                        }

                        if (doctorCandidate.Inactive)
                        {
                            _logger.LogWarning("Skipping certificate {CertificateZohoId}: doctor with NationalId {NationalId} is inactive", certificate.Id, nationalId);
                            skipped++;
                            continue;
                        }

                        var doctor = doctorCandidate;
                        var certificateDoctorStage = FirstNonEmpty(certificate.DoctorStage1, certificate.DoctorStage);
                        var mappedStatusId = TryMapDoctorStageToStatusId(certificateDoctorStage);
                        if (mappedStatusId.HasValue && doctor.StatusId != mappedStatusId.Value)
                        {
                            doctor.StatusId = mappedStatusId.Value;
                        }

                        var yearValue = ParseNullableInt(certificate.Year);
                        var certificateCode = NormalizeCertificateCode(certificate.Code);

                        var localCertificate = await _doctorCertificateRepository.GetAll()
                            .FirstOrDefaultAsync(c =>
                                c.ZohoCertificateId == certificate.Id ||
                                (!string.IsNullOrWhiteSpace(certificateCode) && c.Code == certificateCode));

                        var isNewCertificate = localCertificate == null;
                        if (isNewCertificate)
                        {
                            localCertificate = new DoctorCertificate
                            {
                                DoctorId = doctor.Id,
                                Code = !string.IsNullOrWhiteSpace(certificateCode) ? certificateCode : GenerateDoctorCertificateCode(),
                                ZohoCertificateId = certificate.Id,
                                CreatedDate = DateTime.UtcNow
                            };

                            await _doctorCertificateRepository.AddAsync(localCertificate);
                        }

                        localCertificate.DoctorId = doctor.Id;
                        localCertificate.ZohoCertificateId = certificate.Id;
                        if (!string.IsNullOrWhiteSpace(certificateCode))
                        {
                            localCertificate.Code = certificateCode;
                        }
                        else if (string.IsNullOrWhiteSpace(localCertificate.Code))
                        {
                            localCertificate.Code = GenerateDoctorCertificateCode();
                        }

                        localCertificate.Title = TruncateString(certificate.Name, 100);
                        localCertificate.TitleAr = TruncateString(certificate.CertificateTitleArabic, 100);
                        localCertificate.Description = TruncateString(certificate.CertificateDescription, 150);
                        localCertificate.DescriptionAr = TruncateString(certificate.CertificateDescriptionArabic, 150);
                        localCertificate.Year = yearValue;

                        var certificateUrl = await TryDownloadCertificatePhotoAsync(certificate.Id, certificate.CertificatePhoto);
                        if (!string.IsNullOrWhiteSpace(certificateUrl))
                        {
                            localCertificate.CertificateUrl = certificateUrl;
                        }

                        if (!isNewCertificate)
                        {
                            _doctorCertificateRepository.Update(localCertificate);
                        }

                        unitOfWork.Commit();
                        importedOrUpdated++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed importing Zoho certificate {CertificateZohoId}", certificate?.Id);
                        skipped++;
                    }
                }

                _logger.LogInformation("Zoho certificate import finished. Imported/Updated={ImportedOrUpdated}, Skipped={Skipped}", importedOrUpdated, skipped);
                return importedOrUpdated;
            }

            public async Task<bool> DeleteFirstNDoctorsAsync(int count)
            {
                if (count <= 0)
                {
                    _logger.LogWarning("Invalid count provided for doctor deletion");
                    return false;
                }

                try
                {
                    _logger.LogInformation($"Starting to delete first {count} doctors from Zoho CRM");

                    var allDoctors = await GetDoctorsFromZohoAsync();
                    var doctorIds = allDoctors.Take(count).Select(d => d.Id).ToList();

                    if (!doctorIds.Any())
                    {
                        _logger.LogInformation("No doctors found to delete");
                        return true;
                    }

                    _logger.LogInformation($"Found {doctorIds.Count} doctors to delete");

                    var batchSize = 100;
                    var batches = doctorIds.Batch(batchSize);
                    int deletedCount = 0;
                    int batchNumber = 1;
                    int totalBatches = (int)Math.Ceiling(doctorIds.Count / (double)batchSize);

                    foreach (var batch in batches)
                    {
                        var batchList = batch.ToList();
                        var success = await DeleteDoctorsBulkAsync(batchList);

                        if (success)
                        {
                            deletedCount += batchList.Count;
                            _logger.LogInformation($"Successfully deleted batch {batchNumber}/{totalBatches}. Total deleted: {deletedCount}");
                            await Task.Delay(1000);
                        }
                        else
                        {
                            _logger.LogError($"Failed to delete batch {batchNumber}/{totalBatches}");
                        }
                        batchNumber++;
                    }

                    _logger.LogInformation($"Completed deletion of {deletedCount} doctors");
                    return deletedCount > 0;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error deleting doctors from Zoho CRM");
                    throw;
                }
            }

            public async Task<(int Deleted, int Failed)> DeleteAllCertificatesFromZohoAsync()
            {
                int deleted = 0, failed = 0;
                var client = await GetAuthenticatedHttpClientAsync();
                bool morePages = true;
                string pageToken = null;

                while (morePages)
                {
                    // Fetch page of record IDs
                    var listUrl = BuildApiUrl(
                        $"{DoctorCertificatesEndpoint}?fields=id&per_page=100" +
                        (pageToken != null ? $"&page_token={Uri.EscapeDataString(pageToken)}" : ""));

                    var listResponse = await client.GetAsync(listUrl);
                    var listContent = await listResponse.Content.ReadAsStringAsync();

                    if (!listResponse.IsSuccessStatusCode || string.IsNullOrWhiteSpace(listContent))
                        break;

                    using var doc = System.Text.Json.JsonDocument.Parse(listContent);
                    var root = doc.RootElement;

                    if (!root.TryGetProperty("data", out var dataEl) || dataEl.ValueKind != System.Text.Json.JsonValueKind.Array)
                        break;

                    var ids = new List<string>();
                    foreach (var record in dataEl.EnumerateArray())
                    {
                        if (record.TryGetProperty("id", out var idEl))
                            ids.Add(idEl.GetString());
                    }

                    if (ids.Count == 0) break;

                    // Delete in batches of 100 (Zoho max)
                    for (int i = 0; i < ids.Count; i += 100)
                    {
                        var batch = ids.Skip(i).Take(100);
                        var idsParam = string.Join(",", batch);
                        var deleteUrl = BuildApiUrl($"{DoctorCertificatesEndpoint}?ids={Uri.EscapeDataString(idsParam)}");

                        var deleteResponse = await client.DeleteAsync(deleteUrl);
                        var deleteContent = await deleteResponse.Content.ReadAsStringAsync();

                        if (deleteResponse.IsSuccessStatusCode)
                        {
                            // Count individual results
                            try
                            {
                                using var delDoc = System.Text.Json.JsonDocument.Parse(deleteContent);
                                if (delDoc.RootElement.TryGetProperty("data", out var delData))
                                    foreach (var r in delData.EnumerateArray())
                                        if (r.TryGetProperty("code", out var code) && code.GetString() == "SUCCESS")
                                            deleted++;
                                        else
                                            failed++;
                            }
                            catch { deleted += batch.Count(); }
                        }
                        else
                        {
                            _logger.LogWarning("Delete batch failed. Status: {Status}, Body: {Body}",
                                deleteResponse.StatusCode, deleteContent);
                            failed += batch.Count();
                        }
                    }

                    // Check pagination
                    morePages = false;
                    if (root.TryGetProperty("info", out var info))
                    {
                        if (info.TryGetProperty("more_records", out var more) && more.GetBoolean())
                        {
                            morePages = true;
                            pageToken = info.TryGetProperty("next_page_token", out var npt) ? npt.GetString() : null;
                            if (string.IsNullOrWhiteSpace(pageToken)) morePages = false;
                        }
                    }
                }

                _logger.LogInformation("DeleteAllCertificatesFromZohoAsync complete. Deleted={Deleted}, Failed={Failed}", deleted, failed);
                return (deleted, failed);
            }

            // ===================== Lookup helpers =====================
            public async Task<IEnumerable<string>> GetAllSpecialistNamesAsync()
            {
                return await _specialistRepository
                    .GetAllAsNoTracking()
                    .Where(s => s.ParentId == null)
                    .Select(s => s.Name)
                    .OrderBy(n => n)
                    .ToListAsync();
            }

            private async Task<string> GetFieldIdAsync(string apiName)
            {
                try
                {
                    using var client = await GetAuthenticatedHttpClientAsync();
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    // Settings API = v2
                    var url = "https://www.zohoapis.com/crm/v2/settings/fields?module=CustomModule22";

                    _logger.LogInformation("Zoho request: GET {Url}", url);

                    var response = await client.GetAsync(url);
                    var json = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        // Check for OAuth scope error
                        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && json.Contains("OAUTH_SCOPE_MISMATCH"))
                        {
                            var errorMsg = "Zoho OAuth scope error: The access token doesn't have the required 'ZohoCRM.settings.fields.READ' scope. " +
                                           "To push subspecialties to Zoho, you need to update your OAuth scopes in Zoho API Console: " +
                                           "1. Go to https://api-console.zoho.com/ " +
                                           "2. Edit your app and add 'ZohoCRM.settings.fields.READ' and 'ZohoCRM.settings.fields.UPDATE' scopes " +
                                           "3. Re-authorize the application to get a new access token with these scopes.";
                            _logger.LogError(errorMsg);
                            throw new Exception(errorMsg);
                        }
                        throw new Exception($"Failed to fetch fields from Zoho. Status={response.StatusCode}, Body={json}");
                    }

                    using var doc = JsonDocument.Parse(json);
                    foreach (var field in doc.RootElement.GetProperty("fields").EnumerateArray())
                    {
                        var fieldApiName = field.GetProperty("api_name").GetString();
                        if (string.Equals(fieldApiName, apiName, StringComparison.OrdinalIgnoreCase))
                            return field.GetProperty("id").GetString()!;
                    }

                    throw new Exception($"Field '{apiName}' not found in Zoho CustomModule22 fields.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error getting field ID from Zoho for field: {ApiName}", apiName);
                    throw;
                }
            }

            public async Task<bool> PushSubspecialtiesToZohoAsync()
            {
                try
                {
                    // 1?? ??? ??????? ?? ?????????
                    var names = await GetAllSpecialistNamesAsync();
                    if (names == null || !names.Any())
                    {
                        _logger.LogWarning("No specialist names found in database to push to Zoho");
                        return false;
                    }

                    var distinctNames = names
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .Select(n => n.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(n => n)
                        .ToList();

                    if (!distinctNames.Any())
                    {
                        _logger.LogWarning("No valid specialist names to push to Zoho after filtering");
                        return false;
                    }

                    _logger.LogInformation("Found {Count} distinct specialist names to push to Zoho", distinctNames.Count);

                    // 2?? ??? Field ID ?? Zoho
                    string fieldId;
                    try
                    {
                        fieldId = await GetFieldIdAsync("SpecialityName");
                        _logger.LogInformation("Retrieved Zoho field ID: {FieldId} for SpecialityName", fieldId);
                    }
                    catch (Exception ex)
                    {
                        // Check if it's an OAuth scope error
                        if (ex.Message.Contains("OAUTH_SCOPE_MISMATCH") || ex.Message.Contains("ZohoCRM.settings.fields.READ"))
                        {
                            _logger.LogWarning("Cannot push subspecialties to Zoho: Missing required OAuth scopes (ZohoCRM.settings.fields.READ and ZohoCRM.settings.fields.UPDATE). " +
                                              "To enable this feature, update your Zoho OAuth scopes at https://api-console.zoho.com/ and re-authorize. " +
                                              "Subspecialty names to add manually in Zoho: {Names}",
                                              string.Join(", ", distinctNames.Take(10)) + (distinctNames.Count > 10 ? $" ... and {distinctNames.Count - 10} more" : ""));
                            return false;
                        }
                        throw;
                    }

                    // 3?? ??? ????? ??????? ?? Zoho (????? ???? ???????)
                    var existingValues = await GetExistingPickListValuesAsync(fieldId);

                    // 4?? ????? ????? ??????? ???
                    var newPickListValues = distinctNames
                        .Where(n => !existingValues.Contains(n, StringComparer.OrdinalIgnoreCase))
                        .Select(n => new
                        {
                            display_value = n,
                            actual_value = n
                        })
                        .ToList();

                    if (!newPickListValues.Any())
                    {
                        _logger.LogInformation("No new Subspecialties to push to Zoho.");
                        return true;
                    }

                    // 5?? Payload ?????? ?Zoho - fields ??? ?? ???? array ?? ????????
                    var fieldObject = new
                    {
                        id = fieldId,
                        pick_list_values = newPickListValues
                    };

                    var payload = new
                    {
                        fields = new[] { fieldObject }
                    };

                    // Zoho ????? module parameter ?? ??? URL
                    var url = $"https://www.zohoapis.com/crm/v2/settings/fields/{fieldId}?module=CustomModule22";

                    using var client = await GetAuthenticatedHttpClientAsync();

                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json"));

                    var content = new StringContent(
                        JsonSerializer.Serialize(payload),
                        Encoding.UTF8,
                        "application/json");

                    _logger.LogInformation(
                        "Zoho request: PATCH {Url}", url);

                    // ??????? PATCH ?????? picklist values ?? Zoho
                    var response = await client.PatchAsync(url, content);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError(
                            "Zoho picklist update failed. Status: {Status}, Body: {Body}",
                            response.StatusCode,
                            responseContent);

                        return false;
                    }

                    _logger.LogInformation(
                        "Successfully pushed {Count} new Subspecialties to Zoho picklist",
                        newPickListValues.Count);

                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error pushing subspecialties to Zoho CRM");
                    return false;
                }
            }



            // Method to get the existing picklist values from Zoho (Optional for deduplication)
            private async Task<List<string>> GetExistingPickListValuesAsync(string fieldId)
            {
                try
                {
                    // Zoho ????? module parameter ?? ??? URL
                    var url = $"https://www.zohoapis.com/crm/v2/settings/fields/{fieldId}?module=CustomModule22";
                    using var client = await GetAuthenticatedHttpClientAsync();

                    _logger.LogInformation("Fetching existing picklist values from Zoho for field: {FieldId}", fieldId);

                    var response = await client.GetAsync(url);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        // Check for OAuth scope error
                        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && responseContent.Contains("OAUTH_SCOPE_MISMATCH"))
                        {
                            _logger.LogError(
                                "OAuth scope error: Cannot access Zoho field settings. Status: {Status}, Body: {Body}",
                                response.StatusCode,
                                responseContent);
                            throw new Exception("Missing required OAuth scope 'ZohoCRM.settings.fields.READ'. Please update your Zoho API scopes.");
                        }

                        _logger.LogError(
                            "Failed to retrieve existing picklist values. Status: {Status}, Body: {Body}",
                            response.StatusCode,
                            responseContent);
                        return new List<string>();
                    }

                    // Parse the Zoho response to extract existing picklist values
                    _logger.LogDebug("Zoho picklist response: {Response}", responseContent.Length > 500 ? responseContent.Substring(0, 500) + "..." : responseContent);

                    using var doc = JsonDocument.Parse(responseContent);
                    var values = new List<string>();

                    if (doc.RootElement.TryGetProperty("fields", out var fieldsArray) && fieldsArray.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var field in fieldsArray.EnumerateArray())
                        {
                            if (field.TryGetProperty("pick_list_values", out var pickListValues) && pickListValues.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var item in pickListValues.EnumerateArray())
                                {
                                    // Try both "display_value" and "actual_value"
                                    if (item.TryGetProperty("display_value", out var displayValue) && displayValue.ValueKind == JsonValueKind.String)
                                    {
                                        var val = displayValue.GetString();
                                        if (!string.IsNullOrWhiteSpace(val))
                                            values.Add(val);
                                    }
                                    else if (item.TryGetProperty("actual_value", out var actualValue) && actualValue.ValueKind == JsonValueKind.String)
                                    {
                                        var val = actualValue.GetString();
                                        if (!string.IsNullOrWhiteSpace(val))
                                            values.Add(val);
                                    }
                                }
                            }
                        }
                    }

                    _logger.LogInformation("Found {Count} existing picklist values in Zoho", values.Count);

                    return values;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error getting existing picklist values from Zoho for field: {FieldId}", fieldId);
                    throw;
                }
            }

            // Response model for Zoho API (assuming response format)
            public class ZohoPicklistResponse
            {
                public List<PicklistValue> PickListValues { get; set; }
            }

            public class PicklistValue
            {
                public string actual_value { get; set; }
            }





            // ===================== Helpers (mapping/status) =====================

            private string GetDoctorStage(int profileStatus) =>
                profileStatus switch
                {
                    (int)DoctorStatus.Approve => "Approved/الموافقة",
                    (int)DoctorStatus.Reject => "Rejected/مرفوض",
                    (int)DoctorStatus.Inactive => "In Active/غير مفعل",
                    (int)DoctorStatus.InReview => "In Review/في المراجعة",
                    _ => "-None-"
                };

            /// <summary>
            /// Validate and sanitize email for Zoho API
            /// Returns null if email is empty or invalid
            /// </summary>
            private string SanitizeEmail(string email)
            {
                if (string.IsNullOrWhiteSpace(email))
                    return null;

                email = email.Trim();

                // Basic length/symbol sanity
                if (!email.Contains("@") || email.Length < 5 || email.Length > 254)
                    return null;

                // Strict pattern: alphanumerics first/last, dot not at edges, no double dots, domain with TLD
                const string pattern = "^[A-Za-z0-9](?:[A-Za-z0-9._%+-]{0,62}[A-Za-z0-9])?@" +
                                       "[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?(?:\\.[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?)+$";

                if (!System.Text.RegularExpressions.Regex.IsMatch(email, pattern))
                {
                    _logger.LogWarning("Invalid email format (regex): {Email}", email);
                    return null;
                }

                try
                {
                    // MailAddress still normalizes and validates some edge cases
                    var addr = new System.Net.Mail.MailAddress(email);
                    return addr.Address;
                }
                catch
                {
                    _logger.LogWarning("Invalid email format (MailAddress): {Email}", email);
                    return null;
                }
            }

            /// <summary>
            /// Validate and sanitize website URL for Zoho API.
            /// Returns null when website is empty or invalid.
            /// </summary>
            private string SanitizeWebsite(string website)
            {
                if (string.IsNullOrWhiteSpace(website))
                    return null;

                var value = website.Trim();

                // Accept common user input like "example.com" by prepending https.
                if (!value.Contains("://"))
                    value = "https://" + value;

                if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
                {
                    _logger.LogWarning("Invalid website format: {Website}", website);
                    return null;
                }

                if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                {
                    _logger.LogWarning("Invalid website scheme: {Website}", website);
                    return null;
                }

                if (string.IsNullOrWhiteSpace(uri.Host) || !uri.Host.Contains('.'))
                {
                    _logger.LogWarning("Invalid website host: {Website}", website);
                    return null;
                }

                return uri.ToString();
            }

            /// <summary>
            /// Truncate string to maximum length for Zoho fields
            /// Returns null if input is null or empty
            /// </summary>
            private string TruncateString(string input, int maxLength)
            {
                if (string.IsNullOrWhiteSpace(input))
                    return string.Empty;

                if (input.Length <= maxLength)
                    return input;

                _logger.LogWarning("Truncating field value from {Original} to {Max} characters", input.Length, maxLength);
                return input.Substring(0, maxLength);
            }

            private string GetSalutation(int genderId) =>
                genderId == 1 ? "Mr." : genderId == 2 ? "Ms." : "Dr.";

            // ===================== Zoho Response Models =====================
            public class ZohoApiResponse<T>
            {
                [JsonPropertyName("data")]
                public List<T> Data { get; set; }

                [JsonPropertyName("info")]
                public ZohoInfo Info { get; set; }
            }

            public class ZohoInfo
            {
                [JsonPropertyName("more_records")]
                public bool MoreRecords { get; set; }

                [JsonPropertyName("next_page_token")]
                public string NextPageToken { get; set; }
            }

            public class ZohoDeleteResponse
            {
                [JsonPropertyName("data")]
                public List<ZohoDeleteStatus> Data { get; set; }
            }

            public class ZohoDeleteStatus
            {
                [JsonPropertyName("code")]
                public string Code { get; set; }

                [JsonPropertyName("status")]
                public string Status { get; set; }

                [JsonPropertyName("message")]
                public string Message { get; set; }
            }

            public class ZohoTokenResponse
            {
                [JsonPropertyName("access_token")]
                public string AccessToken { get; set; }

                [JsonPropertyName("api_domain")]
                public string ApiDomain { get; set; }

                [JsonPropertyName("token_type")]
                public string TokenType { get; set; }

                [JsonPropertyName("expires_in")]
                public int ExpiresIn { get; set; }
            }

            // ===================== Import Users/Doctors =====================
            public async Task<int> ImportUsersFromZohoAsync()
            {
                _logger.LogInformation("Zoho import (bootstrap/upsert) started...");

                var CustomModule22 = await GetDoctorsFromZohoAsync();
                int upserts = 0, skipped = 0, processed = 0;

                foreach (var c in CustomModule22)
                {
                    try
                    {
                        var zohoId = c.Id == null ? null : c.Id.Trim();
                        var phone = NormalizePhone(FirstNonEmpty(c.PhoneNumber, c.Mobile, c.Phone));
                        var email = string.IsNullOrWhiteSpace(c.Email) ? null : c.Email.Trim();

                        // (1) ???? ???? ZohoId ?????
                        Doctor doctor = null;
                        if (!string.IsNullOrWhiteSpace(zohoId))
                            doctor = await _doctorRepository.GetAsync(d => d.ZohoId == zohoId);

                        SalamTech.Core.Entities.User user = null;

                        if (doctor != null)
                        {
                            // ??? ????? ?????
                            user = await _userRepository.GetByIdAsync(doctor.UserId);
                        }
                        else
                        {
                            // (2) fallback: Email ?? Phone
                            if (!string.IsNullOrWhiteSpace(email))
                                user = await _userRepository.GetAsync(u => u.Email == email && !u.Inactive);

                            if (user == null && !string.IsNullOrWhiteSpace(phone))
                                user = await _userRepository.GetAsync(u => u.Phone == phone && !u.Inactive);

                            // (2.5) ?? ???? User ?????? ???? ???? Doctor ????? ???? ZohoId
                            Doctor probableDoctor = null;

                            if (user == null)
                            {
                                // 2.5.1 NationalId / License / Syndicate
                                var natIdZoho = FirstNonEmpty(c.NationalId2, c.NationalId);
                                if (!string.IsNullOrWhiteSpace(natIdZoho))
                                    probableDoctor = await _doctorRepository.GetAsync(d => d.NationalId == natIdZoho && (d.ZohoId == null || d.ZohoId == ""));

                                if (probableDoctor == null && !string.IsNullOrWhiteSpace(c.LicenseNumber))
                                    probableDoctor = await _doctorRepository.GetAsync(d => d.LicenseNumber == c.LicenseNumber && (d.ZohoId == null || d.ZohoId == ""));

                                if (probableDoctor == null && !string.IsNullOrWhiteSpace(c.SyndicateId))
                                    probableDoctor = await _doctorRepository.GetAsync(d => d.SyndicateId == c.SyndicateId && (d.ZohoId == null || d.ZohoId == ""));

                                // 2.5.2 FullName + Birthday (?? ??????)
                                if (probableDoctor == null)
                                {
                                    var fullName = FirstNonEmpty(c.FullName, c.FullNameAlt, c.DoctorName);
                                    var birthday = c.BirthDay ?? c.Birthday;
                                    if (!string.IsNullOrWhiteSpace(fullName) && birthday.HasValue)
                                    {
                                        var norm = fullName.Replace(' ', '*'); // ??? ????? ??????? ????
                                        probableDoctor = await _doctorRepository.GetAsync(d =>
                                            d.FullName == norm && d.Birthday == birthday && (d.ZohoId == null || d.ZohoId == ""));
                                    }
                                }

                                // 2.5.3 (???????) ??? ??? ????? ??? User.Email/Phone
                                if (probableDoctor == null && !string.IsNullOrWhiteSpace(email))
                                    probableDoctor = await _doctorRepository.GetAsync(d => d.User.Email == email && !d.User.Inactive && (d.ZohoId == null || d.ZohoId == ""));

                                if (probableDoctor == null && !string.IsNullOrWhiteSpace(phone))
                                    probableDoctor = await _doctorRepository.GetAsync(d => d.User.Phone == phone && !d.User.Inactive && (d.ZohoId == null || d.ZohoId == ""));

                                if (probableDoctor != null)
                                {
                                    // ???? ZohoId ???????? ???????? ????? ?????? ?????? ???????
                                    if (string.IsNullOrWhiteSpace(probableDoctor.ZohoId) && !string.IsNullOrWhiteSpace(zohoId))
                                        probableDoctor.ZohoId = zohoId;

                                    var existingUser = await _userRepository.GetByIdAsync(probableDoctor.UserId);
                                    if (existingUser != null)
                                    {
                                        if (!string.IsNullOrWhiteSpace(phone) && existingUser.Phone != phone)
                                            existingUser.Phone = phone;

                                        if (!string.IsNullOrWhiteSpace(email))
                                        {
                                            bool emailDifferent = string.IsNullOrWhiteSpace(existingUser.Email) ||
                                                                  !string.Equals(existingUser.Email, email, StringComparison.OrdinalIgnoreCase);
                                            if (emailDifferent)
                                            {
                                                var emailOwner = await _userRepository.GetAsync(u => u.Email == email && !u.Inactive && u.Id != existingUser.Id);
                                                if (emailOwner == null)
                                                    existingUser.Email = email;
                                            }
                                        }
                                    }

                                    doctor = probableDoctor;
                                    user = existingUser;
                                }
                            }

                            // (3) ??? ???? User/Doctor ??????? ? ??????
                            if (user == null && doctor == null)
                            {
                                // ?????? ????
                                var pwd = string.IsNullOrWhiteSpace(c.Password) ? GenerateTempPassword(8) : c.Password;
                                var name = FirstNonEmpty(c.DoctorName, c.FullName, c.FullNameAlt, ($"{c.FirstName} {c.LastName}").Trim());

                                var createResp = await _userBLL.Create(new DTO.CreateUserDto
                                {
                                    Phone = phone,
                                    Email = email,
                                    Name = string.IsNullOrWhiteSpace(name) ? (phone ?? email ?? "User") : name,
                                    Password = "123456",
                                    UserTypeId = 2
                                }, true);

                                if (createResp == null || !createResp.Success || createResp.Data == null)
                                {
                                    skipped++;
                                    continue;
                                }

                                var createdUser = await _userRepository.GetByIdAsync(createResp.Data.Id);
                                if (createdUser == null)
                                {
                                    _logger.LogWarning("Created user not found in repository. Id={Id}", createResp.Data.Id);
                                    skipped++;
                                    continue;
                                }
                                user = createdUser;

                                int mappedGender = MapGenderId(FirstNonEmpty(c.GenderNameAlt, c.GenderName));
                                if (mappedGender <= 0) mappedGender = 1;

                                doctor = new Doctor
                                {
                                    UserId = user.Id,
                                    Code = Guid.NewGuid().ToString(),
                                    FullName = FirstNonEmpty(c.FullName, c.FullNameAlt, name)?.Replace(' ', '*'),
                                    FullNameAr = FirstNonEmpty(c.FullNameAr, c.FullNameArAlt)?.Replace(' ', '*'),
                                    GenderId = mappedGender,
                                    Birthday = c.BirthDay ?? c.Birthday,
                                    SpecialistId = await ResolveSpecialistIdAsync(FirstNonEmpty(c.SpecialityName, c.SpecializationName)),
                                    SeniorityLevelId = await ResolveSeniorityLevelIdAsync(c.SeniorityLevel),
                                    NationalityId = (c.NationalityId > 0 ? c.NationalityId : 1),
                                    NationalId = FirstNonEmpty(c.NationalId2, c.NationalId),
                                    SyndicateId = FirstNonEmpty(c.SyndicateId2, c.SyndicateId),
                                    LicenseNumber = c.LicenseNumber,
                                    StatusId = 1,
                                    ProfileStatus = 4,
                                    CreatedDate = DateTime.UtcNow,
                                    ZohoId = zohoId,
                                    IsZohoDeleted = false
                                };
                                if (string.IsNullOrWhiteSpace(doctor.Image) && !string.IsNullOrWhiteSpace(c.Id))
                                {
                                    try
                                    {
                                        var (fieldsAttachmentId, fileId, downloadUrl) = ExtractZohoImageIds(c.Image);
                                        string savedPath = null;

                                        if (!string.IsNullOrWhiteSpace(downloadUrl))
                                        {
                                            savedPath = await DownloadAndSaveDocumentFromUrlAsync(downloadUrl);
                                        }
                                        else if (!string.IsNullOrWhiteSpace(fieldsAttachmentId))
                                        {
                                            savedPath = await DownloadAndSaveFieldAttachmentAsync(c.Id, fieldsAttachmentId);
                                        }
                                        else if (!string.IsNullOrWhiteSpace(fileId))
                                        {
                                            savedPath = await DownloadAndSaveFileByFileIdAsync(fileId);
                                        }

                                        if (!string.IsNullOrWhiteSpace(savedPath))
                                            doctor.Image = savedPath;
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogWarning(ex, "Failed to download File Upload (Image) for Contact {ContactId}", c.Id);
                                    }
                                }

                                // ====== 2) Attachments tab ======
                                if (string.IsNullOrWhiteSpace(doctor.Image) && !string.IsNullOrWhiteSpace(c.Id))
                                {
                                    try
                                    {
                                        var attachmentId = await GetFirstAttachmentIdAsync(c.Id);
                                        if (!string.IsNullOrWhiteSpace(attachmentId))
                                        {
                                            var savedPath = await DownloadAndSaveAttachmentAsync(c.Id, attachmentId);
                                            if (!string.IsNullOrWhiteSpace(savedPath))
                                                doctor.Image = savedPath;
                                        }
                                    }
                                    catch (Exception attEx)
                                    {
                                        _logger.LogWarning(attEx, "Failed to fetch/save attachment image for Zoho Contact {ContactId}", c.Id);
                                    }
                                }

                                // ====== 3) Photo endpoint ======
                                if (string.IsNullOrWhiteSpace(doctor.Image) && !string.IsNullOrWhiteSpace(c.Id))
                                {
                                    try
                                    {
                                        var savedPath = await DownloadContactPhotoAsync(c.Id);
                                        if (!string.IsNullOrWhiteSpace(savedPath))
                                            doctor.Image = savedPath;
                                    }
                                    catch (Exception photoEx)
                                    {
                                        _logger.LogWarning(photoEx, "Failed to download contact photo for Zoho Contact {ContactId}", c.Id);
                                    }
                                }

                                // ====== 4) Legacy URL in Image field (rare) ======
                                if (string.IsNullOrWhiteSpace(doctor.Image) && c.Image is string imgUrl2 && LooksLikeHttpUrl(imgUrl2))
                                {
                                    try
                                    {
                                        var savedPath = await DownloadAndSaveProfileImageAsync(imgUrl2);
                                        if (!string.IsNullOrWhiteSpace(savedPath))
                                            doctor.Image = savedPath;
                                    }
                                    catch (Exception imgEx)
                                    {
                                        _logger.LogWarning(imgEx, "Failed to download/save doctor image from Zoho for phone {Phone}", phone);
                                    }
                                }

                                if (string.IsNullOrWhiteSpace(doctor.Image))
                                    doctor.Image = await GetOrCreateDefaultProfileImageAsync();

                                await _doctorRepository.AddAsync(doctor);
                            }
                            else if (user != null && doctor == null)
                            {
                                // ???? User ???? ? ???? Doctor ?????
                                doctor = new Doctor
                                {
                                    UserId = user.Id,
                                    Code = Guid.NewGuid().ToString(),
                                    StatusId = 1,
                                    ProfileStatus = 4,
                                    CreatedDate = DateTime.UtcNow
                                };
                                // Ensure Image is never NULL to satisfy DB constraint
                                if (string.IsNullOrWhiteSpace(doctor.Image))
                                    doctor.Image = await GetOrCreateDefaultProfileImageAsync();

                                await _doctorRepository.AddAsync(doctor);

                                // ???? ZohoId ???? ?? ?????
                                if (!string.IsNullOrWhiteSpace(zohoId))
                                    doctor.ZohoId = zohoId;
                            }
                        }

                        // safeguard
                        if (doctor == null)
                        {
                            _logger.LogWarning("Doctor is null after processing Zoho contact {ZohoId}", zohoId);
                            skipped++;
                            continue;
                        }

                        // (4) ??????? User
                        if (!string.IsNullOrWhiteSpace(phone) && user != null && user.Phone != phone)
                            user.Phone = phone;

                        if (!string.IsNullOrWhiteSpace(email) && user != null)
                        {
                            bool emailDifferent = string.IsNullOrWhiteSpace(user.Email) ||
                                                  !string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase);
                            if (emailDifferent)
                            {
                                var emailOwner = await _userRepository.GetAsync(u => u.Email == email && !u.Inactive && u.Id != user.Id);
                                if (emailOwner == null)
                                    user.Email = email;
                            }
                        }

                        var nameCandidate = FirstNonEmpty(c.DoctorName, c.FullName, c.FullNameAlt, ($"{c.FirstName} {c.LastName}").Trim());
                        if (!string.IsNullOrWhiteSpace(nameCandidate) && user != null && user.Name != nameCandidate)
                            user.Name = nameCandidate;

                        // (5) ??????? Doctor
                        var fullNameUpd = FirstNonEmpty(c.FullName, c.FullNameAlt, nameCandidate);
                        if (!string.IsNullOrWhiteSpace(fullNameUpd))
                            doctor.FullName = fullNameUpd.Replace(' ', '*');

                        var fullNameArUpd = FirstNonEmpty(c.FullNameAr, c.FullNameArAlt);
                        if (!string.IsNullOrWhiteSpace(fullNameArUpd))
                            doctor.FullNameAr = fullNameArUpd.Replace(' ', '*');

                        int mappedGender2 = MapGenderId(FirstNonEmpty(c.GenderNameAlt, c.GenderName));
                        if (mappedGender2 > 0) doctor.GenderId = mappedGender2;

                        var seniorityId = await ResolveSeniorityLevelIdAsync(c.SeniorityLevel);
                        if (seniorityId.HasValue) doctor.SeniorityLevelId = seniorityId.Value;

                        var specialistId = await ResolveSpecialistIdAsync(FirstNonEmpty(c.SpecialityName, c.SpecializationName));
                        if (specialistId.HasValue) doctor.SpecialistId = specialistId.Value;

                        var natIdFinal = FirstNonEmpty(c.NationalId2, c.NationalId);
                        if (!string.IsNullOrWhiteSpace(natIdFinal)) doctor.NationalId = natIdFinal;

                        var syndIdFinal = FirstNonEmpty(c.SyndicateId2, c.SyndicateId);
                        if (!string.IsNullOrWhiteSpace(syndIdFinal)) doctor.SyndicateId = syndIdFinal;

                        if (!string.IsNullOrWhiteSpace(c.LicenseNumber)) doctor.LicenseNumber = c.LicenseNumber;

                        if (!string.IsNullOrWhiteSpace(zohoId)) doctor.ZohoId = zohoId;

                        doctor.IsZohoDeleted = false;
                        doctor.ZohoLastModifiedUtc = DateTime.UtcNow;

                        // ??????? ??? ???? ?? ????? ??? (????? ??????)
                        if (string.IsNullOrWhiteSpace(doctor.Image) && !string.IsNullOrWhiteSpace(c.Id))
                        {
                            try
                            {
                                var (fieldsAttachmentId, fileId, downloadUrl) = ExtractZohoImageIds(c.Image);
                                string savedPath = null;

                                if (!string.IsNullOrWhiteSpace(downloadUrl))
                                {
                                    savedPath = await DownloadAndSaveDocumentFromUrlAsync(downloadUrl);
                                }
                                else if (!string.IsNullOrWhiteSpace(fieldsAttachmentId))
                                {
                                    savedPath = await DownloadAndSaveFieldAttachmentAsync(c.Id, fieldsAttachmentId);
                                }
                                else if (!string.IsNullOrWhiteSpace(fileId))
                                {
                                    savedPath = await DownloadAndSaveFileByFileIdAsync(fileId);
                                }

                                if (!string.IsNullOrWhiteSpace(savedPath))
                                    doctor.Image = savedPath;
                            }
                            catch (Exception ex)
                            {
                                _logger.LogWarning(ex, "Failed to download File Upload (Image) for Contact {ContactId}", c.Id);
                            }
                        }

                        // ====== 2) Attachments tab ======
                        if (string.IsNullOrWhiteSpace(doctor.Image) && !string.IsNullOrWhiteSpace(c.Id))
                        {
                            try
                            {
                                var attachmentId = await GetFirstAttachmentIdAsync(c.Id);
                                if (!string.IsNullOrWhiteSpace(attachmentId))
                                {
                                    var savedPath = await DownloadAndSaveAttachmentAsync(c.Id, attachmentId);
                                    if (!string.IsNullOrWhiteSpace(savedPath))
                                        doctor.Image = savedPath;
                                }
                            }
                            catch (Exception attEx)
                            {
                                _logger.LogWarning(attEx, "Failed to fetch/save attachment image for Zoho Contact {ContactId}", c.Id);
                            }
                        }

                        // ====== 3) Photo endpoint ======
                        if (string.IsNullOrWhiteSpace(doctor.Image) && !string.IsNullOrWhiteSpace(c.Id))
                        {
                            try
                            {
                                var savedPath = await DownloadContactPhotoAsync(c.Id);
                                if (!string.IsNullOrWhiteSpace(savedPath))
                                    doctor.Image = savedPath;
                            }
                            catch (Exception photoEx)
                            {
                                _logger.LogWarning(photoEx, "Failed to download contact photo for Zoho Contact {ContactId}", c.Id);
                            }
                        }

                        // ====== 4) Legacy URL in Image field (rare) ======
                        if (string.IsNullOrWhiteSpace(doctor.Image) && c.Image is string imgUrl3 && LooksLikeHttpUrl(imgUrl3))
                        {
                            try
                            {
                                var savedPath = await DownloadAndSaveProfileImageAsync(imgUrl3);
                                if (!string.IsNullOrWhiteSpace(savedPath))
                                    doctor.Image = savedPath;
                            }
                            catch (Exception imgEx)
                            {
                                _logger.LogWarning(imgEx, "Failed to download/save doctor image from Zoho for phone {Phone}", phone);
                            }
                        }

                        if (string.IsNullOrWhiteSpace(doctor.Image))
                            doctor.Image = await GetOrCreateDefaultProfileImageAsync();

                        // === NEW: ????? ???? ????????? ?? ?? ???? (Forced refresh ?????? ?? Zoho)
                        var newProfile = await TryDownloadBestProfileImageAsync(c);
                        if (!string.IsNullOrWhiteSpace(newProfile))
                        {
                            try
                            {
                                var oldPhysical = GetPhysicalPathFromDbUrl(doctor.Image, Path.Combine("Images", "Doctor", "Profile"));
                                if (!string.IsNullOrWhiteSpace(oldPhysical) && File.Exists(oldPhysical) &&
                                    !string.Equals(doctor.Image, newProfile, StringComparison.OrdinalIgnoreCase))
                                {
                                    File.Delete(oldPhysical);
                                }
                            }
                            catch { /* ignore */ }
                            doctor.Image = newProfile;
                        }

                        // === NEW: Upsert ??? ??????? DoctorDocument ?? ?? ????
                        await SaveDoctorDocumentsFromZohoAsync(doctor, c);

                        processed++;
                        unitOfWork.Commit();

                        upserts++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Skipped a contact due to error");
                        skipped++;
                    }
                }

                // ????? ?????
                unitOfWork.Commit();

                _logger.LogInformation("Zoho import finished. Upserts={Upserts}, Skipped={Skipped}", upserts, skipped);
                return upserts;
            }

            private string NormalizePhone(string input)
            {
                if (string.IsNullOrWhiteSpace(input)) return null;
                var digits = new string(input.Where(char.IsDigit).ToArray());

                // Normalize Egyptian numbers: strip country code and ensure 11 digits starting with 0
                if (digits.StartsWith("0020") && digits.Length == 13)
                    digits = digits.Substring(3); // drop 002, becomes 10 digits
                else if (digits.StartsWith("20") && digits.Length == 12)
                    digits = digits.Substring(2); // drop 20, becomes 10 digits

                // If 10 digits and starts with 1, add leading 0
                if (digits.Length == 10 && digits.StartsWith("1"))
                    digits = "0" + digits;

                // If 10 digits and starts with 0, it's missing a digit - assume it should be 01X instead of 0X
                // Example: 0121235999 should be 01121235999
                if (digits.Length == 10 && digits.StartsWith("0") && !digits.StartsWith("01"))
                {
                    // Insert '1' after the leading '0'
                    digits = "01" + digits.Substring(1);
                }

                return digits;
            }

            private string GenerateTempPassword(int length = 8)
            {
                const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789@#";
                var rnd = new Random();
                return new string(Enumerable.Repeat(chars, length).Select(s => s[rnd.Next(s.Length)]).ToArray());
            }

            private int MapGenderId(string genderName)
            {
                if (string.IsNullOrWhiteSpace(genderName)) return 0;
                var g = ExtractEnglishPart(genderName).Trim().ToLowerInvariant();
                if (g == "male") return 1;
                if (g == "female") return 2;
                return 0;
            }

            private int MapDoctorStageToStatusId(string doctorStage)
            {
                return TryMapDoctorStageToStatusId(doctorStage) ?? 1;
            }

            private int? TryMapDoctorStageToStatusId(string doctorStage)
            {
                if (string.IsNullOrWhiteSpace(doctorStage)) return null;

                var stage = ExtractEnglishPart(doctorStage).Trim().ToLowerInvariant();
                return stage switch
                {
                    "approved" => 1,
                    "approve" => 1,
                    "rejected" => 2,
                    "reject" => 2,
                    "in active" => 3,
                    "inactive" => 3,
                    "in review" => 4,
                    "in_review" => 4,
                    "none" => null,
                    "-none-" => null,
                    _ => null
                };
            }

            private async Task<int?> ResolveSeniorityLevelIdAsync(string seniorityName)
            {
                if (string.IsNullOrWhiteSpace(seniorityName)) return null;
                var englishName = ExtractEnglishPart(seniorityName);
                var normalizedEnglishName = englishName.Trim().ToLower();
                var entity = _seniorityLevelRepository
                    .Where(s => !s.Inactive && s.Name != null && s.Name.ToLower() == normalizedEnglishName)
                    .FirstOrDefault();
                return entity?.Id;
            }

            private async Task<int?> ResolveSpecialistIdAsync(string specialistName)
            {
                if (string.IsNullOrWhiteSpace(specialistName)) return null;
                var englishName = ExtractEnglishPart(specialistName);
                var normalizedEnglishName = englishName.Trim().ToLower();
                var entity = _specialistRepository
                    .Where(s => !s.Inactive && s.Name != null && s.Name.ToLower() == normalizedEnglishName)
                    .FirstOrDefault();
                return entity?.Id;
            }

            private string FirstNonEmpty(params object[] values)
            {
                if (values == null) return null;
                foreach (var v in values)
                {
                    var str = v?.ToString();
                    if (!string.IsNullOrWhiteSpace(str)) return str;
                }
                return null;
            }

            private string BuildBilingualValue(string name, string nameAr)
            {
                var englishName = name?.Trim();
                var arabicName = nameAr?.Trim();

                if (string.IsNullOrWhiteSpace(englishName))
                    return string.IsNullOrWhiteSpace(arabicName) ? null : arabicName;

                if (string.IsNullOrWhiteSpace(arabicName))
                    return englishName;

                return $"{englishName}/{arabicName}";
            }

            private static int? ParseNullableInt(object value)
            {
                if (value == null)
                    return null;

                if (value is int intValue)
                    return intValue;

                if (value is long longValue)
                    return longValue >= int.MinValue && longValue <= int.MaxValue ? (int)longValue : (int?)null;

                if (value is JsonElement element)
                {
                    if (element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out var elementInt))
                        return elementInt;

                    if (element.ValueKind == JsonValueKind.String)
                    {
                        var strValue = element.GetString();
                        return int.TryParse(strValue?.Trim(), out var parsedFromString) ? parsedFromString : (int?)null;
                    }

                    return null;
                }

                var asString = value.ToString();
                return int.TryParse(asString?.Trim(), out var output) ? output : (int?)null;
            }

            private static string NormalizeCertificateCode(string code)
            {
                if (string.IsNullOrWhiteSpace(code))
                    return null;

                return code.Trim();
            }

            private static string GenerateDoctorCertificateCode()
            {
                return "CERT-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();
            }

            private async Task<(string NationalId, string ZohoDoctorId, string Code)> ResolveNationalIdFromClinicLookupAsync(object doctorLookup)
            {
                string nationalId = null;
                string zohoDoctorId = null;
                string code = null;

                if (doctorLookup is JsonElement element)
                {
                    nationalId = FirstNonEmpty(
                        TryReadJsonStringProperty(element, "National_ID2"),
                        TryReadJsonStringProperty(element, "National_ID"),
                        TryReadJsonStringProperty(element, "Doctor.National_ID2"),
                        TryReadJsonStringProperty(element, "Doctor.National_ID"));

                    zohoDoctorId = FirstNonEmpty(
                        TryReadJsonStringProperty(element, "id"),
                        TryReadJsonStringProperty(element, "Doctor_Name.id"),
                        TryReadJsonStringProperty(element, "Doctor_Nme.id"));

                    code = FirstNonEmpty(
                        TryReadJsonStringProperty(element, "Code"),
                        TryReadJsonStringProperty(element, "Doctor.Code"));
                }
                else
                {
                    var asString = doctorLookup?.ToString();
                    if (!string.IsNullOrWhiteSpace(asString))
                    {
                        nationalId = asString.Trim();
                    }
                }

                // If we already have enough from the inline lookup, skip the extra API call
                if (!string.IsNullOrWhiteSpace(zohoDoctorId) &&
                    (string.IsNullOrWhiteSpace(nationalId) || string.IsNullOrWhiteSpace(code)))
                {
                    // Fetch the full doctor record to fill in missing Code / NationalId
                    var (fetchedCode, fetchedNatId) = await GetDoctorCodeAndNationalIdFromZohoAsync(zohoDoctorId.Trim());
                    if (string.IsNullOrWhiteSpace(code)) code = fetchedCode;
                    if (string.IsNullOrWhiteSpace(nationalId)) nationalId = fetchedNatId;
                }

                return (nationalId?.Trim(), zohoDoctorId?.Trim(), code?.Trim());
            }

            private async Task<int?> ResolveCityIdFromLookupAsync(object cityLookup)
            {
                var cityName = FirstNonEmpty(ConvertZohoValueToString(cityLookup));
                if (string.IsNullOrWhiteSpace(cityName))
                    return null;

                var allCities = await _cityRepository.GetAll().ToListAsync();
                var city = allCities.FirstOrDefault(c =>
                    !c.Inactive &&
                    (string.Equals(c.Name, cityName, StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(c.NameAr, cityName, StringComparison.OrdinalIgnoreCase)));

                return city?.Id;
            }

            private async Task<int?> ResolveAreaIdFromLookupAsync(object areaLookup, int? cityId)
            {
                var areaName = FirstNonEmpty(ConvertZohoValueToString(areaLookup));
                if (string.IsNullOrWhiteSpace(areaName))
                    return null;

                var allAreas = await _areaRepository.GetAll().ToListAsync();
                var area = allAreas.FirstOrDefault(a =>
                    !a.Inactive &&
                    (!cityId.HasValue || a.CityId == cityId.Value) &&
                    (string.Equals(a.Name, areaName, StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(a.NameAr, areaName, StringComparison.OrdinalIgnoreCase)));

                return area?.Id;
            }

            private async Task<List<int>> ResolveFeatureIdsAsync(object featureValue)
            {
                var names = ExtractStringListFromZohoValue(featureValue)
                    .Select(ExtractNameBeforeSlash)
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (!names.Any())
                    return new List<int>();

                var allFeatures = await _featuresRepository.GetAll().ToListAsync();
                return allFeatures
                    .Where(f => names.Any(name =>
                        string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(f.NameAr, name, StringComparison.OrdinalIgnoreCase)))
                    .Select(f => f.Id)
                    .Distinct()
                    .ToList();
            }

            private async Task<List<int>> ResolveServiceIdsAsync(object serviceValue)
            {
                var names = ExtractStringListFromZohoValue(serviceValue)
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (!names.Any())
                    return new List<int>();

                var allServices = await _serviceRepository.GetAll().ToListAsync();
                return allServices
                    .Where(s => names.Any(name =>
                        string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(s.NameAr, name, StringComparison.OrdinalIgnoreCase)))
                    .Select(s => s.Id)
                    .Distinct()
                    .ToList();
            }

            private async Task<List<string>> ResolveInsuranceCompanyIdsAsync(object insuranceValue)
            {
                var names = ExtractStringListFromZohoValue(insuranceValue)
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (!names.Any())
                    return new List<string>();

                var allInsuranceCompanies = await _insuranceCompaniesRepository.GetAll().ToListAsync();
                return allInsuranceCompanies
                    .Where(i => names.Any(name =>
                        string.Equals(i.Name, name, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(i.NameAr, name, StringComparison.OrdinalIgnoreCase)))
                    .Select(i => i.ID)
                    .Where(id => !string.IsNullOrWhiteSpace(id))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }

            private static string ConvertZohoValueToString(object value)
            {
                if (value == null)
                    return null;

                if (value is JsonElement element)
                {
                    if (element.ValueKind == JsonValueKind.String ||
                        element.ValueKind == JsonValueKind.Number ||
                        element.ValueKind == JsonValueKind.True ||
                        element.ValueKind == JsonValueKind.False)
                    {
                        return element.ToString();
                    }

                    if (element.ValueKind == JsonValueKind.Object)
                    {
                        var name = TryReadJsonStringProperty(element, "name");
                        if (!string.IsNullOrWhiteSpace(name))
                            return name;

                        var nameAlt = TryReadJsonStringProperty(element, "Name");
                        if (!string.IsNullOrWhiteSpace(nameAlt))
                            return nameAlt;

                        return element.ToString();
                    }

                    if (element.ValueKind == JsonValueKind.Array)
                    {
                        return element.ToString();
                    }

                    return null;
                }

                return value.ToString();
            }

            private static List<string> ExtractStringListFromZohoValue(object value)
            {
                var output = new List<string>();
                if (value == null)
                    return output;

                if (value is JsonElement element)
                {
                    if (element.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in element.EnumerateArray())
                        {
                            var str = ConvertZohoValueToString(item);
                            if (!string.IsNullOrWhiteSpace(str))
                                output.Add(str.Trim());
                        }

                        return output;
                    }

                    var single = ConvertZohoValueToString(element);
                    if (!string.IsNullOrWhiteSpace(single))
                        output.Add(single.Trim());

                    return output;
                }

                if (value is IEnumerable<string> stringItems)
                {
                    output.AddRange(stringItems.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()));
                    return output;
                }

                var text = value.ToString();
                if (string.IsNullOrWhiteSpace(text))
                    return output;

                output.Add(text.Trim());
                return output;
            }

            private static string ExtractNameBeforeSlash(string value)
            {
                if (string.IsNullOrWhiteSpace(value))
                    return value;

                var slashIndex = value.IndexOf('/');
                return slashIndex > 0 ? value.Substring(0, slashIndex).Trim() : value.Trim();
            }

            private static int? ExtractFirstInteger(string value)
            {
                if (string.IsNullOrWhiteSpace(value))
                    return null;

                var digits = new string(value.Where(char.IsDigit).ToArray());
                if (string.IsNullOrWhiteSpace(digits))
                    return null;

                return int.TryParse(digits, out var result) ? result : (int?)null;
            }

            private static decimal? ParseNullableDecimal(string value)
            {
                if (string.IsNullOrWhiteSpace(value))
                    return null;

                return decimal.TryParse(value.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var amount)
                    ? amount
                    : (decimal?)null;
            }

            private async Task<string> ResolveNationalIdFromCertificateLookupAsync(object doctorsNameLookup)
            {
                string nationalId = null;
                string zohoDoctorId = null;

                if (doctorsNameLookup is JsonElement element)
                {
                    nationalId = FirstNonEmpty(
                        TryReadJsonStringProperty(element, "National_ID2"),
                        TryReadJsonStringProperty(element, "National_ID"),
                        TryReadJsonStringProperty(element, "Doctor.National_ID2"),
                        TryReadJsonStringProperty(element, "Doctor.National_ID"));

                    zohoDoctorId = FirstNonEmpty(
                        TryReadJsonStringProperty(element, "id"),
                        TryReadJsonStringProperty(element, "Doctor_Name.id"));
                }
                else
                {
                    var asString = doctorsNameLookup?.ToString();
                    if (!string.IsNullOrWhiteSpace(asString))
                    {
                        nationalId = asString.Trim();
                    }
                }

                if (!string.IsNullOrWhiteSpace(nationalId))
                    return nationalId.Trim();

                if (string.IsNullOrWhiteSpace(zohoDoctorId))
                    return null;

                return await GetDoctorNationalIdFromZohoAsync(zohoDoctorId.Trim());
            }

            private async Task<string> GetDoctorNationalIdFromZohoAsync(string zohoDoctorId)
            {
                var (_, natId) = await GetDoctorCodeAndNationalIdFromZohoAsync(zohoDoctorId);
                return natId;
            }

            private async Task<(string Code, string NationalId)> GetDoctorCodeAndNationalIdFromZohoAsync(string zohoDoctorId)
            {
                if (string.IsNullOrWhiteSpace(zohoDoctorId))
                    return (null, null);

                try
                {
                    using var client = await GetAuthenticatedHttpClientAsync();
                    var fields = "Code,National_ID2,National_ID";
                    var url = BuildApiUrl($"{DoctorsEndpoint}/{zohoDoctorId}?fields={fields}");

                    var response = await client.GetAsync(url);
                    if (!response.IsSuccessStatusCode)
                        return (null, null);

                    var responseContent = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseContent);

                    if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array || data.GetArrayLength() == 0)
                        return (null, null);

                    var first = data[0];
                    var code = TryReadJsonStringProperty(first, "Code");
                    var natId = FirstNonEmpty(
                        TryReadJsonStringProperty(first, "National_ID2"),
                        TryReadJsonStringProperty(first, "National_ID"));
                    return (code, natId);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to resolve doctor Code/NationalId from Zoho for doctor id {ZohoDoctorId}", zohoDoctorId);
                    return (null, null);
                }
            }

            private static string TryReadJsonStringProperty(JsonElement element, string propertyName)
            {
                if (string.IsNullOrWhiteSpace(propertyName))
                    return null;

                // First try direct lookup for exact key names like "Doctor.National_ID2".
                if (element.ValueKind == JsonValueKind.Object &&
                    element.TryGetProperty(propertyName, out var directProperty))
                {
                    if (directProperty.ValueKind == JsonValueKind.String)
                        return directProperty.GetString();
                    if (directProperty.ValueKind == JsonValueKind.Number)
                        return directProperty.ToString();
                }

                if (element.ValueKind != JsonValueKind.Object)
                    return null;

                foreach (var property in element.EnumerateObject())
                {
                    if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                    {
                        if (property.Value.ValueKind == JsonValueKind.String)
                            return property.Value.GetString();
                        if (property.Value.ValueKind == JsonValueKind.Number)
                            return property.Value.ToString();
                    }

                    if (property.Value.ValueKind == JsonValueKind.Object)
                    {
                        var nested = TryReadJsonStringProperty(property.Value, propertyName);
                        if (!string.IsNullOrWhiteSpace(nested))
                            return nested;
                    }

                    if (property.Value.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in property.Value.EnumerateArray())
                        {
                            if (item.ValueKind != JsonValueKind.Object)
                                continue;

                            var nested = TryReadJsonStringProperty(item, propertyName);
                            if (!string.IsNullOrWhiteSpace(nested))
                                return nested;
                        }
                    }
                }

                return null;
            }

            private async Task<string> TryDownloadCertificatePhotoAsync(string certificateRecordId, object certificatePhotoField)
            {
                if (certificatePhotoField == null || string.IsNullOrWhiteSpace(certificateRecordId))
                    return null;

                if (certificatePhotoField is ZohoImageUploadDto uploadDto)
                {
                    return await TryDownloadImageUploadAsync(
                        new List<ZohoImageUploadDto> { uploadDto },
                        certificateRecordId,
                        DoctorCertificatesEndpoint);
                }

                if (certificatePhotoField is IEnumerable<ZohoImageUploadDto> uploadEnumerable && certificatePhotoField is not string)
                {
                    var uploadList = uploadEnumerable.Where(i => i != null).ToList();
                    if (uploadList.Any())
                    {
                        return await TryDownloadImageUploadAsync(uploadList, certificateRecordId, DoctorCertificatesEndpoint);
                    }
                }

                if (certificatePhotoField is JsonElement jsonElement)
                {
                    try
                    {
                        if (jsonElement.ValueKind == JsonValueKind.Array)
                        {
                            var uploadList = JsonSerializer.Deserialize<List<ZohoImageUploadDto>>(jsonElement.GetRawText());
                            if (uploadList?.Any() == true)
                            {
                                return await TryDownloadImageUploadAsync(uploadList, certificateRecordId, DoctorCertificatesEndpoint);
                            }
                        }
                        else if (jsonElement.ValueKind == JsonValueKind.Object)
                        {
                            var singleUpload = JsonSerializer.Deserialize<ZohoImageUploadDto>(jsonElement.GetRawText());
                            if (singleUpload != null)
                            {
                                return await TryDownloadImageUploadAsync(
                                    new List<ZohoImageUploadDto> { singleUpload },
                                    certificateRecordId,
                                    DoctorCertificatesEndpoint);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to deserialize certificate photo JsonElement for record {CertificateRecordId}", certificateRecordId);
                    }
                }

                var (fieldsAttachmentId, fileId, downloadUrl) = ExtractZohoImageIds(certificatePhotoField);

                if (!string.IsNullOrWhiteSpace(downloadUrl))
                {
                    var fromUrl = await DownloadAndSaveDocumentFromUrlAsync(downloadUrl);
                    if (!string.IsNullOrWhiteSpace(fromUrl))
                        return fromUrl;
                }

                if (!string.IsNullOrWhiteSpace(fieldsAttachmentId))
                {
                    var fromAttachment = await DownloadAndSaveFieldAttachmentDocAsync(
                        certificateRecordId,
                        fieldsAttachmentId,
                        DoctorCertificatesEndpoint);
                    if (!string.IsNullOrWhiteSpace(fromAttachment))
                        return fromAttachment;
                }

                if (!string.IsNullOrWhiteSpace(fileId))
                {
                    var fromFileId = await DownloadAndSaveFileByFileIdDocAsync(fileId);
                    if (!string.IsNullOrWhiteSpace(fromFileId))
                        return fromFileId;
                }

                var rawString = certificatePhotoField?.ToString();
                if (LooksLikeHttpUrl(rawString))
                    return await DownloadAndSaveDocumentFromUrlAsync(rawString);

                _logger.LogWarning(
                    "Could not download certificate photo for Zoho certificate {CertificateRecordId}. Field type: {FieldType}",
                    certificateRecordId,
                    certificatePhotoField.GetType().Name);
                return null;
            }

            private static string ExtractRelativeImagePath(string imageUrl)
            {
                if (string.IsNullOrWhiteSpace(imageUrl))
                    return null;

                var normalized = imageUrl.Trim();

                if (Uri.TryCreate(normalized, UriKind.Absolute, out var absoluteUri))
                {
                    normalized = absoluteUri.AbsolutePath;
                }

                normalized = normalized.Replace('\\', '/');

                var imagesIndex = normalized.IndexOf("/images/", StringComparison.OrdinalIgnoreCase);
                if (imagesIndex >= 0)
                {
                    normalized = normalized.Substring(imagesIndex + 1);
                }
                else
                {
                    normalized = normalized.TrimStart('/');
                }

                return normalized;
            }

            private static bool LooksLikeHttpUrl(string s)
            {
                if (string.IsNullOrWhiteSpace(s)) return false;
                return Uri.TryCreate(s, UriKind.Absolute, out var uri) &&
                       (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
            }

            private string ResolveImageStorageBasePath()
            {
                try
                {
                    var configured = _configuration["ImageStoragePath"];
                    if (!string.IsNullOrWhiteSpace(configured))
                        return configured;

                    return AppContext.BaseDirectory;
                }
                catch
                {
                    return Directory.GetCurrentDirectory();
                }
            }

            private async Task<string> TryUploadSavedImageToBlobAsync(string localFilePath, string blobFolder, string extension)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(localFilePath) || !File.Exists(localFilePath))
                    {
                        return null;
                    }

                    var connectionString = _configuration["AzureBlob:ConnectionString"];
                    if (string.IsNullOrWhiteSpace(connectionString))
                    {
                        _logger.LogWarning("AzureBlob:ConnectionString is missing; falling back to path-based blob URL mapping.");
                        return null;
                    }

                    var containerName = _configuration["AzureBlob:ContainerName"];
                    if (string.IsNullOrWhiteSpace(containerName))
                    {
                        containerName = "images";
                    }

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
                    _logger.LogWarning(ex, "Failed to upload image to Azure Blob from local path: {LocalFilePath}", localFilePath);
                    return null;
                }
            }

            // ===================== Image save helpers =====================
            private async Task<string> DownloadAndSaveProfileImageAsync(string imageUrl)
            {
                try
                {
                    Image image;
                    if (imageUrl.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
                    {
                        var commaIndex = imageUrl.IndexOf(',');
                        if (commaIndex <= 0) return null;
                        var base64 = imageUrl.Substring(commaIndex + 1);
                        var bytes = Convert.FromBase64String(base64);
                        using var ms = new MemoryStream(bytes);
                        try { image = Image.Load(ms); } catch { return null; }
                    }
                    else
                    {
                        if (!Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                            return null;

                        using var client = await GetAuthenticatedHttpClientAsync();
                        using var response = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
                        if (!response.IsSuccessStatusCode)
                        {
                            _logger.LogWarning("Image download failed: {StatusCode} for {Url}", response.StatusCode, imageUrl);
                            return null;
                        }

                        var mediaType = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                        if (string.IsNullOrWhiteSpace(mediaType) || !mediaType.StartsWith("image/") || mediaType.Contains("svg"))
                            return null;

                        await using var imgStream = await response.Content.ReadAsStreamAsync();
                        try { image = Image.Load(imgStream); } catch { return null; }
                    }

                    image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                    var folderName = Path.Combine("Images", "Doctor", "Profile");
                    var pathToSave = Path.Combine(ResolveImageStorageBasePath(), folderName);
                    Directory.CreateDirectory(pathToSave);

                    var fileName = Guid.NewGuid().ToString() + ".jpg";
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = "/Images/Doctor/Profile/" + fileName;

                    await using (var fs = new FileStream(fullPath, FileMode.Create))
                    {
                        image.SaveAsJpeg(fs);
                    }

                    return ImagePathHelper.ToBlobImageUrl(dbPath.Replace("\\", "/"));
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error saving profile image from URL: {Url}", imageUrl);
                    return null;
                }
            }

            private async Task<string> GetOrCreateDefaultProfileImageAsync()
            {
                var folderName = Path.Combine("Images", "Doctor", "Profile");
                var pathToSave = Path.Combine(ResolveImageStorageBasePath(), folderName);
                Directory.CreateDirectory(pathToSave);

                var fileName = "default.jpg";
                var fullPath = Path.Combine(pathToSave, fileName);
                var dbPath = "/Images/Doctor/Profile/" + fileName;

                if (!File.Exists(fullPath))
                {
                    using var image = new Image<SixLabors.ImageSharp.PixelFormats.Rgba32>(700, 700, new SixLabors.ImageSharp.PixelFormats.Rgba32(240, 240, 240, 255));
                    await using var fs = new FileStream(fullPath, FileMode.Create);
                    image.SaveAsJpeg(fs);
                }

                return ImagePathHelper.ToBlobImageUrl(dbPath);
            }

            private Task<string> DownloadContactPhotoAsync(string contactId)
            {
                return DownloadAndSaveModuleRecordPhotoAsync(
                    contactId,
                    DoctorsEndpoint,
                    "Images/Doctor/Profile",
                    "Doctor/Profile");
            }

            private async Task<string> DownloadAndSaveModuleRecordPhotoAsync(
                string recordId,
                string module,
                string storageFolder,
                string blobFolder)
            {
                if (string.IsNullOrWhiteSpace(recordId) || string.IsNullOrWhiteSpace(module))
                    return null;

                try
                {
                    using var client = await GetAuthenticatedHttpClientAsync();
                    var resolvedModule = module.Trim('/');
                    var url = BuildApiUrl($"{resolvedModule}/{recordId}/photo");
                    _logger.LogInformation("Downloading module record photo from: {Url}", url);

                    var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogWarning(
                            "Module photo endpoint returned {Status} for module {Module}, record {RecordId}",
                            response.StatusCode, resolvedModule, recordId);
                        return null;
                    }

                    var mediaType = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                    var isBinaryContent = string.IsNullOrWhiteSpace(mediaType) ||
                                          mediaType == "application/octet-stream" ||
                                          mediaType == "binary/octet-stream";

                    if (!isBinaryContent && (!mediaType.StartsWith("image/") || mediaType.Contains("svg")))
                    {
                        _logger.LogWarning(
                            "Invalid media type from module photo endpoint. Module={Module}, RecordId={RecordId}, MediaType={MediaType}",
                            resolvedModule, recordId, mediaType ?? "null");
                        return null;
                    }

                    var ext = GuessImageExtension(mediaType);
                    await using var stream = await response.Content.ReadAsStreamAsync();
                    Image image;
                    try
                    {
                        image = Image.Load(stream);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to load module photo stream. Module={Module}, RecordId={RecordId}", resolvedModule, recordId);
                        return null;
                    }

                    image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                    var folderName = storageFolder.Replace('/', Path.DirectorySeparatorChar);
                    var pathToSave = Path.Combine(ResolveImageStorageBasePath(), folderName);
                    Directory.CreateDirectory(pathToSave);

                    var fileName = Guid.NewGuid().ToString() + ext;
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = "/" + storageFolder.Trim('/').Replace('\\', '/') + "/" + fileName;

                    await using (var fs = new FileStream(fullPath, FileMode.Create))
                    {
                        if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase))
                            image.SaveAsPng(fs);
                        else
                            image.SaveAsJpeg(fs);
                    }

                    var blobUrl = await TryUploadSavedImageToBlobAsync(fullPath, blobFolder, ext);
                    if (!string.IsNullOrWhiteSpace(blobUrl))
                        return blobUrl;

                    return ImagePathHelper.ToBlobImageUrl(dbPath.Replace("\\", "/"));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error downloading module photo. Module={Module}, RecordId={RecordId}", module, recordId);
                    return null;
                }
            }

            // ===== Image IDs extraction for File Upload field =====
            private static string GetJsonStringProp(JsonElement obj, params string[] names)
            {
                for (int i = 0; i < names.Length; i++)
                {
                    if (obj.TryGetProperty(names[i], out var p))
                    {
                        if (p.ValueKind == JsonValueKind.String)
                            return p.GetString();
                        if (p.ValueKind == JsonValueKind.Number)
                            return p.ToString();
                    }
                }
                return null;
            }

            /// <summary>
            /// Extract fields_attachment_id/attachment_Id, file_Id, and download_Url from the Image field.
            /// Supports Array/Object/String JSON formats for File Upload fields.
            /// Returns tuple: (fieldsAttachmentId, fileId, downloadUrl).
            /// </summary>
            private static (string fieldsAttachmentId, string fileId, string downloadUrl) ExtractZohoImageIds(object imageField)
            {
                try
                {
                    if (imageField == null)
                        return (null, null, null);

                    if (imageField is ZohoImageUploadDto uploadDto)
                    {
                        return (uploadDto.ResolvedAttachmentId, null, uploadDto.ResolvedDownloadUrl);
                    }

                    if (imageField is IEnumerable<ZohoImageUploadDto> uploadList && imageField is not string)
                    {
                        var firstUpload = uploadList.FirstOrDefault(i => i != null);
                        if (firstUpload != null)
                        {
                            return (firstUpload.ResolvedAttachmentId, null, firstUpload.ResolvedDownloadUrl);
                        }
                    }

                    if (imageField is JsonElement el)
                    {
                        return ExtractFromJsonElement(el);
                    }

                    if (imageField is string s)
                    {
                        s = s == null ? null : s.Trim();
                        if (!string.IsNullOrEmpty(s) && (s.StartsWith("{") || s.StartsWith("[")))
                        {
                            using var doc = JsonDocument.Parse(s);
                            return ExtractFromJsonElement(doc.RootElement);
                        }

                        if (LooksLikeHttpUrl(s))
                            return (null, null, s);

                        return (null, null, null);
                    }

                    using (var doc = JsonDocument.Parse(JsonSerializer.Serialize(imageField)))
                    {
                        return ExtractFromJsonElement(doc.RootElement);
                    }
                }
                catch (Exception)
                {
                    // ignore parse errors
                }
                return (null, null, null);

                (string fieldsAttachmentId, string fileId, string downloadUrl) ExtractFromJsonElement(JsonElement root)
                {
                    if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
                    {
                        var first = root[0];
                        var fa = GetJsonStringProp(first, "fields_attachment_id", "attachment_Id", "attachment_id");
                        var fid = GetJsonStringProp(first, "File_Id", "file_Id", "file_id");
                        var downUrl = GetJsonStringProp(first, "download_Url", "downloadUrl", "download_url");
                        return (fa, fid, downUrl);
                    }

                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        var fa = GetJsonStringProp(root, "fields_attachment_id", "attachment_Id", "attachment_id");
                        var fid = GetJsonStringProp(root, "File_Id", "file_Id", "file_id");
                        var downUrl = GetJsonStringProp(root, "download_Url", "downloadUrl", "download_url");
                        return (fa, fid, downUrl);
                    }

                    return (null, null, null);
                }
            }

            // ===== File Upload downloaders =====
            private async Task<string> DownloadAndSaveFieldAttachmentAsync(string recordId, string fieldsAttachmentId)
            {
                try
                {
                    using var client = await GetAuthenticatedHttpClientAsync();
                    var url = BuildApiUrl($"{DoctorsEndpoint}/{recordId}/actions/download_fields_attachment?fields_attachment_id={Uri.EscapeDataString(fieldsAttachmentId)}");
                    _logger.LogInformation("Attempting to download field attachment. RecordId: {RecordId}, FieldsAttachmentId: {FieldsAttachmentId}, URL: {Url}", recordId, fieldsAttachmentId, url);

                    var resp = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                    if (!resp.IsSuccessStatusCode)
                    {
                        _logger.LogWarning("Failed to download field attachment. RecordId: {RecordId}, Status: {Status}, Reason: {Reason}",
                            recordId, resp.StatusCode, resp.ReasonPhrase);
                        return null;
                    }

                    var mediaType = resp.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                    if (string.IsNullOrWhiteSpace(mediaType) || !mediaType.StartsWith("image/") || mediaType.Contains("svg"))
                    {
                        _logger.LogWarning("Invalid media type for field attachment. RecordId: {RecordId}, MediaType: {MediaType}",
                            recordId, mediaType);
                        return null;
                    }

                    var ext = GuessImageExtension(mediaType);
                    await using var stream = await resp.Content.ReadAsStreamAsync();
                    Image image;
                    try
                    {
                        image = Image.Load(stream);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to load image from stream. RecordId: {RecordId}", recordId);
                        return null;
                    }

                    image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                    var folderName = Path.Combine("Images", "Doctor", "Profile");
                    var pathToSave = Path.Combine(ResolveImageStorageBasePath(), folderName);
                    Directory.CreateDirectory(pathToSave);

                    var fileName = Guid.NewGuid().ToString() + ext;
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = "/Images/Doctor/Profile/" + fileName;

                    await using (var fs = new FileStream(fullPath, FileMode.Create))
                    {
                        if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase)) image.SaveAsPng(fs);
                        else image.SaveAsJpeg(fs);
                    }

                    _logger.LogInformation("Successfully saved field attachment. RecordId: {RecordId}, Path: {Path}", recordId, dbPath);
                    return ImagePathHelper.ToBlobImageUrl(dbPath.Replace("\\", "/"));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in DownloadAndSaveFieldAttachmentAsync. RecordId: {RecordId}, FieldsAttachmentId: {FieldsAttachmentId}",
                        recordId, fieldsAttachmentId);
                    return null;
                }
            }

            private async Task<string> DownloadAndSaveFileByFileIdAsync(string fileId)
            {
                try
                {
                    using var client = await GetAuthenticatedHttpClientAsync();

                    var attempts = new List<(string Label, string Url)>
                {
                    ("id", BuildApiUrl($"files?id={Uri.EscapeDataString(fileId)}")),
                    ("fields_attachment_id", BuildApiUrl($"files?fields_attachment_id={Uri.EscapeDataString(fileId)}"))
                };

                    foreach (var attempt in attempts)
                    {
                        _logger.LogInformation("Attempting to download file by {Mode}. FileId: {FileId}, URL: {Url}",
                            attempt.Label, fileId, attempt.Url);

                        using var resp = await client.GetAsync(attempt.Url, HttpCompletionOption.ResponseHeadersRead);

                        if (!resp.IsSuccessStatusCode)
                        {
                            var errorBody = await resp.Content.ReadAsStringAsync();
                            if (errorBody?.Length > 500) errorBody = errorBody.Substring(0, 500) + "...";
                            _logger.LogWarning("Failed to download file by {Mode}. FileId: {FileId}, Status: {Status}, Reason: {Reason}, Body: {Body}",
                                attempt.Label, fileId, resp.StatusCode, resp.ReasonPhrase, errorBody);
                            continue;
                        }

                        var mediaType = resp.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                        var allowBinary = string.IsNullOrWhiteSpace(mediaType) || mediaType == "application/octet-stream";
                        if ((!allowBinary && (!mediaType.StartsWith("image/") || mediaType.Contains("svg"))))
                        {
                            _logger.LogWarning("Invalid media type for file. Mode: {Mode}, FileId: {FileId}, MediaType: {MediaType}",
                                attempt.Label, fileId, mediaType);
                            continue;
                        }

                        var ext = GuessImageExtension(mediaType);

                        await using var stream = await resp.Content.ReadAsStreamAsync();
                        Image image;
                        try
                        {
                            image = Image.Load(stream);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to load image from stream. Mode: {Mode}, FileId: {FileId}", attempt.Label, fileId);
                            continue;
                        }

                        image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                        var folderName = Path.Combine("Images", "Doctor", "Profile");
                        var pathToSave = Path.Combine(ResolveImageStorageBasePath(), folderName);
                        Directory.CreateDirectory(pathToSave);

                        var fileName = Guid.NewGuid().ToString() + ext;
                        var fullPath = Path.Combine(pathToSave, fileName);
                        var dbPath = "/Images/Doctor/Profile/" + fileName;

                        await using (var fs = new FileStream(fullPath, FileMode.Create))
                        {
                            if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase)) image.SaveAsPng(fs);
                            else image.SaveAsJpeg(fs);
                        }

                        _logger.LogInformation("Successfully saved file. Mode: {Mode}, FileId: {FileId}, Path: {Path}", attempt.Label, fileId, dbPath);
                        return ImagePathHelper.ToBlobImageUrl(dbPath.Replace("\\", "/"));
                    }

                    _logger.LogWarning("All download attempts failed for file. FileId: {FileId}", fileId);
                    return null;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in DownloadAndSaveFileByFileIdAsync. FileId: {FileId}", fileId);
                    return null;
                }
            }

            private static string GuessImageExtension(string mediaType)
            {
                if (string.IsNullOrWhiteSpace(mediaType)) return ".jpg";
                mediaType = mediaType.ToLowerInvariant();

                switch (mediaType)
                {
                    case "image/jpeg":
                    case "image/jpg":
                        return ".jpg";
                    case "image/png":
                        return ".png";
                    case "image/webp":
                        return ".webp";
                    case "image/gif":
                        return ".gif";
                    case "image/bmp":
                        return ".bmp";
                    case "image/tiff":
                        return ".tiff";
                    default:
                        return ".jpg";
                }
            }

            // ===== Attachments tab helpers =====
            private async Task<string> GetFirstAttachmentIdAsync(string contactId)
            {
                try
                {
                    using var client = await GetAuthenticatedHttpClientAsync();
                    var url = BuildApiUrl($"{DoctorsEndpoint}/{contactId}/Attachments");
                    _logger.LogInformation("Listing attachments from URL: {Url}", url);
                    var response = await client.GetAsync(url);
                    var content = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        return null;

                    using var doc = JsonDocument.Parse(content);
                    if (!doc.RootElement.TryGetProperty("data", out var dataElem) || dataElem.ValueKind != JsonValueKind.Array || dataElem.GetArrayLength() == 0)
                        return null;

                    var first = dataElem[0];
                    if (first.TryGetProperty("id", out var idProp) && idProp.ValueKind == JsonValueKind.String)
                        return idProp.GetString();

                    return null;
                }
                catch
                {
                    return null;
                }
            }


            private async Task<string> DownloadAndSaveAttachmentAsync(string contactId, string attachmentId)
            {
                try
                {
                    using var client = await GetAuthenticatedHttpClientAsync();
                    var url = BuildApiUrl($"{DoctorsEndpoint}/{contactId}/Attachments/{attachmentId}");
                    _logger.LogInformation("Downloading attachment from URL: {Url}", url);
                    var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                    if (!response.IsSuccessStatusCode)
                        return null;

                    var mediaType = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                    if (string.IsNullOrWhiteSpace(mediaType) || !mediaType.StartsWith("image/") || mediaType.Contains("svg"))
                        return null;

                    await using var stream = await response.Content.ReadAsStreamAsync();
                    Image image;
                    try { image = Image.Load(stream); } catch { return null; }
                    image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                    var folderName = Path.Combine("Images", "Doctor", "Profile");
                    var pathToSave = Path.Combine(ResolveImageStorageBasePath(), folderName);
                    Directory.CreateDirectory(pathToSave);

                    var fileName = Guid.NewGuid().ToString() + ".jpg";
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = "/Images/Doctor/Profile/" + fileName;

                    await using (var fs = new FileStream(fullPath, FileMode.Create))
                    {
                        image.SaveAsJpeg(fs);
                    }

                    return ImagePathHelper.ToBlobImageUrl(dbPath.Replace("\\", "/"));
                }
                catch
                {
                    return null;
                }
            }

            // === NEW: ???? ???? ????? ????????? (??????? ?????? ?? ????)
            private async Task<string> TryDownloadBestProfileImageAsync(ZohoRegistrationDoctorDto c)
            {
                if (string.IsNullOrWhiteSpace(c?.Id)) return null;

                var (fieldsAttachmentId, fileId, downloadUrl) = ExtractZohoImageIds(c.Image);
                if (!string.IsNullOrWhiteSpace(fieldsAttachmentId))
                {
                    var p = await DownloadAndSaveFieldAttachmentAsync(c.Id, fieldsAttachmentId);
                    if (!string.IsNullOrWhiteSpace(p)) return p;
                }
                if (!string.IsNullOrWhiteSpace(fileId))
                {
                    var p = await DownloadAndSaveFileByFileIdAsync(fileId);
                    if (!string.IsNullOrWhiteSpace(p)) return p;
                }

                var attId = await GetFirstAttachmentIdAsync(c.Id);
                if (!string.IsNullOrWhiteSpace(attId))
                {
                    var p = await DownloadAndSaveAttachmentAsync(c.Id, attId);
                    if (!string.IsNullOrWhiteSpace(p)) return p;
                }

                {
                    var p = await DownloadContactPhotoAsync(c.Id);
                    if (!string.IsNullOrWhiteSpace(p)) return p;
                }

                var url = c.Image as string;
                if (!string.IsNullOrWhiteSpace(url) && LooksLikeHttpUrl(url))
                {
                    var p = await DownloadAndSaveProfileImageAsync(url);
                    if (!string.IsNullOrWhiteSpace(p)) return p;
                }

                return null;
            }

            // === NEW: ????? URL DB ????? ???? ??? ???????
            private string GetPhysicalPathFromDbUrl(string dbUrl, string defaultFolder)
            {
                var baseRoot = ResolveImageStorageBasePath();
                var relativeImagePath = ExtractRelativeImagePath(dbUrl);
                if (!string.IsNullOrWhiteSpace(relativeImagePath))
                    return Path.Combine(baseRoot, relativeImagePath.Replace('/', '\\'));
                return Path.Combine(baseRoot, defaultFolder);
            }

            /// <summary>
            /// Download Zoho Image Upload field (Array format)
            /// Image Upload fields return: [{ id, file_name, download_url }, ...]
            /// Tries download_url from first item, or falls back to ID-based download
            /// </summary>
            private async Task<string> TryDownloadImageUploadAsync(
                List<ZohoImageUploadDto> images,
                string recordId = null,
                string module = null,
                string storageFolder = "Images/Doctor/Document",
                string blobFolder = "Doctor/Document")
            {
                if (images == null || images.Count == 0)
                {
                    _logger.LogDebug("Image Upload field is empty or null");
                    return null;
                }

                try
                {
                    var image = images.First();
                    _logger.LogInformation("Processing Image Upload item. Details: {ImageDto}", image.ToString());

                    var downloadUrl = image.ResolvedDownloadUrl;
                    if (!string.IsNullOrWhiteSpace(downloadUrl) && LooksLikeHttpUrl(downloadUrl))
                    {
                        var path = await DownloadAndSaveDocumentFromUrlAsync(downloadUrl, storageFolder, blobFolder);
                        if (!string.IsNullOrWhiteSpace(path))
                        {
                            _logger.LogInformation("Downloaded image upload via download_Url: {Path}", path);
                            return path;
                        }
                    }

                    var attachmentId = image.ResolvedAttachmentId;
                    if (!string.IsNullOrWhiteSpace(attachmentId) && !string.IsNullOrWhiteSpace(recordId))
                    {
                        var attachmentPath = await DownloadAndSaveFieldAttachmentDocAsync(
                            recordId, attachmentId, module, storageFolder, blobFolder);
                        if (!string.IsNullOrWhiteSpace(attachmentPath))
                        {
                            _logger.LogInformation("Downloaded image upload via fields_attachment_id: {Path}", attachmentPath);
                            return attachmentPath;
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(attachmentId))
                    {
                        var filePath = await DownloadAndSaveFileByFileIdDocAsync(attachmentId);
                        if (!string.IsNullOrWhiteSpace(filePath))
                        {
                            _logger.LogInformation("Downloaded image upload via file id: {Path}", filePath);
                            return filePath;
                        }
                    }

                    _logger.LogWarning("All download attempts failed for image upload item: {ImageDto}", image.ToString());
                    return null;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception in TryDownloadImageUploadAsync");
                    return null;
                }
            }
            /// <summary>
            /// Download Image Upload field from Zoho CRM - CORRECT METHOD!
            /// Image Upload fields return List<ZohoImageUploadDto> with download_url property.
            /// This method uses the download_url directly from the field data.
            /// NOT using /actions/download_image (that endpoint is for regular Image fields only!)
            /// </summary>
            private async Task<string> DownloadImageUploadFieldAsync(
                string moduleName,
                string recordId,
                string fieldApiName,
                List<ZohoImageUploadDto> imageUploadList)
            {
                try
                {
                    _logger.LogInformation("?? DownloadImageUploadFieldAsync: RecordId={RecordId}, Field={Field}", recordId, fieldApiName);

                    if (imageUploadList == null || !imageUploadList.Any())
                    {
                        _logger.LogWarning("?? Image Upload list is null or empty for field: {Field}", fieldApiName);
                        return null;
                    }

                    return await TryDownloadImageUploadAsync(imageUploadList, recordId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "? Exception in DownloadImageUploadFieldAsync. Module: {Module}, RecordId: {RecordId}, Field: {Field}",
                        moduleName, recordId, fieldApiName);
                    return null;
                }
            }

            // ===================== Download All Doctor Images =====================
            /// <summary>
            /// ??? ???? ??? ??????? ?? Zoho ???? ???????
            /// ????: Record_Image, National_Id_Photo1/2, Syndicate_Id_Photo, Approvel, Medical License Photos 1-4
            /// </summary>
            public async Task<Dictionary<string, string>> DownloadAllDoctorImagesAsync(string zohoId, ZohoRegistrationDoctorDto zohoDoctor)
            {
                var result = new Dictionary<string, string>();

                if (string.IsNullOrWhiteSpace(zohoId) || zohoDoctor == null)
                    return result;

                try
                {
                    // 1?? Record Image (Profile Photo) — use best fallback sequence
                    var recordImgPath = await TryDownloadBestProfileImageAsync(zohoDoctor);
                    if (!string.IsNullOrWhiteSpace(recordImgPath))
                    {
                        result["Record_Image"] = recordImgPath;
                    }

                    // 2?? National ID Photo 1
                    if (zohoDoctor.NationalIdPhoto1 != null)
                    {
                        var path = await TryDownloadDocumentAsync(zohoId, zohoDoctor.NationalIdPhoto1, "National_Id_Photo1");
                        if (!string.IsNullOrWhiteSpace(path))
                            result["National_Id_Photo1"] = path;
                    }

                    // 3?? National ID Photo 2
                    if (zohoDoctor.NationalIdPhoto2 != null)
                    {
                        var path = await TryDownloadDocumentAsync(zohoId, zohoDoctor.NationalIdPhoto2, "National_Id_Photo2");
                        if (!string.IsNullOrWhiteSpace(path))
                            result["National_Id_Photo2"] = path;
                    }

                    // 4?? Syndicate ID Photo
                    if (zohoDoctor.SyndicateIdPhoto != null)
                    {
                        var path = await TryDownloadDocumentAsync(zohoId, zohoDoctor.SyndicateIdPhoto, "Syndicate_Id_Photo");
                        if (!string.IsNullOrWhiteSpace(path))
                            result["Syndicate_Id_Photo"] = path;
                    }

                    // 5?? Approvel Document
                    if (zohoDoctor.Approval != null)
                    {
                        var path = await TryDownloadDocumentAsync(zohoId, zohoDoctor.Approval, "Approvel");
                        if (!string.IsNullOrWhiteSpace(path))
                            result["Approvel"] = path;
                    }

                    // 6?? Form Document
                    if (zohoDoctor.Form != null)
                    {
                        var path = await TryDownloadDocumentAsync(zohoId, zohoDoctor.Form, "Form");
                        if (!string.IsNullOrWhiteSpace(path))
                            result["Form"] = path;
                    }

                    // 7?? Medical / Clinic License Photos (CustomModule22 image-upload fields)
                    if (zohoDoctor.MedicalLicensePhoto?.Any() == true)
                    {
                        var path = await DownloadImageUploadFieldAsync(
                            moduleName: DoctorsEndpoint,
                            recordId: zohoDoctor.Id,
                            fieldApiName: "Medical_License_Photo",
                            imageUploadList: zohoDoctor.MedicalLicensePhoto);
                        if (!string.IsNullOrWhiteSpace(path))
                            result["Medical_License_Photo"] = path;
                    }

                    if (zohoDoctor.ClinicLicensePhoto?.Any() == true)
                    {
                        var path = await DownloadImageUploadFieldAsync(
                            moduleName: DoctorsEndpoint,
                            recordId: zohoDoctor.Id,
                            fieldApiName: "Clinic_License_Photo",
                            imageUploadList: zohoDoctor.ClinicLicensePhoto);
                        if (!string.IsNullOrWhiteSpace(path))
                            result["Clinic_License_Photo"] = path;
                    }

                    // Legacy Medical License Photo slots
                    if (zohoDoctor.MedicalLicensePhoto1?.Any() == true)
                    {
                        var path = await DownloadImageUploadFieldAsync(
                           moduleName: "CustomModule22",
                           recordId: zohoDoctor.Id,
                           fieldApiName: "Medical_License_or_Clinic_License_Photo1",
                           imageUploadList: zohoDoctor.MedicalLicensePhoto1
                       );
                        if (!string.IsNullOrWhiteSpace(path))
                            result["Medical_License_Photo_1"] = path;
                    }

                    // 8?? Medical License Photo 2
                    if (zohoDoctor.MedicalLicensePhoto2?.Any() == true)
                    {
                        var path = await DownloadImageUploadFieldAsync(
                           moduleName: "CustomModule22",
                           recordId: zohoDoctor.Id,
                           fieldApiName: "Medical_License_or_Clinic_License_Photo2",
                           imageUploadList: zohoDoctor.MedicalLicensePhoto2
                       );
                        if (!string.IsNullOrWhiteSpace(path))
                            result["Medical_License_Photo_2"] = path;
                    }

                    // 9?? Medical License Photo 3
                    if (zohoDoctor.MedicalLicensePhoto3?.Any() == true)
                    {
                        var path = await DownloadImageUploadFieldAsync(
                           moduleName: "ContCustomModule22acts",
                           recordId: zohoDoctor.Id,
                           fieldApiName: "Medical_License_or_Clinic_License_Photo3",
                           imageUploadList: zohoDoctor.MedicalLicensePhoto3
                       );
                        if (!string.IsNullOrWhiteSpace(path))
                            result["Medical_License_Photo_3"] = path;
                    }

                    // ?? Medical License Photo 4
                    if (zohoDoctor.MedicalLicensePhoto4?.Any() == true)
                    {
                        var path = await DownloadImageUploadFieldAsync(
                           moduleName: "CustomModule22",
                           recordId: zohoDoctor.Id,
                           fieldApiName: "Medical_License_or_Clinic_License_Photo4",
                           imageUploadList: zohoDoctor.MedicalLicensePhoto4
                       );
                        if (!string.IsNullOrWhiteSpace(path))
                            result["Medical_License_Photo_4"] = path;
                    }

                    _logger.LogInformation("Successfully downloaded {Count} doctor images from Zoho. ZohoId: {ZohoId}",
                        result.Count, zohoId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error downloading doctor images from Zoho. ZohoId: {ZohoId}", zohoId);
                }

                return result;
            }


            private async Task<string> TryDownloadDocumentAsync(string recordId, object imageField, string fieldName)
            {
                if (imageField == null)
                {
                    _logger.LogDebug("Document field {FieldName} is null for record {RecordId}", fieldName, recordId);
                    return null;
                }

                try
                {
                    _logger.LogInformation("Attempting to download document {FieldName} for record {RecordId}. Field value type: {Type}",
                        fieldName, recordId, imageField.GetType().Name);

                    // Log raw field value for debugging
                    var rawValue = imageField.ToString();
                    if (rawValue.Length > 500) rawValue = rawValue.Substring(0, 500) + "...";
                    _logger.LogDebug("Raw field value for {FieldName}: {RawValue}", fieldName, rawValue);

                    var (fieldsAttachmentId, fileId, downloadUrl) = ExtractZohoImageIds(imageField);

                    _logger.LogInformation("Extracted IDs for {FieldName}: FieldsAttachmentId={FieldsAttachmentId}, FileId={FileId}, DownloadUrl={DownloadUrl}",
                        fieldName, fieldsAttachmentId ?? "null", fileId ?? "null", downloadUrl ?? "null");

                    // Attempt 1: direct download_Url (for Image Upload fields)
                    if (!string.IsNullOrWhiteSpace(downloadUrl) && LooksLikeHttpUrl(downloadUrl))
                    {
                        _logger.LogInformation("Trying to download {FieldName} document via direct download_Url", fieldName);
                        var path = await DownloadAndSaveDocumentFromUrlAsync(downloadUrl);
                        if (!string.IsNullOrWhiteSpace(path))
                        {
                            _logger.LogInformation("Downloaded {FieldName} (doc) via download_Url from Zoho", fieldName);
                            return path;
                        }
                        _logger.LogWarning("Failed to download {FieldName} document via download_Url", fieldName);
                    }

                    // Attempt 2: fields_attachment_id
                    if (!string.IsNullOrWhiteSpace(fieldsAttachmentId))
                    {
                        _logger.LogInformation("Trying to download {FieldName} document via fields_attachment_id", fieldName);
                        var path = await DownloadAndSaveFieldAttachmentDocAsync(recordId, fieldsAttachmentId);
                        if (!string.IsNullOrWhiteSpace(path))
                        {
                            _logger.LogInformation("Downloaded {FieldName} (doc) via fields_attachment_id from Zoho Contact {ContactId}",
                                fieldName, recordId);
                            return path;
                        }
                        _logger.LogWarning("Failed to download {FieldName} document via fields_attachment_id", fieldName);
                    }

                    // Attempt 3: file_id
                    if (!string.IsNullOrWhiteSpace(fileId))
                    {
                        _logger.LogInformation("Trying to download {FieldName} document via file_id", fieldName);
                        var path = await DownloadAndSaveFileByFileIdDocAsync(fileId);
                        if (!string.IsNullOrWhiteSpace(path))
                        {
                            _logger.LogInformation("Downloaded {FieldName} (doc) via file_id from Zoho Contact {ContactId}",
                                fieldName, recordId);
                            return path;
                        }
                        _logger.LogWarning("Failed to download {FieldName} document via file_id", fieldName);
                    }

                    _logger.LogWarning("All download attempts failed for document {FieldName} (record {RecordId})", fieldName, recordId);
                    return null;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error downloading document {FieldName} for Zoho Contact {ContactId}",
                        fieldName, recordId);
                    return null;
                }
            }

            /// <summary>
            /// Get a single doctor from Zoho CRM by Zoho ID
            /// </summary>
            public async Task<ZohoRegistrationDoctorDto> GetDoctorFromZohoByIdAsync(string zohoId)
            {
            

                try
                {
                    using var client = await GetAuthenticatedHttpClientAsync();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var encodedFields = Uri.EscapeDataString(DoctorRegistrationFetchFields);
                    var url = BuildApiUrl($"{DoctorsEndpoint}/{zohoId}?fields={encodedFields}");

                    _logger.LogInformation("Fetching doctor from Zoho with ID: {ZohoId}. URL: {Url}", zohoId, url);

                    var response = await client.GetAsync(url);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        if (responseContent.Contains("LIMIT_EXCEEDED", StringComparison.OrdinalIgnoreCase)
                            || responseContent.Contains("PATTERN_NOT_MATCHED", StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning(
                                "Zoho rejected fields parameter for doctor {ZohoId}. Retrying without fields. Response: {Response}",
                                zohoId, responseContent);

                            var fallbackUrl = BuildApiUrl($"{DoctorsEndpoint}/{zohoId}");
                            response = await client.GetAsync(fallbackUrl);
                            responseContent = await response.Content.ReadAsStringAsync();
                        }

                        if (!response.IsSuccessStatusCode)
                        {
                            _logger.LogError("Failed to fetch doctor from Zoho. Status: {StatusCode}, Response: {Response}",
                                response.StatusCode, responseContent);
                            return null;
                        }
                    }

                    _logger.LogDebug("Zoho API response for Doctor {ZohoId}: {ResponsePreview}",
                        zohoId, responseContent.Length > 1000 ? responseContent.Substring(0, 1000) + "..." : responseContent);

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoRegistrationDoctorDto>>(responseContent, options);

                    if (result?.Data != null && result.Data.Any())
                    {
                        var doctor = result.Data.First();
                        _logger.LogInformation("Successfully retrieved doctor from Zoho: {ZohoId}", zohoId);

                        // Log Medical License fields presence
                        _logger.LogDebug(
                            "Image Upload fields in response for {ZohoId}: MedicalLicense={MedicalCount}, ClinicLicense={ClinicCount}, NationalId1={Nat1}, NationalId2={Nat2}, SyndicateId={Syn}, Form={Form}, Approval={App}",
                            doctor.Id,
                            doctor.MedicalLicensePhoto?.Count ?? 0,
                            doctor.ClinicLicensePhoto?.Count ?? 0,
                            doctor.NationalIdPhoto1 != null ? "present" : "null",
                            doctor.NationalIdPhoto2 != null ? "present" : "null",
                            doctor.SyndicateIdPhoto != null ? "present" : "null",
                            doctor.Form != null ? "present" : "null",
                            doctor.Approval != null ? "present" : "null");

                        return doctor;
                    }

                    _logger.LogWarning("Doctor not found in Zoho: {ZohoId}", zohoId);
                    return null;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error getting doctor from Zoho CRM by ID: {ZohoId}", zohoId);
                    return null;
                }
            }

            /// <summary>
            /// Get a single doctor from Zoho CRM by mobile/phone.
            /// Uses only searchable fields in Zoho Search API.
            /// </summary>
            public async Task<ZohoRegistrationDoctorDto> GetDoctorFromZohoByMobileAsync(string mobile)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(mobile))
                    {
                        _logger.LogWarning("GetDoctorFromZohoByMobileAsync called with empty mobile");
                        return null;
                    }

                    var client = await GetAuthenticatedHttpClientAsync();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var encodedFields = Uri.EscapeDataString(DoctorRegistrationFetchFields);

                    var normalized = NormalizePhone(mobile);
                    var candidates = new List<string>();

                    void AddCandidate(string value)
                    {
                        if (!string.IsNullOrWhiteSpace(value) && !candidates.Contains(value, StringComparer.OrdinalIgnoreCase))
                        {
                            candidates.Add(value);
                        }
                    }

                    AddCandidate(mobile.Trim());
                    AddCandidate(normalized);

                    if (!string.IsNullOrWhiteSpace(normalized) && normalized.Length == 11 && normalized.StartsWith("0"))
                    {
                        var noLeadingZero = normalized.Substring(1);
                        AddCandidate(noLeadingZero);
                        AddCandidate("20" + noLeadingZero);
                        AddCandidate("+20" + noLeadingZero);
                        AddCandidate("0020" + noLeadingZero);
                    }

                    // Use phone-parameter search endpoint to avoid non-searchable field criteria limitations.
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };

                    foreach (var candidate in candidates)
                    {
                        var url = BuildApiUrl($"{DoctorsEndpoint}/search?phone={Uri.EscapeDataString(candidate)}&fields={encodedFields}");
                        _logger.LogInformation("Searching Zoho doctor via phone endpoint with value: {Value}", candidate);

                        var response = await client.GetAsync(url);
                        var responseContent = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                        {
                            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && responseContent.Contains("OAUTH_SCOPE_MISMATCH"))
                            {
                                _logger.LogError("Zoho OAuth scope mismatch while searching by phone. Required scope likely missing for CustomModule22 search. Response: {Response}", responseContent);
                                return null;
                            }

                            if (responseContent.Contains("PATTERN_NOT_MATCHED") && responseContent.Contains("\"api_name\":\"fields\""))
                            {
                                _logger.LogWarning("Zoho rejected fields parameter format for phone search. Retrying without fields. Value: {Value}", candidate);

                                var fallbackUrl = BuildApiUrl($"{DoctorsEndpoint}/search?phone={Uri.EscapeDataString(candidate)}");
                                var fallbackResponse = await client.GetAsync(fallbackUrl);
                                var fallbackContent = await fallbackResponse.Content.ReadAsStringAsync();

                                if (fallbackResponse.IsSuccessStatusCode)
                                {
                                    var fallbackResult = JsonSerializer.Deserialize<ZohoApiResponse<ZohoRegistrationDoctorDto>>(fallbackContent, options);
                                    if (fallbackResult?.Data != null && fallbackResult.Data.Any())
                                    {
                                        var doctor = fallbackResult.Data.First();
                                        _logger.LogInformation("Successfully retrieved doctor from fallback phone search (without fields). Value: {Value}, ZohoId: {ZohoId}",
                                            candidate, doctor.Id);
                                        return doctor;
                                    }
                                }
                                else
                                {
                                    _logger.LogWarning("Fallback phone search failed. Status: {StatusCode}, Value: {Value}, Body: {Body}",
                                        fallbackResponse.StatusCode, candidate, fallbackContent);
                                }
                            }

                            _logger.LogWarning("Phone search failed. Status: {StatusCode}, Value: {Value}, Body: {Body}",
                                response.StatusCode, candidate, responseContent);
                            continue;
                        }

                        var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoRegistrationDoctorDto>>(responseContent, options);
                        if (result?.Data != null && result.Data.Any())
                        {
                            var doctor = result.Data.First();
                            _logger.LogInformation("Successfully retrieved doctor from Zoho by phone endpoint. Value: {Value}, ZohoId: {ZohoId}",
                                candidate, doctor.Id);
                            return doctor;
                        }
                    }

                    _logger.LogWarning("Doctor not found in Zoho by mobile. Mobile: {Mobile}, Normalized: {Normalized}", mobile, normalized);
                    return null;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error getting doctor from Zoho CRM by mobile: {Mobile}", mobile);
                    return null;
                }
            }

            /// <summary>
            /// Upsert a doctor from Zoho to local database
            /// Uses ZohoId (preferred) or Mobile as fallback to identify the doctor
            /// </summary>
            public async Task<bool> UpsertDoctorFromZohoAsync(string zohoId, string mobile = null)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(zohoId) && string.IsNullOrWhiteSpace(mobile))
                    {
                        _logger.LogWarning("UpsertDoctorFromZohoAsync called without zohoId or mobile");
                        return false;
                    }

                    // Step 1: Fetch complete data from Zoho
                    ZohoRegistrationDoctorDto zohoDoctor = null;
                    if (!string.IsNullOrWhiteSpace(zohoId))
                    {
                        zohoDoctor = await GetDoctorFromZohoByIdAsync(zohoId);
                    }

                    if (zohoDoctor == null)
                    {
                        _logger.LogWarning("Could not fetch doctor from Zoho by mobile. Mobile: {Mobile}",
                            mobile);
                        return false;
                    }

                    // Step 2: Identify doctor in local database
                    Doctor doctor = null;
                    SalamTech.Core.Entities.User user = null;

                    var finalZohoId = zohoDoctor.Id ?? zohoId;
                    var phone = NormalizePhone(FirstNonEmpty(zohoDoctor.PhoneNumber, zohoDoctor.Mobile, zohoDoctor.Phone, mobile));
                    var email = string.IsNullOrWhiteSpace(zohoDoctor.Email) ? null : zohoDoctor.Email.Trim();

                    // Try to find by ZohoId first
                    if (!string.IsNullOrWhiteSpace(finalZohoId))
                    {
                        doctor = await _doctorRepository.GetAsync(d => d.ZohoId == finalZohoId);
                    }

                    // Fallback to Code
                    if (doctor == null && !string.IsNullOrWhiteSpace(zohoDoctor.Code))
                    {
                        doctor = await _doctorRepository.GetAsync(d => d.Code == zohoDoctor.Code);
                    }
                    var isUpdatePath = false;

                    // Step 3: Create or Update
                    if (doctor == null)
                    {
                        // Create new doctor
                        _logger.LogInformation("Creating new doctor from Zoho. ZohoId: {ZohoId}", finalZohoId);

                        var pwd = string.IsNullOrWhiteSpace(zohoDoctor.Password) ? GenerateTempPassword(8) : zohoDoctor.Password;
                        var name = zohoDoctor.FullNameFormula;

                        var createResp = await _userBLL.Create(new DTO.CreateUserDto
                        {
                            Phone = phone,
                            Email = email,
                            Name =  name,
                            Password = "123456",
                            UserTypeId = 2
                        }, true);

                        if (createResp == null || !createResp.Success || createResp.Data == null)
                        {
                            _logger.LogError("Failed to create user for doctor. ZohoId: {ZohoId}", finalZohoId);
                            return false;
                        }

                        user = await _userRepository.GetByIdAsync(createResp.Data.Id);
                        if (user == null)
                        {
                            _logger.LogError("Created user not found. ZohoId: {ZohoId}", finalZohoId);
                            return false;
                        }

                        int mappedGender = MapGenderId(FirstNonEmpty(zohoDoctor.GenderNameAlt, zohoDoctor.GenderName));
                        if (mappedGender <= 0) mappedGender = 1;

                        doctor = new Doctor
                        {
                            UserId = user.Id,
                            Code = Guid.NewGuid().ToString(),
                            FullName = zohoDoctor.FullNameFormula.Replace(' ', '*'),
                            FullNameAr = FirstNonEmpty(zohoDoctor.FullNameAr, zohoDoctor.FullNameArAlt)?.Replace(' ', '*'),
                            NickName = FirstNonEmpty(zohoDoctor.NickNameEnglish, zohoDoctor.NickName),
                            NickNameAr = FirstNonEmpty(zohoDoctor.NickNameArabic, zohoDoctor.NickNameAr),
                            GenderId = mappedGender,
                            Birthday = zohoDoctor.BirthDay ?? zohoDoctor.Birthday,
                            SpecialistId = await ResolveSpecialistIdAsync(FirstNonEmpty(zohoDoctor.SpecialityName, zohoDoctor.SpecializationName)),
                            SeniorityLevelId = await ResolveSeniorityLevelIdAsync(zohoDoctor.SeniorityLevel),
                            NationalityId = (zohoDoctor.NationalityId > 0 ? zohoDoctor.NationalityId : 1),
                            NationalId = FirstNonEmpty(zohoDoctor.NationalId2, zohoDoctor.NationalId),
                            SyndicateId = FirstNonEmpty(zohoDoctor.SyndicateId2, zohoDoctor.SyndicateId),
                            LicenseNumber = zohoDoctor.LicenseNumber,
                            StatusId = MapDoctorStageToStatusId(FirstNonEmpty(zohoDoctor.DoctorStage1, zohoDoctor.DoctorStage)),
                            ProfileStatus = 4,
                            CreatedDate = DateTime.UtcNow,
                            ZohoId = finalZohoId,
                            IsZohoDeleted = false,
                            Image = await GetOrCreateDefaultProfileImageAsync(),
                            DoctorInfo = zohoDoctor.DoctorInfo,
                            DoctorInfoAr = zohoDoctor.DoctorInfoArabic,
                            Website=zohoDoctor.Website,
                            FacebookAccount=zohoDoctor.FacebookAccount
                        };

                        await _doctorRepository.AddAsync(doctor);
                        unitOfWork.Commit();
                    }
                    else
                    {
                        isUpdatePath = true;

                        // Update existing doctor
                        _logger.LogInformation("Updating existing doctor from Zoho. DoctorId: {DoctorId}, ZohoId: {ZohoId}",
                            doctor.Id, finalZohoId);

                        if (user == null)
                        {
                            user = await _userRepository.GetByIdAsync(doctor.UserId);
                        }

                        // Update User fields
                        if (user != null)
                        {
                            if (!string.IsNullOrWhiteSpace(phone) && user.Phone != phone)
                                user.Phone = phone;
                        user.Email = email;

                        if (!string.IsNullOrWhiteSpace(email))
                            {
                                bool emailDifferent = string.IsNullOrWhiteSpace(user.Email) ||
                                                      !string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase);
                                if (emailDifferent)
                                {
                                    var emailOwner = await _userRepository.GetAsync(u => u.Email == email && !u.Inactive && u.Id != user.Id);
                                    if (emailOwner == null)
                                        user.Email = email;
                                }
                            }

                            var nameCandidate = FirstNonEmpty(zohoDoctor.FullNameFormula, zohoDoctor.FullName, zohoDoctor.FullNameAlt,
                                ($"{zohoDoctor.FirstName} {zohoDoctor.LastName}").Trim());
                            if (!string.IsNullOrWhiteSpace(nameCandidate) && user.Name != nameCandidate)
                                user.Name = nameCandidate;
                        }

                        // Update Doctor fields
                        var fullNameUpd = FirstNonEmpty(zohoDoctor.FullNameFormula, zohoDoctor.FullNameAlt);
                        if (!string.IsNullOrWhiteSpace(fullNameUpd))
                            doctor.FullName = fullNameUpd.Replace(' ', '*');

                        var fullNameArUpd = FirstNonEmpty(zohoDoctor.FullNameAr, zohoDoctor.FullNameArAlt);
                        if (!string.IsNullOrWhiteSpace(fullNameArUpd))
                            doctor.FullNameAr = fullNameArUpd.Replace(' ', '*');

                        var nickNameUpd = FirstNonEmpty(zohoDoctor.NickNameEnglish, zohoDoctor.NickName);
                        if (!string.IsNullOrWhiteSpace(nickNameUpd))
                            doctor.NickName = nickNameUpd;

                        var nickNameArUpd = FirstNonEmpty(zohoDoctor.NickNameArabic, zohoDoctor.NickNameAr);
                        if (!string.IsNullOrWhiteSpace(nickNameArUpd))
                            doctor.NickNameAr = nickNameArUpd;

                        int mappedGender = MapGenderId(FirstNonEmpty(zohoDoctor.GenderNameAlt, zohoDoctor.GenderName));
                        if (mappedGender > 0) doctor.GenderId = mappedGender;

                        var seniorityId = await ResolveSeniorityLevelIdAsync(zohoDoctor.SeniorityLevel);
                        if (seniorityId.HasValue) doctor.SeniorityLevelId = seniorityId.Value;

                        var specialistId = await ResolveSpecialistIdAsync(FirstNonEmpty(zohoDoctor.SpecialityName, zohoDoctor.SpecializationName));
                        if (specialistId.HasValue) doctor.SpecialistId = specialistId.Value;

                        var natIdFinal = FirstNonEmpty(zohoDoctor.NationalId2, zohoDoctor.NationalId);
                        if (!string.IsNullOrWhiteSpace(natIdFinal)) doctor.NationalId = natIdFinal;

                        var syndIdFinal = FirstNonEmpty(zohoDoctor.SyndicateId2, zohoDoctor.SyndicateId);
                        if (!string.IsNullOrWhiteSpace(syndIdFinal)) doctor.SyndicateId = syndIdFinal;

                        if (!string.IsNullOrWhiteSpace(zohoDoctor.LicenseNumber))
                            doctor.LicenseNumber = zohoDoctor.LicenseNumber;

                        if (!string.IsNullOrWhiteSpace(finalZohoId))
                            doctor.ZohoId = finalZohoId;

                        if (!string.IsNullOrWhiteSpace(zohoDoctor.DoctorInfo))
                            doctor.DoctorInfo = zohoDoctor.DoctorInfo;

                        if (!string.IsNullOrWhiteSpace(zohoDoctor.DoctorInfoArabic))
                            doctor.DoctorInfoAr = zohoDoctor.DoctorInfoArabic;

                        var upsertMappedStatusId = TryMapDoctorStageToStatusId(FirstNonEmpty(zohoDoctor.DoctorStage1, zohoDoctor.DoctorStage));
                        if (upsertMappedStatusId.HasValue)
                            doctor.StatusId = upsertMappedStatusId.Value;

                        doctor.UpdatedDate = DateTime.UtcNow;
                    }

                    // Step 4: Download all doctor images
                    var downloadedImages = await DownloadAllDoctorImagesAsync(finalZohoId, zohoDoctor);
                    if (downloadedImages.Count > 0)
                    {
                        // ?????? ???? ????????? (Record_Image) ??? ???? ??????
                        if (downloadedImages.ContainsKey("Record_Image"))
                            doctor.Image = downloadedImages["Record_Image"];
                        else if (!string.IsNullOrWhiteSpace(doctor.Image))
                            // ?? ?? ?? Record_Image? ???? ??? ?????? ????????
                            doctor.Image = doctor.Image;
                        else
                            doctor.Image = await GetOrCreateDefaultProfileImageAsync();
                    }
                    else if (string.IsNullOrWhiteSpace(doctor.Image))
                    {
                        doctor.Image = await GetOrCreateDefaultProfileImageAsync();
                    }

                    // Step 5: Download documents
                    if (doctor.Id == 0)
                    {
                        unitOfWork.Commit();
                    }

                    await SaveDoctorDocumentsFromZohoAsync(doctor, zohoDoctor);

                    // Step 6: SubSpecialists
                    if (isUpdatePath)
                    {
                        await CreateDoctorSubSpecialistsFromZohoAsync(doctor, zohoDoctor.Subspecialties ?? Enumerable.Empty<string>());
                    }
                    else if (zohoDoctor.Subspecialties != null && zohoDoctor.Subspecialties.Any())
                    {
                        await CreateDoctorSubSpecialistsFromZohoAsync(doctor, zohoDoctor.Subspecialties);
                    }

                    // Step 7: Save changes
                    unitOfWork.Commit();

                    _logger.LogInformation("Successfully upserted doctor from Zoho. DoctorId: {DoctorId}, ZohoId: {ZohoId}",
                        doctor.Id, finalZohoId);

                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error upserting doctor from Zoho. ZohoId: {ZohoId}, Mobile: {Mobile}",
                        zohoId, mobile);
                    return false;
                }
            }

            /// <summary>
            /// Create or Update a doctor from Zoho CRM (webhook CREATE/UPDATE event)
            /// This method handles both scenarios:
            /// - If doctor doesn't exist: Creates new User and Doctor
            /// - If doctor exists: Updates existing User and Doctor
            /// </summary>
            public async Task<bool> CreateDoctorFromZohoAsync(string zohoId = null, string mobile = null)
            {
                try
                {
                    ZohoRegistrationDoctorDto zohoDoctor = null;

                    if (!string.IsNullOrWhiteSpace(zohoId))
                    {
                        zohoDoctor = await GetDoctorFromZohoByIdAsync(zohoId);
                    }

                    if (zohoDoctor == null && !string.IsNullOrWhiteSpace(mobile))
                    {
                        zohoDoctor = await GetDoctorFromZohoByMobileAsync(mobile);
                    }

                    if (zohoDoctor == null)
                    {
                        _logger.LogWarning("Could not fetch doctor from Zoho. ZohoId: {ZohoId}, Mobile: {Mobile}",
                            zohoId, mobile);
                        return false;
                    }

                    // Step 2: Identify doctor in local database
                    Doctor doctor = null;
                    SalamTech.Core.Entities.User user = null;

                    var finalZohoId = zohoDoctor.Id ?? mobile;
                    var rawPhone = FirstNonEmpty(zohoDoctor.PhoneNumber);
                    _logger.LogInformation("Raw phone from Zoho: {RawPhone}", rawPhone);
                    var phone = NormalizePhone(rawPhone);
                    _logger.LogInformation("Normalized phone: {Phone} (Length: {Length})", phone, phone?.Length ?? 0);
                    var email = string.IsNullOrWhiteSpace(zohoDoctor.Email) ? null : zohoDoctor.Email.Trim();

                    // Try to find by ZohoId first
                    if (!string.IsNullOrWhiteSpace(finalZohoId))
                    {
                        doctor = await _doctorRepository.GetAsync(d => d.ZohoId == finalZohoId);
                    }

                    // Fallback to Code (if not found by ZohoId)
                    if (doctor == null && !string.IsNullOrWhiteSpace(zohoDoctor.Code))
                    {
                        doctor = await _doctorRepository.GetAsync(d => d.Code == zohoDoctor.Code);
                    }

                    // Fallback to email
                    if (doctor == null && !string.IsNullOrWhiteSpace(email))
                    {
                        user = await _userRepository.GetAsync(u => u.Email == email && !u.Inactive);
                        if (user != null)
                        {
                            doctor = await _doctorRepository.GetAsync(d => d.UserId == user.Id);
                        }
                    }

                    var isUpdatePath = false;

                    // Step 3: Create or Update
                    if (doctor == null)
                    {
                        // Create new doctor
                        _logger.LogInformation("Creating new doctor from Zoho. ZohoId: {ZohoId}", finalZohoId);

                        var pwd = string.IsNullOrWhiteSpace(zohoDoctor.Password) ? GenerateTempPassword(8) : zohoDoctor.Password;
                        var name = FirstNonEmpty(zohoDoctor.DoctorName, zohoDoctor.FullName, zohoDoctor.FullNameAlt,
                            ($"{zohoDoctor.FirstName} {zohoDoctor.LastName}").Trim());

                        var createResp = await _userBLL.Create(new DTO.CreateUserDto
                        {
                            Phone = phone,
                            Email = email,
                            Name = string.IsNullOrWhiteSpace(name) ? (phone ?? email ?? "User") : name,
                            Password = "123456",
                            UserTypeId = 2
                        }, true);

                        if (createResp == null || !createResp.Success || createResp.Data == null)
                        {
                            _logger.LogError("Failed to create user for doctor. ZohoId: {ZohoId}", finalZohoId);
                            return false;
                        }

                        user = await _userRepository.GetByIdAsync(createResp.Data.Id);
                        if (user == null)
                        {
                            _logger.LogError("Created user not found. ZohoId: {ZohoId}", finalZohoId);
                            return false;
                        }

                        int mappedGender = MapGenderId(FirstNonEmpty(zohoDoctor.GenderNameAlt, zohoDoctor.GenderName));
                        if (mappedGender <= 0) mappedGender = 1;

                        // Construct FullName: First_Name*Middle_Name*Last_Name
                        var firstName = zohoDoctor.FirstNameValue ?? "";
                        var middleName = zohoDoctor.MiddleName ?? "";
                        var lastName = zohoDoctor.LastName ?? "";
                        var constructedFullName = $"{firstName}*{middleName}*{lastName}".Trim('*');

                        // Construct FullNameAr: First_Name_Arabic*Middle_Name_Arabic*Last_Name_Arabic
                        var firstNameAr = zohoDoctor.FirstNameArabic ?? "";
                        var middleNameAr = zohoDoctor.MiddleNameArabic ?? "";
                        var lastNameAr = zohoDoctor.LastNameArabic ?? "";
                        var constructedFullNameAr = $"{firstNameAr}*{middleNameAr}*{lastNameAr}".Trim('*');

                        doctor = new Doctor
                        {
                            UserId = user.Id,
                            Code = !string.IsNullOrWhiteSpace(zohoDoctor.Code) ? zohoDoctor.Code : Guid.NewGuid().ToString(),
                            FullName = string.IsNullOrWhiteSpace(constructedFullName) ? FirstNonEmpty(zohoDoctor.FullName, zohoDoctor.FullNameAlt, name)?.Replace(' ', '*') : constructedFullName,
                            FullNameAr = string.IsNullOrWhiteSpace(constructedFullNameAr) ? FirstNonEmpty(zohoDoctor.FullNameAr, zohoDoctor.FullNameArAlt)?.Replace(' ', '*') : constructedFullNameAr,
                            NickName = FirstNonEmpty(zohoDoctor.NickNameEnglish, zohoDoctor.NickName),
                            NickNameAr = FirstNonEmpty(zohoDoctor.NickNameArabic, zohoDoctor.NickNameAr),
                            GenderId = mappedGender,
                            Birthday = zohoDoctor.BirthDay ?? zohoDoctor.Birthday,
                            SpecialistId = await ResolveSpecialistIdAsync(FirstNonEmpty(zohoDoctor.SpecialityName, zohoDoctor.SpecializationName)),
                            SeniorityLevelId = await ResolveSeniorityLevelIdAsync(zohoDoctor.SeniorityLevel),
                            NationalityId = (zohoDoctor.NationalityId > 0 ? zohoDoctor.NationalityId : 1),
                            NationalId = FirstNonEmpty(zohoDoctor.NationalId2, zohoDoctor.NationalId),
                            SyndicateId = FirstNonEmpty(zohoDoctor.SyndicateId2, zohoDoctor.SyndicateId),
                            LicenseNumber = zohoDoctor.LicenseNumber,
                            StatusId = MapDoctorStageToStatusId(FirstNonEmpty(zohoDoctor.DoctorStage1, zohoDoctor.DoctorStage)),
                            ProfileStatus = 4,
                            CreatedDate = DateTime.UtcNow,
                            ZohoId = finalZohoId,
                            IsZohoDeleted = false,
                            DoctorInfo = zohoDoctor.DoctorInfo,
                            DoctorInfoAr = zohoDoctor.DoctorInfoArabic
                        };

                        await _doctorRepository.AddAsync(doctor);

                    }
                    else
                    {
                        isUpdatePath = true;

                        // ========== UPDATE EXISTING DOCTOR ==========
                        _logger.LogInformation("?? Doctor already exists, updating from Zoho. DoctorId: {DoctorId}, ZohoId: {ZohoId}",
                            doctor.Id, finalZohoId);

                        if (user == null)
                        {
                            user = await _userRepository.GetByIdAsync(doctor.UserId);
                        }

                        // Update User fields
                        if (user != null)
                        {
                            if (!string.IsNullOrWhiteSpace(phone) && user.Phone != phone)
                                user.Phone = phone;

                            if (!string.IsNullOrWhiteSpace(email))
                            {
                                bool emailDifferent = string.IsNullOrWhiteSpace(user.Email) ||
                                                      !string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase);
                                if (emailDifferent)
                                {
                                    var emailOwner = await _userRepository.GetAsync(u => u.Email == email && !u.Inactive && u.Id != user.Id);
                                    if (emailOwner == null)
                                        user.Email = email;
                                }
                            }

                            var nameCandidate = FirstNonEmpty(zohoDoctor.DoctorName, zohoDoctor.FullName, zohoDoctor.FullNameAlt,
                                ($"{zohoDoctor.FirstName} {zohoDoctor.LastName}").Trim());
                            if (!string.IsNullOrWhiteSpace(nameCandidate) && user.Name != nameCandidate)
                                user.Name = nameCandidate;
                        }

                    // Update Doctor fields
                    // Construct FullName: First_Name*Middle_Name*Last_Name
                    var firstName = zohoDoctor.FirstNameValue ?? "";
                    var middleName = zohoDoctor.MiddleName ?? "";
                    var lastName = zohoDoctor.LastName ?? "";
                    var constructedFullName = $"{firstName}*{middleName}*{lastName}".Trim('*');

                        if (!string.IsNullOrWhiteSpace(constructedFullName))
                            doctor.FullName = constructedFullName;
                        else
                        {
                            var fullNameUpd = FirstNonEmpty(zohoDoctor.FullName, zohoDoctor.FullNameAlt);
                            if (!string.IsNullOrWhiteSpace(fullNameUpd))
                                doctor.FullName = fullNameUpd.Replace(' ', '*');
                        }

                        // Construct FullNameAr: First_Name_Arabic*Middle_Name_Arabic*Last_Name_Arabic
                        var firstNameAr = zohoDoctor.FirstNameArabic ?? "";
                        var middleNameAr = zohoDoctor.MiddleNameArabic ?? "";
                        var lastNameAr = zohoDoctor.LastNameArabic ?? "";
                        var constructedFullNameAr = $"{firstNameAr}*{middleNameAr}*{lastNameAr}".Trim('*');

                        if (!string.IsNullOrWhiteSpace(constructedFullNameAr))
                            doctor.FullNameAr = constructedFullNameAr;
                        else
                        {
                            var fullNameArUpd = FirstNonEmpty(zohoDoctor.FullNameAr, zohoDoctor.FullNameArAlt);
                            if (!string.IsNullOrWhiteSpace(fullNameArUpd))
                                doctor.FullNameAr = fullNameArUpd.Replace(' ', '*');
                        }

                        // Update NickNames
                        var nickNameUpd = FirstNonEmpty(zohoDoctor.NickNameEnglish, zohoDoctor.NickName);
                        if (!string.IsNullOrWhiteSpace(nickNameUpd))
                            doctor.NickName = nickNameUpd;

                        var nickNameArUpd = FirstNonEmpty(zohoDoctor.NickNameArabic, zohoDoctor.NickNameAr);
                        if (!string.IsNullOrWhiteSpace(nickNameArUpd))
                            doctor.NickNameAr = nickNameArUpd;

                        int mappedGender = MapGenderId(FirstNonEmpty(zohoDoctor.GenderNameAlt, zohoDoctor.GenderName));
                        if (mappedGender > 0) doctor.GenderId = mappedGender;

                        var seniorityId = await ResolveSeniorityLevelIdAsync(zohoDoctor.SeniorityLevel);
                        if (seniorityId.HasValue) doctor.SeniorityLevelId = seniorityId.Value;

                        var specialistId = await ResolveSpecialistIdAsync(FirstNonEmpty(zohoDoctor.SpecialityName, zohoDoctor.SpecializationName));
                        if (specialistId.HasValue) doctor.SpecialistId = specialistId.Value;

                        var natIdFinal = FirstNonEmpty(zohoDoctor.NationalId2, zohoDoctor.NationalId);
                        if (!string.IsNullOrWhiteSpace(natIdFinal)) doctor.NationalId = natIdFinal;

                        var syndIdFinal = FirstNonEmpty(zohoDoctor.SyndicateId2, zohoDoctor.SyndicateId);
                        if (!string.IsNullOrWhiteSpace(syndIdFinal)) doctor.SyndicateId = syndIdFinal;

                        if (!string.IsNullOrWhiteSpace(zohoDoctor.LicenseNumber))
                            doctor.LicenseNumber = zohoDoctor.LicenseNumber;

                        if (!string.IsNullOrWhiteSpace(finalZohoId))
                            doctor.ZohoId = finalZohoId;

                        if (!string.IsNullOrWhiteSpace(zohoDoctor.Code) && string.IsNullOrWhiteSpace(doctor.Code))
                            doctor.Code = zohoDoctor.Code;

                    doctor.DoctorInfoAr = zohoDoctor.DoctorInfo;
                    doctor.DoctorInfoAr = zohoDoctor.DoctorInfoAr;

                        var createDoctorMappedStatusId = TryMapDoctorStageToStatusId(FirstNonEmpty(zohoDoctor.DoctorStage1, zohoDoctor.DoctorStage));
                        if (createDoctorMappedStatusId.HasValue)
                            doctor.StatusId = createDoctorMappedStatusId.Value;

                        doctor.UpdatedDate = DateTime.UtcNow;
                    }

                    // Step 4: Download all doctor images
                    var downloadedImages = await DownloadAllDoctorImagesAsync(finalZohoId, zohoDoctor);

                    // Save profile image (Record_Image) or keep existing/default
                    if (downloadedImages.ContainsKey("Record_Image"))
                    {
                        doctor.Image = downloadedImages["Record_Image"];
                    }
                    else if (string.IsNullOrWhiteSpace(doctor.Image))
                    {
                        doctor.Image = await GetOrCreateDefaultProfileImageAsync();
                    }

                    // Step 5: Create DoctorDocument entries for remaining images
                    if (downloadedImages.Count > 0)
                    {
                        // Commit doctor to database to guarantee ID available for CreateDoctorDocument
                        unitOfWork.Commit();

                        var userIdForDocs = user?.Id ?? doctor.UserId;

                        foreach (var img in downloadedImages)
                        {
                            if (img.Key == "Record_Image")
                                continue; // already used as profile image

                            var (legalDocTypeId, docOrder) = MapImageFieldToDocumentType(img.Key);
                            if (!legalDocTypeId.HasValue)
                                continue;

                            try
                            {
                                var docDto = new DTO.CreateDoctorDocumentDto
                                {
                                    LegalDocumentTypeId = legalDocTypeId.Value,
                                    DocumentOrder = docOrder
                                };

                                var result = await _doctorBLL.CreateDoctorDocument(
                                    docDto,
                                    userIdForDocs,
                                    img.Value,
                                    IsCSUser: true
                                );

                                if (result.Success)
                                {
                                    _logger.LogInformation("Saved document {FieldName} for doctor {DoctorId}", img.Key, doctor.Id);
                                }
                                else
                                {
                                    _logger.LogWarning("Failed to save document {FieldName} for doctor {DoctorId}: {Message}", img.Key, doctor.Id, result.Message);
                                }
                            }
                            catch (Exception docEx)
                            {
                                _logger.LogError(docEx, "Error saving document {FieldName} for doctor {DoctorId}", img.Key, doctor.Id);
                            }
                        }
                    }
                    else
                    {
                        // No images, but still need to commit doctor before SubSpecialists (for CREATE path)
                        if (!isUpdatePath && doctor.Id == 0)
                        {
                            unitOfWork.Commit();
                        }
                    }

                    // Step 6: SubSpecialists handling
                    // On update path: always clear old and recreate from latest Zoho list (or leave empty if no subspecialties).
                    if (isUpdatePath)
                    {
                        await CreateDoctorSubSpecialistsFromZohoAsync(doctor, zohoDoctor.Subspecialties ?? Enumerable.Empty<string>());
                    }
                    else if (zohoDoctor.Subspecialties != null && zohoDoctor.Subspecialties.Any())
                    {
                        await CreateDoctorSubSpecialistsFromZohoAsync(doctor, zohoDoctor.Subspecialties);
                    }

                    // Step 7: Save final changes
                    unitOfWork.Commit();

                    _logger.LogInformation("? Successfully created/updated doctor from Zoho. DoctorId: {DoctorId}, ZohoId: {ZohoId}",
                        doctor.Id, finalZohoId);

                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "? Error creating/updating doctor from Zoho. Mobile: {Mobile}",
                         mobile);
                    return false;
                }
            }

            /// <summary>
            /// Update an existing doctor from Zoho CRM (webhook UPDATE event)
            /// </summary>
            public async Task<bool> UpdateDoctorFromZohoAsync(string zohoId, string mobile = null)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(zohoId) && string.IsNullOrWhiteSpace(mobile))
                    {
                        _logger.LogWarning("UpdateDoctorFromZohoAsync called without zohoId or mobile");
                        return false;
                    }

                    // Step 1: Fetch complete data from Zoho
                    ZohoRegistrationDoctorDto zohoDoctor = null;
                    if (!string.IsNullOrWhiteSpace(zohoId))
                    {
                        zohoDoctor = await GetDoctorFromZohoByIdAsync(zohoId);
                    }

                    if (zohoDoctor == null)
                    {
                        _logger.LogWarning("Could not fetch doctor from Zoho. ZohoId: {ZohoId}, Mobile: {Mobile}",
                            zohoId, mobile);
                        return false;
                    }

                    // Step 2: Identify doctor in local database
                    Doctor doctor = null;
                    SalamTech.Core.Entities.User user = null;

                    var finalZohoId = zohoDoctor.Id ?? zohoId;
                    var phone = NormalizePhone(FirstNonEmpty(zohoDoctor.PhoneNumber, zohoDoctor.Mobile, zohoDoctor.Phone, mobile));
                    var email = string.IsNullOrWhiteSpace(zohoDoctor.Email) ? null : zohoDoctor.Email.Trim();

                    // Try to find by ZohoId first
                    if (!string.IsNullOrWhiteSpace(finalZohoId))
                    {
                        doctor = await _doctorRepository.GetAsync(d => d.ZohoId == finalZohoId);
                    }

                    // Fallback to Code
                    if (doctor == null && !string.IsNullOrWhiteSpace(zohoDoctor.Code))
                    {
                        doctor = await _doctorRepository.GetAsync(d => d.Code == zohoDoctor.Code);
                    }

                    // Fallback to email
                    if (doctor == null && !string.IsNullOrWhiteSpace(email))
                    {
                        user = await _userRepository.GetAsync(u => u.Email == email && !u.Inactive);
                        if (user != null)
                        {
                            doctor = await _doctorRepository.GetAsync(d => d.UserId == user.Id);
                        }
                    }

                    // Step 3: Create or Update
                    if (doctor == null)
                    {
                        // Create new doctor
                        _logger.LogInformation("Creating new doctor from Zoho. ZohoId: {ZohoId}", finalZohoId);

                        var pwd = string.IsNullOrWhiteSpace(zohoDoctor.Password) ? GenerateTempPassword(8) : zohoDoctor.Password;
                        var name = FirstNonEmpty(zohoDoctor.DoctorName, zohoDoctor.FullName, zohoDoctor.FullNameAlt,
                            ($"{zohoDoctor.FirstName} {zohoDoctor.LastName}").Trim());

                        var createResp = await _userBLL.Create(new DTO.CreateUserDto
                        {
                            Phone = phone,
                            Email = email,
                            Name = string.IsNullOrWhiteSpace(name) ? (phone ?? email ?? "User") : name,
                            Password = "123456",
                            UserTypeId = 2
                        }, true);

                        if (createResp == null || !createResp.Success || createResp.Data == null)
                        {
                            _logger.LogError("Failed to create user for doctor. ZohoId: {ZohoId}", finalZohoId);
                            return false;
                        }

                        user = await _userRepository.GetByIdAsync(createResp.Data.Id);
                        if (user == null)
                        {
                            _logger.LogError("Created user not found. ZohoId: {ZohoId}", finalZohoId);
                            return false;
                        }

                        int mappedGender = MapGenderId(FirstNonEmpty(zohoDoctor.GenderNameAlt, zohoDoctor.GenderName));
                        if (mappedGender <= 0) mappedGender = 1;

                        doctor = new Doctor
                        {
                            UserId = user.Id,
                            Code = Guid.NewGuid().ToString(),
                            FullName = FirstNonEmpty(zohoDoctor.FullName, zohoDoctor.FullNameAlt, name)?.Replace(' ', '*'),
                            FullNameAr = FirstNonEmpty(zohoDoctor.FullNameAr, zohoDoctor.FullNameArAlt)?.Replace(' ', '*'),
                            GenderId = mappedGender,
                            Birthday = zohoDoctor.BirthDay ?? zohoDoctor.Birthday,
                            SpecialistId = await ResolveSpecialistIdAsync(FirstNonEmpty(zohoDoctor.SpecialityName, zohoDoctor.SpecializationName)),
                            SeniorityLevelId = await ResolveSeniorityLevelIdAsync(zohoDoctor.SeniorityLevel),
                            NationalityId = (zohoDoctor.NationalityId > 0 ? zohoDoctor.NationalityId : 1),
                            NationalId = FirstNonEmpty(zohoDoctor.NationalId2, zohoDoctor.NationalId),
                            SyndicateId = FirstNonEmpty(zohoDoctor.SyndicateId2, zohoDoctor.SyndicateId),
                            LicenseNumber = zohoDoctor.LicenseNumber,
                            StatusId = MapDoctorStageToStatusId(zohoDoctor.DoctorStage),
                            ProfileStatus = 4,
                            CreatedDate = DateTime.UtcNow,
                            ZohoId = finalZohoId,
                            IsZohoDeleted = false,
                            Image = await GetOrCreateDefaultProfileImageAsync()
                        };

                        await _doctorRepository.AddAsync(doctor);
                    }
                    else
                    {
                        // Update existing doctor
                        _logger.LogInformation("Updating existing doctor from Zoho. DoctorId: {DoctorId}, ZohoId: {ZohoId}",
                            doctor.Id, finalZohoId);

                        if (user == null)
                        {
                            user = await _userRepository.GetByIdAsync(doctor.UserId);
                        }

                        // Update User fields
                        if (user != null)
                        {
                            if (!string.IsNullOrWhiteSpace(phone) && user.Phone != phone)
                                user.Phone = phone;

                            if (!string.IsNullOrWhiteSpace(email))
                            {
                                bool emailDifferent = string.IsNullOrWhiteSpace(user.Email) ||
                                                      !string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase);
                                if (emailDifferent)
                                {
                                    var emailOwner = await _userRepository.GetAsync(u => u.Email == email && !u.Inactive && u.Id != user.Id);
                                    if (emailOwner == null)
                                        user.Email = email;
                                }
                            }

                            var nameCandidate = FirstNonEmpty(zohoDoctor.DoctorName, zohoDoctor.FullName, zohoDoctor.FullNameAlt,
                                ($"{zohoDoctor.FirstName} {zohoDoctor.LastName}").Trim());
                            if (!string.IsNullOrWhiteSpace(nameCandidate) && user.Name != nameCandidate)
                                user.Name = nameCandidate;
                        }

                        // Update Doctor fields
                        var fullNameUpd = FirstNonEmpty(zohoDoctor.FullName, zohoDoctor.FullNameAlt);
                        if (!string.IsNullOrWhiteSpace(fullNameUpd))
                            doctor.FullName = fullNameUpd.Replace(' ', '*');

                        var fullNameArUpd = FirstNonEmpty(zohoDoctor.FullNameAr, zohoDoctor.FullNameArAlt);
                        if (!string.IsNullOrWhiteSpace(fullNameArUpd))
                            doctor.FullNameAr = fullNameArUpd.Replace(' ', '*');

                        int mappedGender = MapGenderId(FirstNonEmpty(zohoDoctor.GenderNameAlt, zohoDoctor.GenderName));
                        if (mappedGender > 0) doctor.GenderId = mappedGender;

                        var seniorityId = await ResolveSeniorityLevelIdAsync(zohoDoctor.SeniorityLevel);
                        if (seniorityId.HasValue) doctor.SeniorityLevelId = seniorityId.Value;

                        var specialistId = await ResolveSpecialistIdAsync(FirstNonEmpty(zohoDoctor.SpecialityName, zohoDoctor.SpecializationName));
                        if (specialistId.HasValue) doctor.SpecialistId = specialistId.Value;

                        var natIdFinal = FirstNonEmpty(zohoDoctor.NationalId2, zohoDoctor.NationalId);
                        if (!string.IsNullOrWhiteSpace(natIdFinal)) doctor.NationalId = natIdFinal;

                        var syndIdFinal = FirstNonEmpty(zohoDoctor.SyndicateId2, zohoDoctor.SyndicateId);
                        if (!string.IsNullOrWhiteSpace(syndIdFinal)) doctor.SyndicateId = syndIdFinal;

                        if (!string.IsNullOrWhiteSpace(zohoDoctor.LicenseNumber))
                            doctor.LicenseNumber = zohoDoctor.LicenseNumber;

                        if (!string.IsNullOrWhiteSpace(finalZohoId))
                            doctor.ZohoId = finalZohoId;

                        var updatedMappedStatusId = TryMapDoctorStageToStatusId(FirstNonEmpty(zohoDoctor.DoctorStage1, zohoDoctor.DoctorStage));
                        if (updatedMappedStatusId.HasValue)
                            doctor.StatusId = updatedMappedStatusId.Value;

                        doctor.UpdatedDate = DateTime.UtcNow;
                    }

                    // Step 4: Download profile image
                    var imagePath = await TryDownloadBestProfileImageAsync(zohoDoctor);
                    if (!string.IsNullOrWhiteSpace(imagePath))
                        doctor.Image = imagePath;

                    // Step 5: Download documents
                    await SaveDoctorDocumentsFromZohoAsync(doctor, zohoDoctor);

                    // Step 6: Save changes
                    unitOfWork.Commit();

                    _logger.LogInformation("Successfully updated doctor from Zoho. DoctorId: {DoctorId}, ZohoId: {ZohoId}",
                        doctor.Id, finalZohoId);

                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating doctor from Zoho. ZohoId: {ZohoId}, Mobile: {Mobile}",
                        zohoId, mobile);
                    return false;
                }
            }

            public async Task<string> RefreshAccessTokenAsync()
            {
                return await _zohoTokenService.ForceRefreshAsync();
            }

            // ===================== Doctor Image Upload (Public) =====================

            /// <summary>
            /// Loads a doctor by Code from DB, builds blob image URLs, and uploads each to Zoho Attachments.
            /// Returns (uploaded, failed, detail lines) for diagnostic use.
            /// </summary>
            public async Task<(int Uploaded, int Failed, List<string> Details)> UploadDoctorImagesByCodeAsync(string doctorCode, string zohoContactId)
            {
                var details = new List<string>();
                int uploaded = 0, failed = 0;

                var doctor = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .Include(d => d.DoctorCertificates)
                    .FirstOrDefaultAsync(d => d.Code == doctorCode);

                if (doctor == null)
                {
                    details.Add($"Doctor with Code='{doctorCode}' not found in DB.");
                    return (0, 0, details);
                }

                var nationalIdDocs  = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 1).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                var syndicateDocs   = doctor.DoctorDocuments?.Where(d => d.LegalDocumentType?.Name?.Contains("Syndicate") == true).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                var licenseDocs     = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 3).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                var formDocs        = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 5).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                var approvalDocs    = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 6).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();

                var imagesToUpload = new List<(string Url, string Field)>();

                void AddIfNotEmpty(string raw, string field)
                {
                    var url = ImagePathHelper.ToBlobImageUrl(raw);
                    if (!string.IsNullOrWhiteSpace(url))
                        imagesToUpload.Add((url, field));
                    else
                        details.Add($"SKIP {field}: raw='{raw ?? "<null>"}' → empty after ToBlobImageUrl");
                }

                AddIfNotEmpty(doctor.Image, "Record_Image");

                var sortedCerts = doctor.DoctorCertificates?
                    .OrderByDescending(c => c.CreatedDate).ToList() ?? new List<DoctorCertificate>();
                for (int i = 0; i < sortedCerts.Count; i++)
                {
                    var certField = i == 0 ? "Certificate_Photo" : $"Certificate_Photo{i + 1}";
                    AddIfNotEmpty(sortedCerts[i].CertificateUrl, certField);
                }

                AddIfNotEmpty(nationalIdDocs.ElementAtOrDefault(0)?.DocumentUrl, "National_Id_Photo1");
                AddIfNotEmpty(nationalIdDocs.ElementAtOrDefault(1)?.DocumentUrl, "National_Id_Photo2");
                AddIfNotEmpty(syndicateDocs.FirstOrDefault()?.DocumentUrl, "Syndicate_Id_Photo");

                for (int i = 0; i < licenseDocs.Count; i++)
                    AddIfNotEmpty(licenseDocs[i].DocumentUrl, $"Medical_License_Photo_{i + 1}");

                AddIfNotEmpty(formDocs.FirstOrDefault()?.DocumentUrl, "Form");
                AddIfNotEmpty(approvalDocs.FirstOrDefault()?.DocumentUrl, "Approvel");

                details.Add($"Doctor '{doctorCode}' → ZohoId='{zohoContactId}'. Images to upload: {imagesToUpload.Count}");
                foreach (var (url, field) in imagesToUpload)
                    details.Add($"  QUEUE {field}: {url}");

                foreach (var (url, field) in imagesToUpload)
                {
                    try
                    {
                        var ok = await UploadImageAttachmentAsync(DoctorsEndpoint, zohoContactId, url, field);
                        if (ok) { uploaded++; details.Add($"  OK    {field}"); }
                        else    { failed++;   details.Add($"  FAIL  {field}: upload returned false"); }
                    }
                    catch (Exception ex)
                    {
                        failed++;
                        details.Add($"  ERROR {field}: {ex.Message}");
                    }

                    await Task.Delay(300);
                }

                details.Add($"Done: Uploaded={uploaded}, Failed={failed}");
                return (uploaded, failed, details);
            }

            // ===================== Image Upload Methods =====================

            /// <summary>
            /// Extract Zoho Contact ID from upsert response
            /// </summary>
            private string ExtractZohoContactIdFromResponse(string responseContent)
            {
                try
                {
                    using var doc = JsonDocument.Parse(responseContent);
                    if (doc.RootElement.TryGetProperty("data", out var dataArray) && dataArray.ValueKind == JsonValueKind.Array)
                    {
                        var firstItem = dataArray[0];
                        if (firstItem.TryGetProperty("details", out var details))
                        {
                            if (details.TryGetProperty("id", out var idProp))
                                return idProp.GetString();
                        }
                        if (firstItem.TryGetProperty("id", out var directId))
                            return directId.GetString();
                    }
                    return null;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to extract Zoho Contact ID from response: {Response}", responseContent);
                    return null;
                }
            }

            /// <summary>
            /// Upload all doctor images to Zoho CRM using Attachments API
            /// </summary>
            public async Task UploadDoctorImagesAsync(string zohoContactId, ZohoRegistrationDoctorDto doctor)
            {
                try
                {
                    var imagesToUpload = new List<(string Url, string FieldName)>();

                    // Profile Image
                    if (!string.IsNullOrEmpty(doctor.Image?.ToString()))
                        imagesToUpload.Add((doctor.Image.ToString(), "Record_Image"));

                    // Certificate Photos (up to 3 — Certificate_Photo, Certificate_Photo2, Certificate_Photo3)
                    var certPhotoObjects = new (object Value, string Field)[]
                    {
                        (doctor.CertificatePhoto,  "Certificate_Photo"),
                        (doctor.CertificatePhoto2, "Certificate_Photo2"),
                        (doctor.CertificatePhoto3, "Certificate_Photo3"),
                    };
                    foreach (var (cpVal, cpField) in certPhotoObjects)
                    {
                        var cpUrl = cpVal?.ToString();
                        if (!string.IsNullOrWhiteSpace(cpUrl))
                            imagesToUpload.Add((cpUrl, cpField));
                    }

                    // National ID Photos
                    if (!string.IsNullOrEmpty(doctor.NationalIdPhoto1?.ToString()))
                        imagesToUpload.Add((doctor.NationalIdPhoto1.ToString(), "National_Id_Photo1"));
                    if (!string.IsNullOrEmpty(doctor.NationalIdPhoto2?.ToString()))
                        imagesToUpload.Add((doctor.NationalIdPhoto2.ToString(), "National_Id_Photo2"));

                    // Backward compatibility if only URL list is populated
                    if (doctor.NationalIdPhotoUrls != null && doctor.NationalIdPhotoUrls.Any())
                    {
                        if (!string.IsNullOrWhiteSpace(doctor.NationalIdPhotoUrls.ElementAtOrDefault(0)))
                            imagesToUpload.Add((doctor.NationalIdPhotoUrls[0], "National_Id_Photo1"));
                        if (!string.IsNullOrWhiteSpace(doctor.NationalIdPhotoUrls.ElementAtOrDefault(1)))
                            imagesToUpload.Add((doctor.NationalIdPhotoUrls[1], "National_Id_Photo2"));
                    }

                    // Syndicate ID Photo
                    if (!string.IsNullOrEmpty(doctor.SyndicateIdPhoto?.ToString()))
                        imagesToUpload.Add((doctor.SyndicateIdPhoto.ToString(), "Syndicate_Id_Photo"));

                    // Clinic License Photos
                    if (doctor.ClinicLicensePhoto != null && doctor.ClinicLicensePhoto.Any())
                    {
                        foreach (var img in doctor.ClinicLicensePhoto.Where(i => !string.IsNullOrWhiteSpace(i?.DownloadUrl)))
                            imagesToUpload.Add((img.DownloadUrl, "Clinic_License_Photo"));
                    }

                    // Medical License Photos - Upload all images in each list
                    if (doctor.MedicalLicensePhoto1 != null && doctor.MedicalLicensePhoto1.Any())
                    {
                        foreach (var img in doctor.MedicalLicensePhoto1)
                            imagesToUpload.Add((img.DownloadUrl, "Medical_License_Photo"));
                    }
                    if (doctor.MedicalLicensePhoto2 != null && doctor.MedicalLicensePhoto2.Any())
                    {
                        foreach (var img in doctor.MedicalLicensePhoto2)
                            imagesToUpload.Add((img.DownloadUrl, "Medical_License_Photo"));
                    }
                    if (doctor.MedicalLicensePhoto3 != null && doctor.MedicalLicensePhoto3.Any())
                    {
                        foreach (var img in doctor.MedicalLicensePhoto3)
                            imagesToUpload.Add((img.DownloadUrl, "Medical_License_Photo"));
                    }
                    if (doctor.MedicalLicensePhoto4 != null && doctor.MedicalLicensePhoto4.Any())
                    {
                        foreach (var img in doctor.MedicalLicensePhoto4)
                            imagesToUpload.Add((img.DownloadUrl, "Medical_License_Photo"));
                    }

                    // Form and Approvel
                    if (!string.IsNullOrEmpty(doctor.Form?.ToString()))
                        imagesToUpload.Add((doctor.Form.ToString(), "Form"));
                    if (!string.IsNullOrEmpty(doctor.Approval?.ToString()))
                        imagesToUpload.Add((doctor.Approval.ToString(), "Approvel"));

                    if (doctor.FormUrls != null && doctor.FormUrls.Any())
                    {
                        foreach (var url in doctor.FormUrls.Where(u => !string.IsNullOrWhiteSpace(u)))
                            imagesToUpload.Add((url, "Form"));
                    }
                    if (doctor.ApprovalUrls != null && doctor.ApprovalUrls.Any())
                    {
                        foreach (var url in doctor.ApprovalUrls.Where(u => !string.IsNullOrWhiteSpace(u)))
                            imagesToUpload.Add((url, "Approvel"));
                    }

                    // Log all image URLs before uploading
                    _logger.LogInformation(
                        "UploadDoctorImagesAsync: DoctorCode={DoctorCode}, ZohoId={ZohoId}, TotalImages={Count}. Fields: [{Fields}]",
                        doctor.DoctorCode, zohoContactId, imagesToUpload.Count,
                        string.Join(", ", imagesToUpload.Select(x => $"{x.FieldName}={x.Url ?? "<null>"}")));

                    if (imagesToUpload.Count == 0)
                    {
                        _logger.LogWarning("No images to upload for doctor {DoctorCode}. Profile={Profile}, NatID1={Nat1}, NatID2={Nat2}, Syndicate={Syn}",
                            doctor.DoctorCode,
                            doctor.Image ?? "<null>",
                            doctor.NationalIdPhoto1?.ToString() ?? "<null>",
                            doctor.NationalIdPhoto2?.ToString() ?? "<null>",
                            doctor.SyndicateIdPhoto?.ToString() ?? "<null>");
                    }

                    // Upload each image with delay to avoid rate limiting
                    int imageCount = 0;
                    int uploadedCount = 0;
                    int failedCount = 0;
                    foreach (var (imageUrl, fieldName) in imagesToUpload)
                    {
                        try
                        {
                            var uploaded = await UploadImageAttachmentAsync(zohoContactId, imageUrl, fieldName);
                            imageCount++;

                            if (uploaded)
                            {
                                uploadedCount++;
                                _logger.LogInformation("Uploaded {FieldName} ({Current}/{Total}) for doctor {DoctorCode}",
                                    fieldName, imageCount, imagesToUpload.Count, doctor.DoctorCode);
                            }
                            else
                            {
                                failedCount++;
                                _logger.LogWarning("Skipped/failed upload for {FieldName} ({Current}/{Total}) for doctor {DoctorCode}",
                                    fieldName, imageCount, imagesToUpload.Count, doctor.DoctorCode);
                            }

                            // Small delay between image uploads (except last one)
                            if (imageCount < imagesToUpload.Count)
                            {
                                await Task.Delay(TimeSpan.FromMilliseconds(500));
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Failed to upload {FieldName} for doctor {DoctorCode}", fieldName, doctor.DoctorCode);
                        }
                    }

                    _logger.LogInformation("Doctor image upload completed for {DoctorCode}. Total={Total}, Uploaded={Uploaded}, Failed={Failed}",
                        doctor.DoctorCode, imagesToUpload.Count, uploadedCount, failedCount);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error uploading images for doctor {DoctorCode}", doctor.DoctorCode);
                }
            }

            private async Task<(byte[] Bytes, string FileName, string ContentType)> DownloadImageBytesAsync(string imageUrl)
            {
                if (string.IsNullOrWhiteSpace(imageUrl))
                    return (null, null, null);

                var normalizedUrl = ImagePathHelper.ToBlobImageUrl(imageUrl);
                if (!Uri.TryCreate(normalizedUrl, UriKind.Absolute, out var imageUri))
                {
                    _logger.LogWarning("?? Invalid image URL: {Url}", imageUrl);
                    return (null, null, null);
                }

                using var imageClient = _httpClientFactory.CreateClient();
                imageClient.Timeout = TimeSpan.FromSeconds(30);

                var response = await imageClient.GetAsync(imageUri, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("?? Failed to download image from blob URL: {Url}, Status: {StatusCode}", normalizedUrl, response.StatusCode);
                    return (null, null, null);
                }

                var bytes = await response.Content.ReadAsByteArrayAsync();
                if (bytes == null || bytes.Length == 0)
                {
                    _logger.LogWarning("?? Empty image content from URL: {Url}", normalizedUrl);
                    return (null, null, null);
                }

                var fileName = Path.GetFileName(imageUri.LocalPath);
                if (string.IsNullOrWhiteSpace(fileName))
                    fileName = $"{Guid.NewGuid()}.jpg";

                var contentType = response.Content.Headers.ContentType?.MediaType;
                if (string.IsNullOrWhiteSpace(contentType))
                    contentType = GuessContentType(Path.GetExtension(fileName));

                return (bytes, fileName, contentType);
            }

            /// <summary>
            /// Upload a single image to Zoho CRM Attachments (Related List)
            /// Uses the Attachments API to add files to the Attachments tab
            /// </summary>
            private async Task<bool> UploadImageAttachmentAsync(string zohoContactId, string imageUrl, string fieldApiName)
            {
                return await UploadImageAttachmentAsync(DoctorsEndpoint, zohoContactId, imageUrl, fieldApiName);
            }

            /// <summary>
            /// Upload a single image to Zoho CRM Attachments for any module record.
            /// Strategy:
            ///   1. Try Zoho "attach by URL" API (POST .../Attachments?attachmentUrl=...) — Zoho downloads directly from Azure Blob.
            ///   2. If that fails, fall back to downloading bytes locally and multipart-uploading to Zoho.
            /// </summary>
            private async Task<bool> UploadImageAttachmentAsync(string moduleApiName, string recordId, string imageUrl, string fieldApiName)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(imageUrl))
                    {
                        _logger.LogDebug("No image URL for {FieldName}", fieldApiName);
                        return true;
                    }

                    if (string.IsNullOrWhiteSpace(moduleApiName) || string.IsNullOrWhiteSpace(recordId))
                    {
                        _logger.LogWarning("Missing moduleApiName or recordId for uploading {FieldName}", fieldApiName);
                        return false;
                    }

                    // Ensure full Azure Blob HTTPS URL
                    var blobUrl = ImagePathHelper.ToBlobImageUrl(imageUrl);
                    if (string.IsNullOrWhiteSpace(blobUrl) || !Uri.TryCreate(blobUrl, UriKind.Absolute, out _))
                    {
                        _logger.LogWarning("Invalid/non-absolute blob URL for {FieldName}: raw='{Raw}' resolved='{Resolved}'", fieldApiName, imageUrl, blobUrl);
                        return false;
                    }

                    _logger.LogInformation("Uploading {FieldName} to Zoho Attachments. Module={Module}, RecordId={RecordId}, BlobUrl={Url}",
                        fieldApiName, moduleApiName, recordId, blobUrl);

                    using var client = await GetAuthenticatedHttpClientAsync();
                    var attachUrl = BuildApiUrl($"{moduleApiName}/{recordId}/Attachments");

                    // ── Strategy 1: Zoho downloads directly from our public Azure Blob URL ──
                    var attachByUrlEndpoint = $"{attachUrl}?attachmentUrl={Uri.EscapeDataString(blobUrl)}";
                    _logger.LogInformation("Strategy 1 (attachmentUrl): POST {Endpoint}", attachByUrlEndpoint);

                    var urlResponse = await client.PostAsync(attachByUrlEndpoint, null);
                    var urlResponseBody = await urlResponse.Content.ReadAsStringAsync();

                    if (urlResponse.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("Strategy 1 succeeded for {FieldName}. Response: {Response}",
                            fieldApiName, urlResponseBody.Length > 200 ? urlResponseBody.Substring(0, 200) + "..." : urlResponseBody);
                        return true;
                    }

                    _logger.LogWarning("Strategy 1 failed for {FieldName} (Status={Status}, Body={Body}). Falling back to multipart upload.",
                        fieldApiName, urlResponse.StatusCode,
                        urlResponseBody.Length > 300 ? urlResponseBody.Substring(0, 300) + "..." : urlResponseBody);

                    // ── Strategy 2: Download bytes from blob then POST multipart to Zoho ──
                    var (imageBytes, fileName, contentType) = await DownloadImageBytesAsync(blobUrl);
                    if (imageBytes == null || imageBytes.Length == 0)
                    {
                        _logger.LogWarning("Strategy 2 failed: cannot download bytes from {Url} for {FieldName}", blobUrl, fieldApiName);
                        return false;
                    }

                    string timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
                    string uniqueId = Guid.NewGuid().ToString().Substring(0, 8);
                    string extension = Path.GetExtension(fileName);
                    string attachmentFileName = $"{fieldApiName}_{timestamp}_{uniqueId}{extension}";

                    _logger.LogInformation("Strategy 2 (multipart): Size={SizeKB}KB, ContentType={ContentType}, FileName={FileName}",
                        imageBytes.Length / 1024, contentType, attachmentFileName);

                    using var form = new MultipartFormDataContent();
                    var fileContent = new ByteArrayContent(imageBytes);
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                    form.Add(fileContent, "file", attachmentFileName);

                    // Re-create authenticated client (previous one may have been disposed)
                    using var client2 = await GetAuthenticatedHttpClientAsync();
                    var multipartResponse = await client2.PostAsync(attachUrl, form);
                    var multipartBody = await multipartResponse.Content.ReadAsStringAsync();

                    if (multipartResponse.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("Strategy 2 succeeded for {FieldName}. Response: {Response}",
                            fieldApiName, multipartBody.Length > 200 ? multipartBody.Substring(0, 200) + "..." : multipartBody);
                        return true;
                    }

                    _logger.LogWarning("Strategy 2 also failed for {FieldName}. Status={Status}, Body={Body}",
                        fieldApiName, multipartResponse.StatusCode,
                        multipartBody.Length > 500 ? multipartBody.Substring(0, 500) + "..." : multipartBody);
                    return false;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error uploading {FieldName} to Attachments for {Module}/{RecordId}", fieldApiName, moduleApiName, recordId);
                    return false;
                }
            }

            /// <summary>
            /// Guess content type from file extension
            /// </summary>
            private string GuessContentType(string extension)
            {
                if (string.IsNullOrWhiteSpace(extension)) return "application/octet-stream";

                var ext = extension.ToLowerInvariant();
                if (ext == ".jpg" || ext == ".jpeg") return "image/jpeg";
                if (ext == ".png") return "image/png";
                if (ext == ".gif") return "image/gif";
                if (ext == ".webp") return "image/webp";
                if (ext == ".bmp") return "image/bmp";
                if (ext == ".pdf") return "application/pdf";
                return "application/octet-stream";
            }

        
            /// <summary>
            /// Extract English part only from bilingual strings like "Egypt /مصر"
            /// </summary>
            private string ExtractEnglishPart(string value)
            {
                if (string.IsNullOrWhiteSpace(value)) return value;

                // Values like "Male/ذكر" or "Dermatology/جلدية" — English part is before '/'.
                var slashIndex = value.IndexOf('/');
                if (slashIndex > 0)
                {
                    var englishPart = value.Substring(0, slashIndex).Trim();
                    if (!string.IsNullOrWhiteSpace(englishPart))
                        return englishPart;
                }

                return value.Trim();
            }

            /// <summary>
            /// Extracts the Arabic part from a bilingual string like "Saturday / السبت" → "السبت".
            /// Returns null when no '/' separator is present.
            /// </summary>
            private string ExtractArabicPart(string value)
            {
                if (string.IsNullOrWhiteSpace(value)) return null;

                var slashIndex = value.IndexOf('/');
                if (slashIndex >= 0 && slashIndex < value.Length - 1)
                {
                    var arabicPart = value.Substring(slashIndex + 1).Trim();
                    if (!string.IsNullOrWhiteSpace(arabicPart))
                        return arabicPart;
                }

                return null;
            }

            /// <summary>
            /// Resolve Country ID by matching English name only
            /// </summary>
            private async Task<int?> ResolveCountryIdByNameAsync(string countryName)
            {
                if (string.IsNullOrWhiteSpace(countryName))
                    return null;

                var englishName = ExtractEnglishPart(countryName);
                var normalizedEnglishName = englishName.Trim().ToLower();
                var country = await _countryRepository.GetAsync(c => 
                    !c.Inactive && c.Name != null && c.Name.ToLower() == normalizedEnglishName);
                
                return country?.Id;
            }

            /// <summary>
            /// Resolve Gender ID by matching English name only
            /// </summary>
            private async Task<int?> ResolveGenderIdByNameAsync(string genderName)
            {
                if (string.IsNullOrWhiteSpace(genderName))
                    return null;

                var englishName = ExtractEnglishPart(genderName);
                var normalizedEnglishName = englishName.Trim().ToLower();
                var gender = await _genderRepository.GetAsync(g => 
                    !g.Inactive && g.Name != null && g.Name.ToLower() == normalizedEnglishName);
                
                return gender?.Id;
            }

            /// <summary>
            /// Resolve Seniority Level ID by matching English name only
            /// </summary>
            private async Task<int?> ResolveSeniorityLevelIdByNameAsync(string seniorityName)
            {
                if (string.IsNullOrWhiteSpace(seniorityName))
                    return null;

                var englishName = ExtractEnglishPart(seniorityName);
                var normalizedEnglishName = englishName.Trim().ToLower();
                var seniorityLevel = await _seniorityLevelRepository.GetAsync(sl => 
                    !sl.Inactive && sl.Name != null && sl.Name.ToLower() == normalizedEnglishName);
                
                return seniorityLevel?.Id;
            }

            /// <summary>
            /// Resolve Specialty ID by matching English name only
            /// </summary>
            private async Task<int?> ResolveSpecialtyIdByNameAsync(string specialtyName)
            {
                if (string.IsNullOrWhiteSpace(specialtyName))
                    return null;

                var englishName = ExtractEnglishPart(specialtyName);
                var normalizedEnglishName = englishName.Trim().ToLower();
                var specialist = await _specialistRepository.GetAsync(s => 
                    !s.Inactive && s.Name != null && s.Name.ToLower() == normalizedEnglishName);
                
                return specialist?.Id;
            }

        // ═══════════════════════════════════════════════════════════
        // ═══════════════════════════════════════════════════════════
        // PULL  —  Zoho CustomModule7 → local DoctorWorkingDay/Time
        // ═══════════════════════════════════════════════════════════

        public async Task<int> ImportSchedulesFromZohoModule7Async()
        {
            int successCount = 0;
            int failCount    = 0;

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            const string fields = "id,Code,Name,Day,DateFrom,DateTo,Fees,Follow_Up_Fees,Max_No_Of_Patients,Clinic,Doctor,Service";
            string pageToken    = null;
            bool moreRecords    = true;

            try
            {
                while (moreRecords)
                {
                    var url = BuildApiUrl($"{ScheduleRegistrationEndpoint}?per_page=200&fields={fields}"
                                         + (pageToken != null ? $"&page_token={pageToken}" : ""));

                    var response = await client.GetAsync(url);
                    var body     = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("Zoho GET CustomModule7 failed — Status:{S}, Body:{B}",
                            response.StatusCode, body);
                        break;
                    }

                    using var doc = JsonDocument.Parse(body);
                    var root = doc.RootElement;

                    if (!root.TryGetProperty("data", out var dataArr) || dataArr.GetArrayLength() == 0)
                    {
                        moreRecords = false;
                        break;
                    }

                    foreach (var item in dataArr.EnumerateArray())
                    {
                        try
                        {
                            var ok = await UpsertScheduleFromZohoRecordAsync(item);
                            if (ok) successCount++; else failCount++;
                        }
                        catch (Exception ex)
                        {
                            failCount++;
                            _logger.LogError(ex, "Error processing Zoho schedule record Id={Id}",
                                item.TryGetProperty("id", out var idP) ? idP.GetString() : "?");
                        }
                    }

                    // pagination
                    if (root.TryGetProperty("info", out var info))
                    {
                        moreRecords = info.TryGetProperty("more_records", out var mr) && mr.GetBoolean();
                        pageToken   = info.TryGetProperty("next_page_token", out var npt)
                            ? npt.GetString() : null;
                    }
                    else
                    {
                        moreRecords = false;
                    }
                }

                _logger.LogInformation(
                    "ImportSchedulesFromZohoModule7 done — success={S}, fail={F}", successCount, failCount);
                return successCount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error in ImportSchedulesFromZohoModule7Async");
                return successCount;
            }
        }

        private async Task<bool> UpsertScheduleFromZohoRecordAsync(JsonElement item)
        {
            // ── Read raw fields ────────────────────────────────────────────────
            var zohoId   = item.TryGetProperty("id",   out var idP)   ? idP.GetString()   : null;
            // "Name" holds Max No Of Patients in CustomModule7 — the schedule's real key is "Code"
            var nameRaw  = item.TryGetProperty("Name", out var nameP) && nameP.ValueKind == JsonValueKind.String ? nameP.GetString() : null;
            var name     = item.TryGetProperty("Code", out var codeP) && codeP.ValueKind == JsonValueKind.String ? codeP.GetString()?.Trim() : null;

            if (string.IsNullOrWhiteSpace(zohoId))
            {
                _logger.LogWarning("Zoho schedule record missing id — skipped");
                return false;
            }

            // Fees
            decimal fees        = item.TryGetProperty("Fees",           out var feesP) && feesP.ValueKind == JsonValueKind.Number
                                  ? feesP.GetDecimal() : 0m;
            decimal? followUp   = item.TryGetProperty("Follow_Up_Fees", out var fuP) && fuP.ValueKind == JsonValueKind.Number
                                  ? fuP.GetDecimal() : (decimal?)null;
            int? maxPatients    = item.TryGetProperty("Max_No_Of_Patients", out var mpP) && mpP.ValueKind == JsonValueKind.Number
                                  ? mpP.GetInt32()
                                  : int.TryParse(nameRaw, out var mpFromName) ? mpFromName : (int?)null;

            // DateFrom → TimeFrom  /  DateTo → TimeTo
            TimeSpan timeFrom = TimeSpan.Zero;
            TimeSpan timeTo   = TimeSpan.Zero;
            DateTime? workingDate = null;

            if (item.TryGetProperty("DateFrom", out var dfP) && dfP.ValueKind == JsonValueKind.String)
            {
                if (DateTime.TryParse(dfP.GetString(), out var dt))
                {
                    workingDate = dt.Date;
                    timeFrom    = dt.TimeOfDay;
                }
            }
            if (item.TryGetProperty("DateTo", out var dtP) && dtP.ValueKind == JsonValueKind.String)
            {
                if (DateTime.TryParse(dtP.GetString(), out var dt2))
                    timeTo = dt2.TimeOfDay;
            }

            // Clinic lookup → HealthEntityId via ZohoRecordId
            int? healthEntityId = null;
            if (item.TryGetProperty("Clinic", out var clinicProp) && clinicProp.ValueKind == JsonValueKind.Object)
            {
                var clinicZohoId = clinicProp.TryGetProperty("id", out var cId) ? cId.GetString() : null;
                if (!string.IsNullOrWhiteSpace(clinicZohoId))
                {
                    var clinic = await _healthEntityRepository
                        .Where(h => h.ZohoRecordId == clinicZohoId)
                        .Select(h => new { h.Id })
                        .FirstOrDefaultAsync();
                    healthEntityId = clinic?.Id;
                }
            }

            // Doctor lookup → DoctorId via ZohoId
            int? doctorId = null;
            if (item.TryGetProperty("Doctor", out var doctorProp) && doctorProp.ValueKind == JsonValueKind.Object)
            {
                var doctorZohoId = doctorProp.TryGetProperty("id", out var dId) ? dId.GetString() : null;
                if (!string.IsNullOrWhiteSpace(doctorZohoId))
                {
                    var doctor = await _doctorRepository
                        .Where(d => d.ZohoId == doctorZohoId)
                        .Select(d => new { d.Id })
                        .FirstOrDefaultAsync();
                    doctorId = doctor?.Id;
                }
            }

            // Day → bilingual → DayId
            int? dayId = null;
            if (item.TryGetProperty("Day", out var dayProp) && dayProp.ValueKind == JsonValueKind.String)
            {
                var dayBilingual = dayProp.GetString();
                var dayEn = ExtractEnglishPart(dayBilingual);
                var dayAr = ExtractArabicPart(dayBilingual);
                var day = await _dayRepository
                    .Where(d => d.Name == dayEn || (dayAr != null && d.NameAr == dayAr))
                    .Select(d => new { d.Id })
                    .FirstOrDefaultAsync();
                dayId = day?.Id;
            }

            // Service → MedicalExaminationTypeId (optional)
            int? medExamTypeId = null;
            if (item.TryGetProperty("Service", out var svcProp) && svcProp.ValueKind == JsonValueKind.String)
            {
                var svcEn = ExtractEnglishPart(svcProp.GetString());
                var svcAr = ExtractArabicPart(svcProp.GetString());
                var met = await _medicalExaminationTypeRepository
                    .Where(m => m.Name == svcEn || (svcAr != null && m.NameAr == svcAr))
                    .Select(m => new { m.Id })
                    .FirstOrDefaultAsync();
                medExamTypeId = met?.Id;
            }

            // ── Find existing DoctorWorkingDayTime ─────────────────────────────
            DoctorWorkingDayTime existing = null;

            // 1st priority: by ZohoScheduleId
            if (!string.IsNullOrWhiteSpace(zohoId))
                existing = await _doctorWorkingDayTimeRepository
                    .Where(t => t.ZohoScheduleId == zohoId)
                    .FirstOrDefaultAsync();

            // 2nd priority: by Code (Name field)
            if (existing == null && !string.IsNullOrWhiteSpace(name))
                existing = await _doctorWorkingDayTimeRepository
                    .Where(t => t.Code == name)
                    .FirstOrDefaultAsync();

            if (existing != null)
            {
                // ── UPDATE ────────────────────────────────────────────────────
                existing.TimeFrom         = timeFrom;
                existing.TimeTo           = timeTo;
                existing.Fees             = fees;
                existing.FollowUp_Fees    = followUp;
                existing.MaxNoOfPatients  = maxPatients;
                if (!string.IsNullOrWhiteSpace(name))
                    existing.Code         = name;
                existing.ZohoScheduleId   = zohoId;
                unitOfWork.Commit();

                _logger.LogInformation("Updated DoctorWorkingDayTime Id={Id} from Zoho Id={ZId}", existing.Id, zohoId);
                return true;
            }

            // ── CREATE ────────────────────────────────────────────────────────
            if (!healthEntityId.HasValue || !doctorId.HasValue)
            {
                _logger.LogWarning(
                    "Cannot create schedule for Zoho Id={ZId}: clinic or doctor not found locally", zohoId);
                return false;
            }

            // Find or create HealthEntityDoctor
            var hed = await _healthEntityDoctorRepository
                .Where(h => h.HealthEntityId == healthEntityId.Value && h.DoctorId == doctorId.Value)
                .FirstOrDefaultAsync();

            if (hed == null)
            {
                hed = new HealthEntityDoctor
                {
                    HealthEntityId = healthEntityId.Value,
                    DoctorId       = doctorId.Value,
                    Inactive       = false
                };
                await _healthEntityDoctorRepository.AddAsync(hed);
                unitOfWork.Commit();
            }

            // Find or create DoctorMedicalExaminationType if we have a service
            int? dmedTypeId = null;
            if (medExamTypeId.HasValue)
            {
                var dmet = await _doctorMedicalExaminationTypeRepository
                    .Where(x => x.DoctorId == doctorId.Value
                             && x.MedicalExaminationTypeId == medExamTypeId.Value)
                    .Select(x => new { x.Id })
                    .FirstOrDefaultAsync();

                if (dmet != null)
                {
                    dmedTypeId = dmet.Id;
                }
                else
                {
                    // Create the link if it doesn't exist yet
                    var newDmet = new DoctorMedicalExaminationType
                    {
                        DoctorId               = doctorId.Value,
                        MedicalExaminationTypeId = medExamTypeId.Value
                    };
                    await _doctorMedicalExaminationTypeRepository.AddAsync(newDmet);
                    unitOfWork.Commit();
                    dmedTypeId = newDmet.Id;
                }
            }

            // Find or create DoctorWorkingDay
            var workingDay = await _doctorWorkingDayRepository
                .Where(d => d.HealthEntityDoctorId == hed.Id
                         && d.DayId == dayId
                         && d.DoctorMedicalExaminationTypeId == dmedTypeId)
                .FirstOrDefaultAsync();

            if (workingDay == null)
            {
                workingDay = new DoctorWorkingDay
                {
                    HealthEntityDoctorId           = hed.Id,
                    DayId                          = dayId,
                    DoctorMedicalExaminationTypeId = dmedTypeId,
                    WorkingDate                    = workingDate,
                    Inactive                       = false
                };
                await _doctorWorkingDayRepository.AddAsync(workingDay);
                unitOfWork.Commit();
            }

            // Create DoctorWorkingDayTime
            var newTime = new DoctorWorkingDayTime
            {
                DoctorWorkingDayId = workingDay.Id,
                TimeFrom           = timeFrom,
                TimeTo             = timeTo,
                Fees               = fees,
                FollowUp_Fees      = followUp,
                MaxNoOfPatients    = maxPatients,
                Code               = name,
                ZohoScheduleId     = zohoId,
                Inactive           = false
            };
            await _doctorWorkingDayTimeRepository.AddAsync(newTime);
            unitOfWork.Commit();

            _logger.LogInformation(
                "Created DoctorWorkingDayTime Id={Id} from Zoho Id={ZId}", newTime.Id, zohoId);
            return true;
        }

        // ═══════════════════════════════════════════════════════════
        // PUSH  —  HealthEntity (Clinics) → Zoho CustomModule6
        // ═══════════════════════════════════════════════════════════

        public async Task<bool> SyncClinicsToZohoAsync(int skip, int take)
        {
            int successCount = 0;
            int failCount    = 0;

            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var query = _healthEntityRepository.GetAllAsNoTracking()
                    .Where(h => h.HealthEntityTypeId == 1 &&
                                h.HealthEntityDoctors.Any(d => d.Doctor.StatusId == 1));

                var total = await query.CountAsync();
                _logger.LogInformation("SyncClinicsToZoho — total={Total}, skip={Skip}, take={Take}", total, skip, take);

                var clinics = await query
                    .Include(h => h.City)
                    .Include(h => h.Area)
                    .Include(h => h.Country)
                    .Include(h => h.HealthEntityPhones)
                    .Include(h => h.HealthEntityServices)
                        .ThenInclude(s => s.ClinicService)
                    .Include(h => h.HealthEntityFeatures)
                        .ThenInclude(f => f.Feature)
                    .Include(h => h.HealthEntityDoctors)
                        .ThenInclude(d => d.Doctor)
                    .OrderBy(h => h.Id)
                    .Skip(skip).Take(take)
                    .ToListAsync();

                if (clinics.Count == 0)
                {
                    _logger.LogWarning("SyncClinicsToZoho — no clinics matched. skip={Skip}, take={Take}", skip, take);
                    return true;
                }

                // Load insurance companies for these clinics in one query
                var clinicIds = clinics.Select(c => c.Id).ToList();
                var insuranceLinks = await _healthEntityInsuranceCompaniesRepository
                    .Where(i => clinicIds.Contains(i.HealthEntityID))
                    .ToListAsync();
                var allInsuranceCompanies = _insuranceCompaniesRepository.GetAll().ToList();

                var doctorZohoIdCache = new Dictionary<int, string>();

                foreach (var clinic in clinics)
                {
                    try
                    {
                        // Resolve Doctor ZohoId if missing
                        var primaryDoctor = clinic.HealthEntityDoctors?.FirstOrDefault(d => !d.Inactive)?.Doctor;
                        if (primaryDoctor != null && string.IsNullOrWhiteSpace(primaryDoctor.ZohoId))
                        {
                            if (!doctorZohoIdCache.TryGetValue(primaryDoctor.Id, out var resolvedZohoId))
                            {
                                resolvedZohoId = await SearchZohoIdByCodeAsync(client, DoctorsEndpoint, primaryDoctor.Code);
                                doctorZohoIdCache[primaryDoctor.Id] = resolvedZohoId ?? "";

                                if (!string.IsNullOrWhiteSpace(resolvedZohoId))
                                {
                                    var trackedDoctor = await _doctorRepository.Where(d => d.Id == primaryDoctor.Id).FirstOrDefaultAsync();
                                    if (trackedDoctor != null && trackedDoctor.ZohoId != resolvedZohoId)
                                    {
                                        trackedDoctor.ZohoId = resolvedZohoId;
                                        unitOfWork.Commit();
                                    }
                                    primaryDoctor.ZohoId = resolvedZohoId;
                                }
                            }
                            else if (!string.IsNullOrWhiteSpace(resolvedZohoId))
                                primaryDoctor.ZohoId = resolvedZohoId;
                        }

                        var record = BuildClinicRecord(clinic, insuranceLinks, allInsuranceCompanies);
                        var zohoId = await PushOneRecordAsync(client, ClinicRegistrationEndpoint, record,
                            new[] { "Code" }); // Code = علامة مميزة (Unique) — the same field the record sends

                        if (!string.IsNullOrWhiteSpace(zohoId))
                        {
                            // Always update ZohoRecordId with the CustomModule6 ID
                            var tracked = await _healthEntityRepository
                                .Where(h => h.Id == clinic.Id).FirstOrDefaultAsync();
                            if (tracked != null && tracked.ZohoRecordId != zohoId)
                            {
                                tracked.ZohoRecordId = zohoId;
                                unitOfWork.Commit();
                            }
                            successCount++;
                            _logger.LogInformation("Synced clinic Id={Id} → ZohoId={ZohoId}", clinic.Id, zohoId);
                        }
                        else
                        {
                            failCount++;
                            _logger.LogWarning("Failed to sync clinic Id={Id}", clinic.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                        _logger.LogError(ex, "Error syncing clinic Id={Id}", clinic.Id);
                    }
                }

                _logger.LogInformation("SyncClinicsToZoho done — success={S}, fail={F}", successCount, failCount);
                return failCount == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error in SyncClinicsToZohoAsync");
                return false;
            }
        }

        private Dictionary<string, object> BuildClinicRecord(
            HealthEntity clinic,
            List<HealthEntity_InsuranceCompanies> insuranceLinks,
            List<Insurance_Companies> allInsurance)
        {
            var phones  = clinic.HealthEntityPhones?.ToList() ?? new List<HealthEntityPhone>();
            var phone1  = phones.ElementAtOrDefault(0)?.Phone;
            var phone2  = phones.ElementAtOrDefault(1)?.Phone;

            var primaryDoctor = clinic.HealthEntityDoctors?
                .FirstOrDefault(d => !d.Inactive)?.Doctor;

            // Services — bilingual multiselect
            var services = clinic.HealthEntityServices?
                .Where(s => s.ClinicService != null)
                .Select(s => BuildBilingualValue(s.ClinicService.Name, s.ClinicService.NameAr))
                .Where(v => v != null).ToList() ?? new List<string>();

            // Features — bilingual multiselect
            var features = clinic.HealthEntityFeatures?
                .Where(f => f.Feature != null)
                .Select(f => BuildBilingualValue(f.Feature.Name, f.Feature.NameAr))
                .Where(v => v != null).ToList() ?? new List<string>();

            // Insurance companies — bilingual multiselect
            var clinicInsuranceIds = insuranceLinks
                .Where(i => i.HealthEntityID == clinic.Id)
                .Select(i => i.InsCompanyID)
                .ToHashSet();
            var insuranceValues = allInsurance
                .Where(i => clinicInsuranceIds.Contains(i.ID))
                .Select(i => BuildBilingualValue(i.Name, i.NameAr))
                .Where(v => v != null).ToList();

            var cityBilingual = BuildBilingualValue(clinic.City?.Name, clinic.City?.NameAr);
            var areaBilingual = BuildBilingualValue(clinic.Area?.Name, clinic.Area?.NameAr);
            var aptNum = long.TryParse(clinic.ApartmentNo, out var apn) ? apn : (long?)null;
            var floorPick = MapFloorToPickList(clinic.FloorNo);

            var record = new Dictionary<string, object>
            {
                ["Name"]                 = clinic.Name ?? string.Empty, // Clinic Name
                ["field6"]               = clinic.NameAr,               // اسم العيادة
                ["Phone_1"]              = phone1,                       // Phone 1
                ["Phone_Number_2"]       = phone2,                       // Phone 2
                ["Land_Line"]            = null,                         // Land Line (no DB field)
                ["Land_Line_2"]          = null,                         // Land Line 2 (no DB field)
                ["Email"]                = clinic.Email,                 // Email
                ["Secondary_Email"]      = null,                         // Secondary Email (no DB field)
                ["Email_Opt_Out"]        = null,                         // Email Opt Out (no DB field)
                ["Building"]             = clinic.BlockNo,               // Building
                ["field7"]               = clinic.BlockNo,               // عقار رقم
                ["Street"]               = clinic.Street,                // Street
                ["field8"]               = clinic.Street,                // شارع
                ["Floor"]                = floorPick,                    // Floor (Pick List)
                ["field9"]               = floorPick,                    // الدور (Pick List)
                ["Appartment_Number"]    = aptNum,                       // Appartment Number
                ["field4"]               = aptNum,                       // شقة رقم
                ["Area"]                 = areaBilingual,                // Area (Pick List)
                ["field11"]              = areaBilingual,                // المحافظة (Pick List)
                ["City"]                 = cityBilingual,                // City (Pick List)
                ["field10"]              = cityBilingual,                // المدينة (Pick List)
                ["FixedFee"]             = clinic.FixedFee?.ToString("G"), // FixedFee
                ["field2"]               = clinic.FixedFee?.ToString("G"), // سعر الكشف
                ["Tag"]                  = null,                         // Tag (no DB field)
                ["Code"]               = clinic.Code.ToString(),       // علامة مميزة (Unique)
            };

            // Doctor lookup → { id: ZohoId, name: FullName }
            if (primaryDoctor != null && !string.IsNullOrWhiteSpace(primaryDoctor.ZohoId))
                record["Doctor_Nme"] = new { id = primaryDoctor.ZohoId, name = primaryDoctor.FullName ?? string.Empty };

            if (services.Count > 0)
            {
                record["Service"] = services; // Service (Multiselect)
                record["field5"]  = services; // الخدمات (Multiselect)
            }

            if (features.Count > 0)
            {
                record["Feature"] = features; // Feature (Multiselect)
                record["field3"]  = features; // المميزات (Multiselect)
            }

            if (insuranceValues.Count > 0)
            {
                record["Insurance_Companies"] = insuranceValues; // Insurance Companies (Multiselect)
                record["field"]               = insuranceValues; // الشركات التأمينية (Multiselect)
            }

            // Remove nulls so we don't wipe existing CRM data
            foreach (var key in record.Keys.Where(k => record[k] == null).ToList())
                record.Remove(key);

            return record;
        }

        private static string MapFloorToPickList(int? floorNo)
        {
            return floorNo switch
            {
                0    => "Ground Floor/الدور الأرضي",
                1    => "1st Floor/الدور الأول",
                2    => "2nd Floor/الدور الثاني",
                3    => "3rd Floor/الدور الثالث",
                4    => "4th Floor/الدور الرابع",
                5    => "5th Floor/الدور الخامس",
                6    => "6th Floor/الدور السادس",
                7    => "7th Floor/الدور السابع",
                8    => "8th Floor/الدور الثامن",
                9    => "9th Floor/الدور التاسع",
                10   => "10th Floor/الدور العاشر",
                _    => null
            };
        }

        // ═══════════════════════════════════════════════════════════
        // PUSH  —  DoctorWorkingDayTime (Schedules) → Zoho CustomModule7
        // ═══════════════════════════════════════════════════════════

        public async Task<bool> SyncSchedulesToZohoAsync(int skip, int take)
        {
            int successCount = 0;
            int failCount    = 0;

            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var query = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                    .Where(t => !t.Inactive &&
                                t.DoctorWorkingDay != null &&
                                t.DoctorWorkingDay.HealthEntityDoctor != null &&
                                t.DoctorWorkingDay.HealthEntityDoctor.HealthEntity != null &&
                                t.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.HealthEntityTypeId == 1);

                var total = await query.CountAsync();
                _logger.LogInformation("SyncSchedulesToZoho — total={Total}, skip={Skip}, take={Take}", total, skip, take);

                var times = await query
                    .Include(t => t.DoctorWorkingDay)
                        .ThenInclude(dwd => dwd.Day)
                    .Include(t => t.DoctorWorkingDay)
                        .ThenInclude(dwd => dwd.HealthEntityDoctor)
                            .ThenInclude(hed => hed.HealthEntity)
                    .Include(t => t.DoctorWorkingDay)
                        .ThenInclude(dwd => dwd.HealthEntityDoctor)
                            .ThenInclude(hed => hed.Doctor)
                    .Include(t => t.DoctorWorkingDay)
                        .ThenInclude(dwd => dwd.DoctorMedicalExaminationType)
                            .ThenInclude(mt => mt.MedicalExaminationType)
                    .OrderBy(t => t.Id)
                    .Skip(skip).Take(take)
                    .ToListAsync();

                if (times.Count == 0)
                {
                    _logger.LogWarning("SyncSchedulesToZoho — no schedules matched. skip={Skip}, take={Take}", skip, take);
                    return true;
                }

                foreach (var time in times)
                {
                    try
                    {
                        var record = BuildScheduleRecord(time);
                        if (record == null)
                        {
                            failCount++;
                            continue;
                        }

                        var zohoId = await PushScheduleRecordAsync(client, time, record);

                        if (!string.IsNullOrWhiteSpace(zohoId))
                        {
                            // Always update ZohoScheduleId with the CustomModule7 ID
                            var tracked = await _doctorWorkingDayTimeRepository
                                .Where(t => t.Id == time.Id).FirstOrDefaultAsync();
                            if (tracked != null && tracked.ZohoScheduleId != zohoId)
                            {
                                tracked.ZohoScheduleId = zohoId;
                                unitOfWork.Commit();
                            }
                            successCount++;
                            _logger.LogInformation("Synced schedule Id={Id} → ZohoId={ZohoId}", time.Id, zohoId);
                        }
                        else
                        {
                            failCount++;
                            _logger.LogWarning("Failed to sync schedule Id={Id}", time.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                        _logger.LogError(ex, "Error syncing schedule Id={Id}", time.Id);
                    }
                }

                _logger.LogInformation("SyncSchedulesToZoho done — success={S}, fail={F}", successCount, failCount);
                return failCount == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error in SyncSchedulesToZohoAsync");
                return false;
            }
        }

        public async Task<bool> PushClinicToZohoAsync(int healthEntityId)
        {
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var clinic = await _healthEntityRepository.GetAllAsNoTracking()
                    .Where(h => h.Id == healthEntityId && h.HealthEntityTypeId == 1)
                    .Include(h => h.City)
                    .Include(h => h.Area)
                    .Include(h => h.Country)
                    .Include(h => h.HealthEntityPhones)
                    .Include(h => h.HealthEntityServices).ThenInclude(s => s.ClinicService)
                    .Include(h => h.HealthEntityFeatures).ThenInclude(f => f.Feature)
                    .Include(h => h.HealthEntityDoctors).ThenInclude(d => d.Doctor)
                    .FirstOrDefaultAsync();

                if (clinic == null)
                {
                    _logger.LogWarning("PushClinicToZoho — clinic Id={Id} not found", healthEntityId);
                    return false;
                }

                var insuranceLinks = await _healthEntityInsuranceCompaniesRepository
                    .Where(i => i.HealthEntityID == healthEntityId).ToListAsync();
                var allInsuranceCompanies = _insuranceCompaniesRepository.GetAll().ToList();

                var record = BuildClinicRecord(clinic, insuranceLinks, allInsuranceCompanies);
                var zohoId = await PushOneRecordAsync(client, ClinicRegistrationEndpoint, record, new[] { "Code" });

                if (!string.IsNullOrWhiteSpace(zohoId))
                {
                    var tracked = await _healthEntityRepository.Where(h => h.Id == healthEntityId).FirstOrDefaultAsync();
                    if (tracked != null && tracked.ZohoRecordId != zohoId)
                    {
                        tracked.ZohoRecordId = zohoId;
                        unitOfWork.Commit();
                    }
                    _logger.LogInformation("PushClinicToZoho — clinic Id={Id} → ZohoId={ZohoId}", healthEntityId, zohoId);
                    return true;
                }

                _logger.LogWarning("PushClinicToZoho — failed for clinic Id={Id}", healthEntityId);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PushClinicToZohoAsync error for healthEntityId={Id}", healthEntityId);
                return false;
            }
        }

        public async Task<bool> PushClinicSchedulesToZohoAsync(int healthEntityId)
        {
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var times = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                    .Where(t => !t.Inactive &&
                                t.DoctorWorkingDay != null &&
                                t.DoctorWorkingDay.HealthEntityDoctor != null &&
                                t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == healthEntityId)
                    .Include(t => t.DoctorWorkingDay).ThenInclude(dwd => dwd.Day)
                    .Include(t => t.DoctorWorkingDay).ThenInclude(dwd => dwd.HealthEntityDoctor).ThenInclude(hed => hed.HealthEntity)
                    .Include(t => t.DoctorWorkingDay).ThenInclude(dwd => dwd.HealthEntityDoctor).ThenInclude(hed => hed.Doctor)
                    .Include(t => t.DoctorWorkingDay).ThenInclude(dwd => dwd.DoctorMedicalExaminationType).ThenInclude(mt => mt.MedicalExaminationType)
                    .ToListAsync();

                if (times.Count == 0)
                {
                    _logger.LogWarning("PushClinicSchedulesToZoho — no schedules for healthEntityId={Id}", healthEntityId);
                    return true;
                }

                // Cache to avoid repeated Zoho lookups for the same clinic/doctor
                var clinicZohoIdCache = new Dictionary<int, string>();
                var doctorZohoIdCache = new Dictionary<int, string>();

                int success = 0, fail = 0;
                foreach (var time in times)
                {
                    try
                    {
                        var hed    = time.DoctorWorkingDay?.HealthEntityDoctor;
                        var clinic = hed?.HealthEntity;
                        var doctor = hed?.Doctor;

                        // Resolve Clinic ZohoId from CustomModule6 if not stored
                        string clinicZohoId = clinic?.ZohoRecordId;
                        if (string.IsNullOrWhiteSpace(clinicZohoId) && clinic != null)
                        {
                            if (!clinicZohoIdCache.TryGetValue(clinic.Id, out clinicZohoId))
                            {
                                var code = clinic.Code.ToString();
                                clinicZohoId = await SearchZohoIdByCodeAsync(client, ClinicRegistrationEndpoint, code);
                                clinicZohoIdCache[clinic.Id] = clinicZohoId ?? "";

                                // Save back to DB
                                if (!string.IsNullOrWhiteSpace(clinicZohoId))
                                {
                                    var trackedClinic = await _healthEntityRepository.Where(h => h.Id == clinic.Id).FirstOrDefaultAsync();
                                    if (trackedClinic != null && trackedClinic.ZohoRecordId != clinicZohoId)
                                    {
                                        trackedClinic.ZohoRecordId = clinicZohoId;
                                        unitOfWork.Commit();
                                    }
                                }
                            }
                        }

                        // Resolve Doctor ZohoId from CustomModule22 if not stored
                        string doctorZohoId = doctor?.ZohoId;
                        if (string.IsNullOrWhiteSpace(doctorZohoId) && doctor != null)
                        {
                            if (!doctorZohoIdCache.TryGetValue(doctor.Id, out doctorZohoId))
                            {
                                var code = doctor.Code?.ToString();
                                if (!string.IsNullOrWhiteSpace(code))
                                    doctorZohoId = await SearchZohoIdByCodeAsync(client, DoctorsEndpoint, code);
                                doctorZohoIdCache[doctor.Id] = doctorZohoId ?? "";

                                // Save back to DB
                                if (!string.IsNullOrWhiteSpace(doctorZohoId))
                                {
                                    var trackedDoctor = await _doctorRepository.Where(d => d.Id == doctor.Id).FirstOrDefaultAsync();
                                    if (trackedDoctor != null && trackedDoctor.ZohoId != doctorZohoId)
                                    {
                                        trackedDoctor.ZohoId = doctorZohoId;
                                        unitOfWork.Commit();
                                    }
                                }
                            }
                        }

                        var record = BuildScheduleRecord(time, clinicZohoId, clinic?.Name);
                        if (record == null) { fail++; continue; }

                        // Inject resolved doctor ZohoId if available
                        if (!string.IsNullOrWhiteSpace(doctorZohoId) && doctor != null)
                            record["Doctor"] = new { id = doctorZohoId, name = doctor.FullName ?? string.Empty };

                        var zohoId = await PushScheduleRecordAsync(client, time, record);
                        if (!string.IsNullOrWhiteSpace(zohoId))
                        {
                            var tracked = await _doctorWorkingDayTimeRepository.Where(t => t.Id == time.Id).FirstOrDefaultAsync();
                            if (tracked != null && tracked.ZohoScheduleId != zohoId)
                            {
                                tracked.ZohoScheduleId = zohoId;
                                unitOfWork.Commit();
                            }
                            success++;
                            _logger.LogInformation("PushClinicSchedules — schedule Id={Id} → ZohoId={ZohoId}", time.Id, zohoId);
                        }
                        else { fail++; }
                    }
                    catch (Exception ex)
                    {
                        fail++;
                        _logger.LogError(ex, "Error pushing schedule Id={Id}", time.Id);
                    }
                }

                _logger.LogInformation("PushClinicSchedulesToZoho done — healthEntityId={Id}, success={S}, fail={F}", healthEntityId, success, fail);
                return fail == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PushClinicSchedulesToZohoAsync error for healthEntityId={Id}", healthEntityId);
                return false;
            }
        }

        private Dictionary<string, object> BuildScheduleRecord(
            DoctorWorkingDayTime time,
            string overrideClinicZohoId = null,
            string overrideClinicName   = null)
        {
            var workingDay = time.DoctorWorkingDay; 
            var hed        = workingDay?.HealthEntityDoctor;
            var clinic     = hed?.HealthEntity;
            var doctor     = hed?.Doctor;
            var day        = workingDay?.Day;

            if (doctor == null || day == null)
            {
                _logger.LogWarning("Skipping schedule Id={Id}: missing doctor/day", time.Id);
                return null;
            }

            // Prefer the freshly obtained override; fall back to stored ZohoRecordId
            var clinicZohoId = !string.IsNullOrWhiteSpace(overrideClinicZohoId)
                ? overrideClinicZohoId
                : clinic?.ZohoRecordId;
            var clinicName = !string.IsNullOrWhiteSpace(overrideClinicName)
                ? overrideClinicName
                : clinic?.Name;

            if (string.IsNullOrWhiteSpace(clinicZohoId))
            {
                _logger.LogWarning("Skipping schedule Id={Id}: no Zoho ID for clinic", time.Id);
                return null;
            }

            var dayBilingual = BuildBilingualValue(day.Name, day.NameAr);

            // Code must be unique per local schedule. The stored time.Code can't be trusted: old imports filled it
            // from Zoho "Name" (= Max No Of Patients), so many schedules shared "10"/"20" and merged into one record.
            var recordName = ScheduleCode(time);

            // DateFrom = WorkingDate + TimeFrom  |  DateTo = WorkingDate + TimeTo
            // Times are stored as local (Egypt) time — send WITHOUT timezone suffix so Zoho
            // treats them as the org's local timezone instead of shifting by UTC offset.
            // If WorkingDate is null (recurring schedule) use today's local date as base.
            // Recurring schedule (no WorkingDate): use the next date that falls on the schedule's own weekday —
            // using today for all of them put every schedule on the same day in Zoho.
            var baseDate = workingDay.WorkingDate?.Date ?? NextDateForDay(day);
            var dateFrom = baseDate.Add(time.TimeFrom).ToString("yyyy-MM-ddTHH:mm:ss");
            var dateTo   = baseDate.Add(time.TimeTo).ToString("yyyy-MM-ddTHH:mm:ss");

            var record = new Dictionary<string, object>
            {
                ["Code"]               = recordName,
                ["Day"]                = dayBilingual,
                ["DateFrom"]           = dateFrom,
                ["DateTo"]             = dateTo,
                ["Fees"]               = time.Fees,
                ["Follow_Up_Fees"]     = time.FollowUp_Fees,
                // "Name" is Zoho's mandatory record-name field, repurposed here to hold "Max No Of Patients".
                // It can never be blank, so fall back to the record's own code when no max is set.
                ["Name"] = time.MaxNoOfPatients.HasValue ? time.MaxNoOfPatients.Value.ToString() : recordName,
            };

            // Clinic lookup → { id: ZohoId (CustomModule6), name: ClinicName }
            record["Clinic"] = new { id = clinicZohoId, name = clinicName ?? string.Empty };

            // Doctor lookup → { id: ZohoId (CustomModule22), name: FullName }
            if (!string.IsNullOrWhiteSpace(doctor.ZohoId))
                record["Doctor"] = new { id = doctor.ZohoId, name = doctor.FullName ?? string.Empty };

            // Service from MedicalExaminationType
            var examType = workingDay?.DoctorMedicalExaminationType?.MedicalExaminationType;
            if (examType != null)
                record["Service"] = BuildBilingualValue(examType.Name, examType.NameAr);

            // Remove nulls so we don't wipe existing CRM data
            foreach (var key in record.Keys.Where(k => record[k] == null).ToList())
                record.Remove(key);

            return record;
        }

        // ═══════════════════════════════════════════════════════════
        // PUSH  —  Combined: Clinic → CustomModule6 then its Schedules → CustomModule7
        // ═══════════════════════════════════════════════════════════

        public async Task<bool> SyncClinicsWithSchedulesToZohoAsync(int skip, int take)
        {
            int clinicSuccess = 0, clinicFail = 0;
            int schedSuccess  = 0, schedFail  = 0;

            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var clinicQuery = _healthEntityRepository.GetAllAsNoTracking()
                    .Where(h => h.HealthEntityTypeId == 1);

                var total = await clinicQuery.CountAsync();
                _logger.LogInformation(
                    "SyncClinicsWithSchedules — total={Total}, skip={Skip}, take={Take}", total, skip, take);

                
                var clinics = await clinicQuery
                    .Include(h => h.City)
                    .Include(h => h.Area)
                    .Include(h => h.Country)
                    .Include(h => h.HealthEntityPhones)
                    .Include(h => h.HealthEntityServices)
                        .ThenInclude(s => s.ClinicService)
                    .Include(h => h.HealthEntityFeatures)
                        .ThenInclude(f => f.Feature)
                    .Include(h => h.HealthEntityDoctors)
                        .ThenInclude(d => d.Doctor)
                    .Where(x => x.HealthEntityTypeId == 1 && x.HealthEntityDoctors.Any(h => h.Doctor.StatusId == 1))
                    .OrderBy(h => h.Id)
                    .Skip(skip).Take(take)
                    .ToListAsync();

                if (clinics.Count == 0)
                {
                    _logger.LogWarning(
                        "SyncClinicsWithSchedules — no clinics. skip={Skip}, take={Take}", skip, take);
                    return true;
                }

                // Insurance companies in one query
                var clinicIds = clinics.Select(c => c.Id).ToList();
                var insuranceLinks = await _healthEntityInsuranceCompaniesRepository
                    .Where(i => clinicIds.Contains(i.HealthEntityID))
                    .ToListAsync();
                var allInsuranceCompanies = _insuranceCompaniesRepository.GetAll().ToList();

                foreach (var clinic in clinics)
                {
                    try
                    {
                        // ── 1. Push clinic to CustomModule6 ───────────────────────
                        var clinicRecord  = BuildClinicRecord(clinic, insuranceLinks, allInsuranceCompanies);
                        var zohoClinicId  = await PushOneRecordAsync(
                            client, ClinicRegistrationEndpoint, clinicRecord, new[] { "field1" });

                        if (string.IsNullOrWhiteSpace(zohoClinicId))
                        {
                            _logger.LogWarning(
                                "Failed to sync clinic Id={Id} — skipping its schedules", clinic.Id);
                            clinicFail++;
                            continue;
                        }

                        // Persist correct CustomModule6 ID
                        var trackedClinic = await _healthEntityRepository
                            .Where(h => h.Id == clinic.Id).FirstOrDefaultAsync();
                        if (trackedClinic != null && trackedClinic.ZohoRecordId != zohoClinicId)
                        {
                            trackedClinic.ZohoRecordId = zohoClinicId;
                            unitOfWork.Commit();
                        }
                        clinicSuccess++;
                        _logger.LogInformation(
                            "Synced clinic Id={Id} → ZohoClinicId={ZohoId}", clinic.Id, zohoClinicId);

                        // ── 2. Push all schedules for this clinic to CustomModule7 ─
                        var times = await _doctorWorkingDayTimeRepository
                            .Where(t => !t.Inactive &&
                                        t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinic.Id)
                            .Include(t => t.DoctorWorkingDay)
                                .ThenInclude(dwd => dwd.Day)
                            .Include(t => t.DoctorWorkingDay)
                                .ThenInclude(dwd => dwd.HealthEntityDoctor)
                                    .ThenInclude(hed => hed.Doctor)
                            .Include(t => t.DoctorWorkingDay)
                                .ThenInclude(dwd => dwd.DoctorMedicalExaminationType)
                                    .ThenInclude(mt => mt.MedicalExaminationType)
                            .ToListAsync();

                        _logger.LogInformation(
                            "Clinic Id={Id} has {Count} schedules to sync", clinic.Id, times.Count);

                        foreach (var time in times)
                        {
                            try
                            {
                                // Inject the fresh zohoClinicId — no dependency on stored ZohoRecordId
                                var schedRecord = BuildScheduleRecord(time, zohoClinicId, clinic.Name);
                                if (schedRecord == null) { schedFail++; continue; }

                                var zohoSchedId = await PushScheduleRecordAsync(client, time, schedRecord);

                                if (!string.IsNullOrWhiteSpace(zohoSchedId))
                                {
                                    var trackedTime = await _doctorWorkingDayTimeRepository
                                        .Where(t => t.Id == time.Id).FirstOrDefaultAsync();
                                    if (trackedTime != null && trackedTime.ZohoScheduleId != zohoSchedId)
                                    {
                                        trackedTime.ZohoScheduleId = zohoSchedId;
                                        unitOfWork.Commit();
                                    }
                                    schedSuccess++;
                                    _logger.LogInformation(
                                        "Synced schedule Id={Id} → ZohoSchedId={ZohoId}", time.Id, zohoSchedId);
                                }
                                else
                                {
                                    schedFail++;
                                    _logger.LogWarning("Failed to sync schedule Id={Id}", time.Id);
                                }
                            }
                            catch (Exception ex)
                            {
                                schedFail++;
                                _logger.LogError(ex, "Error syncing schedule Id={Id}", time.Id);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clinicFail++;
                        _logger.LogError(ex, "Error syncing clinic Id={Id}", clinic.Id);
                    }
                }

                _logger.LogInformation(
                    "SyncClinicsWithSchedules done — clinics OK={CS} FAIL={CF} | schedules OK={SS} FAIL={SF}",
                    clinicSuccess, clinicFail, schedSuccess, schedFail);

                return clinicFail == 0 && schedFail == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error in SyncClinicsWithSchedulesToZohoAsync");
                return false;
            }
        }

        // ── Cleanup duplicate schedules in CustomModule7 ─────────────────
        private const string BookingModule = "CustomModule12";
        private const int ZohoBatchSize = 100;

        public async Task<ZohoScheduleDuplicatesReportDto> CleanupDuplicateSchedulesAsync(bool dryRun)
        {
            var report = new ZohoScheduleDuplicatesReportDto { DryRun = dryRun };
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                // 1) All schedules: id, Code, Created_Time
                var schedules = new List<(string Id, string Code, DateTimeOffset Created)>();
                await ForEachZohoRecordAsync(client, ScheduleRegistrationEndpoint, "id,Code,Created_Time", item =>
                {
                    var id = item.TryGetProperty("id", out var idP) ? idP.GetString() : null;
                    var code = item.TryGetProperty("Code", out var cP) && cP.ValueKind == JsonValueKind.String ? cP.GetString() : null;
                    var created = item.TryGetProperty("Created_Time", out var tP) && tP.ValueKind == JsonValueKind.String
                                  && DateTimeOffset.TryParse(tP.GetString(), out var dt) ? dt : DateTimeOffset.MaxValue;
                    if (!string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(code))
                        schedules.Add((id, code.Trim(), created));
                });
                report.TotalSchedules = schedules.Count;

                // Only "Schedule-{Id}" codes identify ONE local schedule. Older records used Zoho "Name" (Max No Of Patients)
                // as Code ("10", "20"…), so different schedules share those values — they are not duplicates of each other.
                var groups = schedules
                    .Where(s => s.Code.StartsWith("Schedule-") && int.TryParse(s.Code.Substring("Schedule-".Length), out _))
                    .GroupBy(s => s.Code).Where(g => g.Count() > 1).ToList();
                report.DuplicateGroups = groups.Count;
                if (groups.Count == 0)
                    return report;

                // 2) Bookings that point to a schedule: scheduleId → bookingIds
                var bookingsBySchedule = new Dictionary<string, List<string>>();
                await ForEachZohoRecordAsync(client, BookingModule, "id,Schedule", item =>
                {
                    if (item.TryGetProperty("Schedule", out var s) && s.ValueKind == JsonValueKind.Object &&
                        s.TryGetProperty("id", out var sid) && item.TryGetProperty("id", out var bid))
                    {
                        var key = sid.GetString();
                        if (!bookingsBySchedule.TryGetValue(key, out var list))
                            bookingsBySchedule[key] = list = new List<string>();
                        list.Add(bid.GetString());
                    }
                });

                // 3) Zoho ids linked in the local DB
                var linkedInDb = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                    .Where(t => t.ZohoScheduleId != null && t.ZohoScheduleId != "")
                    .Select(t => t.ZohoScheduleId)
                    .ToListAsync();
                var linkedSet = new HashSet<string>(linkedInDb);

                // 4) Decide what to keep per Code
                var plans = new List<(ZohoScheduleDuplicateGroupDto Group, List<string> Bookings)>();
                foreach (var g in groups)
                {
                    var copies = g.ToList();
                    string keptId, reason;

                    var linked = copies.Where(c => linkedSet.Contains(c.Id)).OrderBy(c => c.Created).FirstOrDefault();
                    if (linked.Id != null)
                    {
                        keptId = linked.Id; reason = "LinkedInDB";
                    }
                    else
                    {
                        var withBookings = copies
                            .Select(c => (c.Id, c.Created, Count: bookingsBySchedule.TryGetValue(c.Id, out var b) ? b.Count : 0))
                            .OrderByDescending(c => c.Count).ThenBy(c => c.Created)
                            .First();
                        keptId = withBookings.Id;
                        reason = withBookings.Count > 0 ? "MostBookings" : "Oldest";
                    }

                    var group = new ZohoScheduleDuplicateGroupDto
                    {
                        Code = g.Key,
                        KeptId = keptId,
                        KeptReason = reason,
                        DuplicateIds = copies.Where(c => c.Id != keptId).Select(c => c.Id).ToList()
                    };
                    var bookingsToMove = group.DuplicateIds
                        .SelectMany(id => bookingsBySchedule.TryGetValue(id, out var b) ? b : new List<string>())
                        .ToList();
                    group.BookingsToRepoint = bookingsToMove.Count;

                    report.DuplicateRecords += group.DuplicateIds.Count;
                    report.Groups.Add(group);
                    plans.Add((group, bookingsToMove));
                }

                if (dryRun)
                    return report;

                // 5) Move bookings to the kept schedule, then delete the copies
                foreach (var (group, bookings) in plans)
                {
                    var repointOk = true;
                    foreach (var batch in bookings.Chunk(ZohoBatchSize))
                    {
                        var data = batch.Select(id => new Dictionary<string, object>
                        {
                            ["id"] = id,
                            ["Schedule"] = new { id = group.KeptId }
                        }).ToArray();
                        var moved = await UpdateRecordsBulkAsync(client, BookingModule, data);
                        report.BookingsRepointed += moved;
                        if (moved != batch.Length) repointOk = false;
                    }

                    if (!repointOk)
                    {
                        // Never delete a schedule that still has bookings pointing to it
                        _logger.LogWarning("CleanupDuplicateSchedules — bookings not fully moved for Code={Code}; copies kept", group.Code);
                        group.FailedIds.AddRange(group.DuplicateIds);
                        report.Failed += group.DuplicateIds.Count;
                        continue;
                    }

                    foreach (var batch in group.DuplicateIds.Chunk(ZohoBatchSize))
                    {
                        var deleted = await DeleteRecordsBulkAsync(client, ScheduleRegistrationEndpoint, batch);
                        group.DeletedIds.AddRange(deleted);
                        group.FailedIds.AddRange(batch.Except(deleted));
                    }
                    report.Deleted += group.DeletedIds.Count;
                    report.Failed += group.FailedIds.Count;

                    // 6) Local rows / in-memory cache that pointed to a deleted copy now point to the kept one
                    if (group.DeletedIds.Count > 0)
                    {
                        var rows = await _doctorWorkingDayTimeRepository
                            .Where(t => group.DeletedIds.Contains(t.ZohoScheduleId))
                            .ToListAsync();
                        foreach (var row in rows)
                            row.ZohoScheduleId = group.KeptId;
                        if (rows.Count > 0)
                            unitOfWork.Commit();

                        foreach (var entry in _scheduleZohoIds.Where(e => group.DeletedIds.Contains(e.Value)).ToList())
                            _scheduleZohoIds[entry.Key] = group.KeptId;
                    }
                }

                _logger.LogInformation("CleanupDuplicateSchedules done — groups={G}, deleted={D}, failed={F}, bookingsMoved={B}",
                    report.DuplicateGroups, report.Deleted, report.Failed, report.BookingsRepointed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CleanupDuplicateSchedulesAsync failed");
                report.ErrorMessage = ex.Message;
            }
            return report;
        }

        // ── Delete all schedules of one clinic from CustomModule7 ────────
        public async Task<ZohoClinicSchedulesDeleteReportDto> DeleteClinicSchedulesFromZohoAsync(string clinicZohoId, bool dryRun, bool repush)
        {
            var report = new ZohoClinicSchedulesDeleteReportDto { DryRun = dryRun, ClinicZohoId = clinicZohoId };
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var criteria = $"(Clinic:equals:{clinicZohoId})";

                // 1) Schedules of this clinic: id → Code
                var scheduleCodes = new Dictionary<string, string>();
                await SearchZohoRecordsAsync(client, ScheduleRegistrationEndpoint, criteria, "id,Code", item =>
                {
                    var id = item.TryGetProperty("id", out var idP) ? idP.GetString() : null;
                    var code = item.TryGetProperty("Code", out var cP) && cP.ValueKind == JsonValueKind.String ? cP.GetString() : null;
                    if (!string.IsNullOrWhiteSpace(id))
                        scheduleCodes[id] = code?.Trim();
                });
                report.Found = scheduleCodes.Count;

                // 2) Bookings of this clinic that point to one of these schedules: bookingId → old schedule id
                var bookings = new Dictionary<string, string>();
                await SearchZohoRecordsAsync(client, BookingModule, criteria, "id,Schedule", item =>
                {
                    if (item.TryGetProperty("Schedule", out var s) && s.ValueKind == JsonValueKind.Object &&
                        s.TryGetProperty("id", out var sid) && scheduleCodes.ContainsKey(sid.GetString()) &&
                        item.TryGetProperty("id", out var bid))
                        bookings[bid.GetString()] = sid.GetString();
                });
                report.BookingsLinked = bookings.Count;

                var localClinic = await _healthEntityRepository.GetAllAsNoTracking()
                    .Where(h => h.ZohoRecordId == clinicZohoId)
                    .Select(h => new { h.Id })
                    .FirstOrDefaultAsync();
                report.LocalClinicId = localClinic?.Id;

                if (dryRun || scheduleCodes.Count == 0)
                    return report;

                // 3) Delete them
                foreach (var batch in scheduleCodes.Keys.Chunk(ZohoBatchSize))
                {
                    var deleted = await DeleteRecordsBulkAsync(client, ScheduleRegistrationEndpoint, batch);
                    report.DeletedIds.AddRange(deleted);
                    report.FailedIds.AddRange(batch.Except(deleted));
                }
                report.Deleted = report.DeletedIds.Count;
                report.Failed = report.FailedIds.Count;

                // 4) Forget the deleted ids locally so the next push creates fresh records
                var deletedSet = new HashSet<string>(report.DeletedIds);
                var rows = await _doctorWorkingDayTimeRepository
                    .Where(t => t.ZohoScheduleId != null && report.DeletedIds.Contains(t.ZohoScheduleId))
                    .ToListAsync();
                // old Zoho id → local schedule (oldest row wins when several shared it), used to move bookings later
                var localIdByOldZohoId = rows.GroupBy(r => r.ZohoScheduleId).ToDictionary(g => g.Key, g => g.Min(r => r.Id));
                foreach (var row in rows)
                    row.ZohoScheduleId = null;
                if (rows.Count > 0)
                    unitOfWork.Commit();
                foreach (var entry in _scheduleZohoIds.Where(e => deletedSet.Contains(e.Value)).ToList())
                    _scheduleZohoIds.TryRemove(entry.Key, out _);

                // 5) Push the clinic's schedules again and move the bookings to them (matched by Code)
                if (repush && localClinic != null)
                {
                    await PushClinicSchedulesToZohoAsync(localClinic.Id);
                    report.Repushed = true;

                    // local schedule id → its new Zoho id after the re-push
                    var newIdByLocalId = (await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                            .Where(t => t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == localClinic.Id && t.ZohoScheduleId != null)
                            .Select(t => new { t.Id, t.ZohoScheduleId })
                            .ToListAsync())
                        .ToDictionary(t => t.Id, t => t.ZohoScheduleId);

                    // A booking's old schedule → local schedule: by the old link in the DB, else by a "Schedule-{Id}" Code
                    int? LocalIdOf(string oldZohoId)
                    {
                        if (localIdByOldZohoId.TryGetValue(oldZohoId, out var id)) return id;
                        var code = scheduleCodes[oldZohoId];
                        return code != null && code.StartsWith("Schedule-") && int.TryParse(code.Substring("Schedule-".Length), out var parsed)
                            ? parsed : (int?)null;
                    }

                    var moves = bookings
                        .Where(b => deletedSet.Contains(b.Value))
                        .Select(b =>
                        {
                            var localId = LocalIdOf(b.Value);
                            var newId = localId.HasValue && newIdByLocalId.TryGetValue(localId.Value, out var n) ? n : null;
                            return (BookingId: b.Key, NewId: newId);
                        })
                        .ToList();
                    report.BookingsNotRepointed = moves.Count(m => m.NewId == null);

                    foreach (var batch in moves.Where(m => m.NewId != null).Chunk(ZohoBatchSize))
                    {
                        var data = batch.Select(m => new Dictionary<string, object>
                        {
                            ["id"] = m.BookingId,
                            ["Schedule"] = new { id = m.NewId }
                        }).ToArray();
                        report.BookingsRepointed += await UpdateRecordsBulkAsync(client, BookingModule, data);
                    }
                }
                else
                {
                    report.BookingsNotRepointed = bookings.Count(b => deletedSet.Contains(b.Value));
                }

                _logger.LogInformation("DeleteClinicSchedulesFromZoho — clinic={Clinic}, deleted={D}, failed={F}, repushed={R}, bookingsMoved={B}",
                    clinicZohoId, report.Deleted, report.Failed, report.Repushed, report.BookingsRepointed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteClinicSchedulesFromZohoAsync failed for clinic {Clinic}", clinicZohoId);
                report.ErrorMessage = ex.Message;
            }
            return report;
        }

        /// <summary>Runs a Zoho search (criteria) through all pages and calls onRecord for each match.</summary>
        private async Task SearchZohoRecordsAsync(HttpClient client, string module, string criteria, string fields, Action<JsonElement> onRecord)
        {
            for (var page = 1; ; page++)
            {
                var url = BuildApiUrl($"{module}/search?criteria={Uri.EscapeDataString(criteria)}&fields={fields}&per_page=200&page={page}");
                var response = await client.GetAsync(url);
                if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                    return;

                var body = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    throw new InvalidOperationException($"Zoho search {module} failed — {(int)response.StatusCode}: {body}");

                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                if (!root.TryGetProperty("data", out var dataArr) || dataArr.GetArrayLength() == 0)
                    return;

                foreach (var item in dataArr.EnumerateArray())
                    onRecord(item);

                if (!root.TryGetProperty("info", out var info) ||
                    !info.TryGetProperty("more_records", out var more) || !more.GetBoolean())
                    return;
            }
        }

        /// <summary>Pages through all records of a Zoho module (page_token pagination) and calls onRecord for each.</summary>
        private async Task ForEachZohoRecordAsync(HttpClient client, string module, string fields, Action<JsonElement> onRecord)
        {
            string pageToken = null;
            while (true)
            {
                var url = BuildApiUrl($"{module}?per_page=200&fields={fields}" + (pageToken != null ? $"&page_token={pageToken}" : ""));
                var response = await client.GetAsync(url);
                if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                    return;

                var body = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    throw new InvalidOperationException($"Zoho GET {module} failed — {(int)response.StatusCode}: {body}");

                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                if (!root.TryGetProperty("data", out var dataArr) || dataArr.GetArrayLength() == 0)
                    return;

                foreach (var item in dataArr.EnumerateArray())
                    onRecord(item);

                if (!root.TryGetProperty("info", out var info) ||
                    !info.TryGetProperty("more_records", out var more) || !more.GetBoolean())
                    return;

                pageToken = info.TryGetProperty("next_page_token", out var npt) ? npt.GetString() : null;
                if (string.IsNullOrWhiteSpace(pageToken))
                    return;
            }
        }

        /// <summary>Bulk update (max 100 records). Returns how many records Zoho reported as SUCCESS.</summary>
        private async Task<int> UpdateRecordsBulkAsync(HttpClient client, string module, Dictionary<string, object>[] records)
        {
            var payload = JsonSerializer.Serialize(new { data = records });
            var response = await client.PutAsync(BuildApiUrl(module), new StringContent(payload, Encoding.UTF8, "application/json"));
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode && (int)response.StatusCode != 207)
            {
                _logger.LogError("Zoho bulk update failed — module:{M}, Status:{S}, Body:{B}", module, response.StatusCode, body);
                return 0;
            }

            using var doc = JsonDocument.Parse(body);
            if (!doc.RootElement.TryGetProperty("data", out var dataArr)) return 0;
            return dataArr.EnumerateArray().Count(d => d.TryGetProperty("code", out var c) && c.GetString() == "SUCCESS");
        }

        /// <summary>Bulk delete (max 100 ids). Returns the ids Zoho reported as deleted.</summary>
        private async Task<List<string>> DeleteRecordsBulkAsync(HttpClient client, string module, IEnumerable<string> ids)
        {
            var deleted = new List<string>();
            var response = await client.DeleteAsync(BuildApiUrl($"{module}?ids={string.Join(",", ids)}"));
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode && (int)response.StatusCode != 207)
            {
                _logger.LogError("Zoho bulk delete failed — module:{M}, Status:{S}, Body:{B}", module, response.StatusCode, body);
                return deleted;
            }

            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("data", out var dataArr))
            {
                foreach (var d in dataArr.EnumerateArray())
                {
                    if (d.TryGetProperty("code", out var c) && c.GetString() == "SUCCESS" &&
                        d.TryGetProperty("details", out var det) && det.TryGetProperty("id", out var id))
                        deleted.Add(id.GetString());
                }
            }
            return deleted;
        }

        // ── Schedule push without duplicates ─────────────────────────────
        // Every schedule create/update fires a background push of ALL the clinic's schedules, so several pushes
        // run in parallel and each one upserted the same "Code" at the same time → Zoho created a copy per push.
        // Pushes for the same schedule are now serialized, and an already-known Zoho id is updated in place.
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, SemaphoreSlim> _scheduleLocks = new();
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, string> _scheduleZohoIds = new();

        /// <summary>Today or the next date that falls on this Day (Day.Name "Sunday".."Saturday"; Day.Id 1=Sunday … 7=Saturday).</summary>
        private static DateTime NextDateForDay(Day day)
        {
            var today = DateTime.Now.Date;
            DayOfWeek target;
            if (!Enum.TryParse(day?.Name?.Trim(), true, out target))
            {
                if (day == null || day.Id < 1 || day.Id > 7)
                    return today;
                target = (DayOfWeek)(day.Id - 1);
            }
            var diff = ((int)target - (int)today.DayOfWeek + 7) % 7;
            return today.AddDays(diff);
        }

        /// <summary>The unique Code a local schedule has in CustomModule7.</summary>
        private static string ScheduleCode(DoctorWorkingDayTime time) => $"Schedule-{time.Id}";

        /// <summary>Creates or updates one schedule in CustomModule7 and returns its Zoho id (null on failure).
        /// Order: known Zoho id (memory / DB) → search by Code → create.</summary>
        private async Task<string> PushScheduleRecordAsync(HttpClient client, DoctorWorkingDayTime time, Dictionary<string, object> record)
        {
            var gate = _scheduleLocks.GetOrAdd(time.Id, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync();
            try
            {
                // 1) Zoho id we already know — from a push that just finished (memory) or saved in the DB
                if (!_scheduleZohoIds.TryGetValue(time.Id, out var zohoId) || string.IsNullOrWhiteSpace(zohoId))
                {
                    try
                    {
                        zohoId = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                            .Where(t => t.Id == time.Id)
                            .Select(t => t.ZohoScheduleId)
                            .FirstOrDefaultAsync();
                    }
                    catch (Exception ex)
                    {
                        // Fire-and-forget pushes can outlive the request's DbContext — fall back to what we loaded
                        _logger.LogWarning(ex, "Could not re-read ZohoScheduleId for schedule Id={Id}", time.Id);
                        zohoId = time.ZohoScheduleId;
                    }
                }

                // A Zoho id shared with another local schedule belongs to the oldest one — don't overwrite it
                if (!string.IsNullOrWhiteSpace(zohoId))
                {
                    try
                    {
                        var sharedWithOlder = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                            .AnyAsync(t => t.ZohoScheduleId == zohoId && t.Id < time.Id);
                        if (sharedWithOlder)
                        {
                            _logger.LogWarning("Schedule Id={Id} shares ZohoScheduleId={ZohoId} with an older schedule — creating its own record", time.Id, zohoId);
                            zohoId = null;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Could not check shared ZohoScheduleId for schedule Id={Id}", time.Id);
                    }
                }

                // 2) Not known locally — look for an existing record with the same (unique) Code
                if (string.IsNullOrWhiteSpace(zohoId) && record.TryGetValue("Code", out var code) && code != null)
                    zohoId = await SearchZohoIdByCodeAsync(client, ScheduleRegistrationEndpoint, code.ToString());

                string resultId = null;
                if (!string.IsNullOrWhiteSpace(zohoId))
                    resultId = await UpdateOneRecordAsync(client, ScheduleRegistrationEndpoint, zohoId, record);

                // 3) Nothing found (or the old record was deleted in Zoho) — create it
                if (string.IsNullOrWhiteSpace(resultId))
                    resultId = await PushOneRecordAsync(client, ScheduleRegistrationEndpoint, record, new[] { "Code" });

                if (!string.IsNullOrWhiteSpace(resultId))
                {
                    _scheduleZohoIds[time.Id] = resultId;

                    // Keep the local row in line with Zoho: its own Zoho id and its unique Code
                    try
                    {
                        var tracked = await _doctorWorkingDayTimeRepository.Where(t => t.Id == time.Id).FirstOrDefaultAsync();
                        var newCode = ScheduleCode(time);
                        if (tracked != null && (tracked.ZohoScheduleId != resultId || tracked.Code != newCode))
                        {
                            tracked.ZohoScheduleId = resultId;
                            tracked.Code = newCode;
                            unitOfWork.Commit();
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Could not save ZohoScheduleId/Code for schedule Id={Id}", time.Id);
                    }
                }

                return resultId;
            }
            finally
            {
                gate.Release();
            }
        }

        /// <summary>Updates an existing Zoho record by id. Returns the id, or null when the update failed (e.g. record deleted).</summary>
        private async Task<string> UpdateOneRecordAsync(HttpClient client, string endpoint, string zohoId, Dictionary<string, object> record)
        {
            var payload = JsonSerializer.Serialize(new { data = new[] { record } });
            var url = BuildApiUrl($"{endpoint}/{zohoId}");
            var response = await client.PutAsync(url, new StringContent(payload, Encoding.UTF8, "application/json"));
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Zoho update failed — endpoint:{Ep}, id:{Id}, Status:{Status}, Body:{Body}",
                    endpoint, zohoId, response.StatusCode, body);
                return null;
            }

            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("data", out var dataArr) && dataArr.GetArrayLength() > 0)
            {
                var first = dataArr[0];
                var ok = first.TryGetProperty("code", out var codeProp) && codeProp.GetString() == "SUCCESS";
                if (ok && first.TryGetProperty("details", out var details) && details.TryGetProperty("id", out var idProp))
                    return idProp.GetString();

                _logger.LogWarning("Zoho update not applied — endpoint:{Ep}, id:{Id}, Body:{Body}", endpoint, zohoId, body);
            }
            return null;
        }

        // Shared upsert helper — returns the Zoho record ID or null on failure
        private async Task<string> SearchZohoIdByCodeAsync(HttpClient client, string module, string code)
        {
            try
            {
                var criteria = Uri.EscapeDataString($"(Code:equals:{code})");
                var url = BuildApiUrl($"{module}/search?criteria={criteria}&fields=id");
                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode) return null;
                var body = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("data", out var dataArr) && dataArr.GetArrayLength() > 0)
                {
                    var first = dataArr[0];
                    if (first.TryGetProperty("id", out var idProp))
                        return idProp.GetString();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "SearchZohoIdByCode failed — module={Module}, code={Code}", module, code);
            }
            return null;
        }

        private async Task<string> PushOneRecordAsync(
            HttpClient client,
            string endpoint,
            Dictionary<string, object> record,
            string[] duplicateCheckFields)
        {
            var payload = JsonSerializer.Serialize(new
            {
                data = new[] { record },
                duplicate_check_fields = duplicateCheckFields
            });

            var url     = BuildApiUrl(endpoint + UpsertAction);
            var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            var body    = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Zoho upsert failed — endpoint:{Ep}, Status:{Status}, Body:{Body}",
                    endpoint, response.StatusCode, body);
                return null;
            }

            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("data", out var dataArr) &&
                dataArr.GetArrayLength() > 0)
            {
                var first = dataArr[0];
                if (first.TryGetProperty("details", out var details) &&
                    details.TryGetProperty("id", out var idProp))
                    return idProp.GetString();
            }
            return null;
        }


    }
}

