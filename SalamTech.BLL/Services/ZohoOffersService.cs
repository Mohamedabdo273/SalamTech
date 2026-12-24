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
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalamTech.BLL.Interfaces;
using SalamTech.BLL.Extensions;
using SalamTech.BLL.Enums;
using SalamTech.Core.Entities;
using SalamTech.DTO.ZohoCRM;
using SalamTech.Repositroy.Base;

namespace SalamTech.BLL.Services
{
    public class ZohoOffersService : IZohoOffersService
    {
        // Shared singleton token cache: per-instance (scoped) tokens minted a new Zoho token on every request → "too many requests".
        private readonly SalamTech.BLL.Interfaces.IZohoTokenService _sharedZohoTokenService;
        private string _lastSharedZohoToken;
        private readonly ILogger<ZohoOffersService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ZohoSettings _zohoSettings;
        private readonly IRepository<Service> _serviceRepository;
        private readonly IRepository<HealthEntity_Offers> _healthEntityOffersRepository;
        private readonly IRepository<HealthEntity> _healthEntityRepository;
        private readonly IRepository<HealthEntityPhone> _healthEntityPhoneRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<HealthEntityOffer_Images> _healthEntityOfferImagesRepository;

        private const string OffersModuleApiName = "CustomModule8";
        private const string ClinicLookupModuleApiName = "CustomModule6";
        private const string DoctorLookupModuleApiName = "CustomModule22";
        private const int ZohoBatchSize = 100;
        private const int ZohoPicklistMaxLength = 120;

        private static string _sharedAccessToken;
        private static DateTime _sharedTokenExpiryTime;
        private static DateTime _sharedLastTokenRefreshTime = DateTime.MinValue;
        private static readonly SemaphoreSlim _tokenSemaphore = new SemaphoreSlim(1, 1);

        public ZohoOffersService(
            ILogger<ZohoOffersService> logger,
            IHttpClientFactory httpClientFactory,
            IOptions<ZohoSettings> zohoOptions,
            IRepository<Service> serviceRepository,
            IRepository<HealthEntity_Offers> healthEntityOffersRepository,
            IRepository<HealthEntity> healthEntityRepository,
            IRepository<HealthEntityPhone> healthEntityPhoneRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<HealthEntityOffer_Images> healthEntityOfferImagesRepository
            , SalamTech.BLL.Interfaces.IZohoTokenService sharedZohoTokenService = null)
        {
            _sharedZohoTokenService = sharedZohoTokenService;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _zohoSettings = zohoOptions?.Value ?? new ZohoSettings();
            _serviceRepository = serviceRepository;
            _healthEntityOffersRepository = healthEntityOffersRepository;
            _healthEntityRepository = healthEntityRepository;
            _healthEntityPhoneRepository = healthEntityPhoneRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _doctorRepository = doctorRepository;
            _healthEntityOfferImagesRepository = healthEntityOfferImagesRepository;
        }

        public async Task<ZohoOffersPushResultDto> PushAllServiceNamesToOffersAsync(int Skip, int Take)
        {
            var result = new ZohoOffersPushResultDto();

            try
            {
                var rawServices = _serviceRepository.GetAll()
                    .Where(x => x.Name != null)
                    .Select(x => new { x.Name, x.NameAr })
                    .ToList();

                var serviceNames = rawServices
                    .Where(x => !string.IsNullOrWhiteSpace(x.Name))
                    .Select(x => BuildServiceDisplayValue(x.Name, x.NameAr))
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x)
                    .Skip(Skip)
                    .Take(Take)
                    .ToList();

                result.TotalServiceNames = serviceNames.Count;

                if (!serviceNames.Any())
                {
                    result.Success = true;
                    return result;
                }

                var fieldId = await GetFieldIdAsync("Service_Name", OffersModuleApiName);
                var existingValues = await GetExistingPickListValuesAsync(fieldId, OffersModuleApiName);

                var valuesToAdd = serviceNames
                    .Where(n => !existingValues.Contains(n, StringComparer.OrdinalIgnoreCase))
                    .ToList();

                if (!valuesToAdd.Any())
                {
                    result.Success = true;
                    return result;
                }

                foreach (var batch in Chunk(valuesToAdd, ZohoBatchSize))
                {
                    var batchList = batch.ToList();
                    var ok = await AddPickListValuesWithRetryAsync(fieldId, OffersModuleApiName, batchList);
                    if (ok)
                    {
                        result.PushedCount += batchList.Count;
                    }
                    else
                    {
                        result.FailedCount += batchList.Count;
                        result.FailedServiceNames.AddRange(batchList);
                    }
                }

                result.Success = result.FailedCount == 0;
                if (!result.Success && string.IsNullOrWhiteSpace(result.ErrorMessage))
                    result.ErrorMessage = "Some Service_Name values failed to push to CustomModule8.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PushAllServiceNamesToOffersAsync failed");
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public async Task<ZohoOffersRecordsPushResultDto> PushAllHealthEntityOffersAsync(int Skip, int Take)
        {
            var result = new ZohoOffersRecordsPushResultDto();

            try
            {
                IQueryable<HealthEntity_Offers> offersQuery = _healthEntityOffersRepository.GetAll().Skip(Skip).Take(Take).OrderBy(x => x.Id);

                foreach (var offer in offersQuery)
                {
                    var item = new ZohoOfferRecordPushItemDto
                    {
                        OfferId = offer.Id,
                        HealthEntityId = offer.HealthEntityId
                    };

                    try
                    {
                        var clinic = _healthEntityRepository.GetAllAsNoTracking()
                            .FirstOrDefault(x => x.Id == offer.HealthEntityId);

                        if (clinic == null)
                        {
                            item.Success = false;
                            item.Message = "Clinic not found.";
                            result.FailedCount++;
                            result.Items.Add(item);
                            continue;
                        }

                        var clinicPhone = _healthEntityPhoneRepository.GetAllAsNoTracking()
                            .Where(x => x.HealthEntityId == clinic.Id)
                            .Select(x => x.Phone)
                            .FirstOrDefault();

                        var healthEntityDoctor = _healthEntityDoctorRepository.GetAllIncluding(x => x.Doctor)
                            .Where(x => x.HealthEntityId == clinic.Id)
                            .AsEnumerable()
                            .Where(x => !x.Inactive)
                            .OrderBy(x => x.Id)
                            .FirstOrDefault();

                        var doctor = healthEntityDoctor?.Doctor;
                        if (doctor == null && healthEntityDoctor != null)
                            doctor = _doctorRepository.GetAllAsNoTracking().FirstOrDefault(d => d.Id == healthEntityDoctor.DoctorId);

                        item.DoctorId = doctor?.Id;

                        var clinicLookupId = await ResolveLookupIdAsync(
                            ClinicLookupModuleApiName,
                            clinic.ZohoRecordId,
                            clinic.Code.ToString(),
                            "Code");

                        clinicLookupId = NormalizeLookupIdForZoho(clinicLookupId, "ClinicName", offer.Id);

                        var doctorLookupId = await ResolveDoctorLookupIdAsync(doctor?.ZohoId, doctor?.NationalId);

                        doctorLookupId = NormalizeLookupIdForZoho(doctorLookupId, "Doctor_offer", offer.Id);

                        var offerImage = _healthEntityOfferImagesRepository.GetAllAsNoTracking()
                            .Where(x => x.HealthEntity_OffersId == offer.Id)
                            .OrderBy(x => x.Id)
                            .Select(x => x.ImageURL)
                            .FirstOrDefault();

                        var profileImageRef = await BuildZohoImageRefForUploadAsync(offerImage, "Record_Image");

                        var payload = new ZohoOfferRecordPushDto
                        {
                            Name = FirstNonEmpty(clinic.Name, $"Offer-{offer.Id}"),
                            ClinicName = string.IsNullOrWhiteSpace(clinicLookupId) ? null : new { id = clinicLookupId },
                            DoctorOffer = string.IsNullOrWhiteSpace(doctorLookupId) ? null : new { id = doctorLookupId },
                            Phone = clinicPhone,
                            ServiceName = BuildServiceNamesForOffer(offer),
                            ServiceDescription = FirstNonEmpty(offer.ServiceDescEn, offer.ServiceDescAr, offer.DescEn, offer.DescAr),
                            PriceBefore = NormalizeZohoIntegerValue(offer.PriceBefore, "Price_Before", offer.Id),
                            Discount = offer.DiscountPerc,
                            PriceAfter = NormalizeZohoIntegerValue(offer.PriceAfter, "Price_After", offer.Id),
                            DoctorStage = MapOfferStatusToZohoStage(offer.OfferStatus),
                            StartDate = offer.StartDate,
                            EndDate = offer.EndDate,
                            RecordImage = profileImageRef
                        };

                        var (ok, responseBody) = await PushOfferRecordWithRetryAsync(payload);
                        if (!ok)
                        {
                            item.Success = false;
                            item.Message = ExtractZohoErrorMessage(responseBody) ?? "Failed to push offer record.";
                            result.FailedCount++;
                            result.Items.Add(item);
                            continue;
                        }

                        item.ZohoId = ExtractZohoRecordIdFromUpsertResponse(responseBody);

                        // Push all gallery images as Zoho Attachments
                        if (!string.IsNullOrWhiteSpace(item.ZohoId))
                        {
                            var galleryImages = _healthEntityOfferImagesRepository.GetAllAsNoTracking()
                                .Where(x => x.HealthEntity_OffersId == offer.Id)
                                .Select(x => x.ImageURL)
                                .Where(url => !string.IsNullOrWhiteSpace(url))
                                .ToList();

                            var attachResult = await PushAttachmentsToZohoAsync(OffersModuleApiName, item.ZohoId, galleryImages);
                            item.AttachmentsPushed = attachResult.Pushed;
                            item.AttachmentsFailed = attachResult.Failed;

                            if (attachResult.Failed > 0)
                                _logger.LogWarning("Offer {OfferId}: {Failed}/{Total} attachments failed to upload to Zoho record {ZohoId}",
                                    offer.Id, attachResult.Failed, galleryImages.Count, item.ZohoId);
                        }

                        item.Success = true;
                        item.Message = item.AttachmentsFailed > 0
                            ? $"Pushed with {item.AttachmentsFailed} attachment(s) failed"
                            : "Pushed";
                        result.SuccessCount++;
                        result.Items.Add(item);
                    }
                    catch (Exception exItem)
                    {
                        item.Success = false;
                        item.Message = exItem.Message;
                        result.FailedCount++;
                        result.Items.Add(item);
                    }
                }

                result.Success = result.FailedCount == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PushAllHealthEntityOffersAsync failed");
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public async Task<string> RefreshAccessTokenAsync()
        {
            if (_sharedZohoTokenService != null)
                return _lastSharedZohoToken = await _sharedZohoTokenService.RefreshAfterRejectionAsync(_lastSharedZohoToken);

            _sharedAccessToken = null;
            return await GetAccessTokenAsync();
        }

        private async Task<(int Pushed, int Failed)> PushAttachmentsToZohoAsync(
            string moduleApiName, string zohoRecordId, IEnumerable<string> imageUrls)
        {
            int pushed = 0, failed = 0;

            foreach (var imageUrl in imageUrls)
            {
                try
                {
                    var (bytes, fileName, contentType) = await ResolveFileContentForZohoUploadAsync(imageUrl, "attachment");
                    if (bytes == null || bytes.Length == 0)
                    {
                        _logger.LogWarning("Could not download attachment image: {Url}", imageUrl);
                        failed++;
                        continue;
                    }

                    var url = BuildApiUrl($"{moduleApiName}/{zohoRecordId}/attachments");
                    using var client = await GetAuthenticatedHttpClientAsync();
                    using var form = new MultipartFormDataContent();
                    var fileContent = new ByteArrayContent(bytes);
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                    form.Add(fileContent, "file", fileName);

                    var response = await client.PostAsync(url, form);

                    if (response.IsSuccessStatusCode)
                    {
                        pushed++;
                        _logger.LogInformation("Uploaded attachment {FileName} to Zoho record {ZohoId}", fileName, zohoRecordId);
                    }
                    else
                    {
                        var body = await response.Content.ReadAsStringAsync();
                        _logger.LogWarning("Attachment upload failed for {Url}. Status={Status}, Body={Body}",
                            imageUrl, response.StatusCode,
                            body.Length > 500 ? body.Substring(0, 500) : body);
                        failed++;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception uploading attachment {Url}", imageUrl);
                    failed++;
                }
            }

            return (pushed, failed);
        }

        private async Task<(bool ok, string responseBody)> PushOfferRecordWithRetryAsync(ZohoOfferRecordPushDto payload)
        {
            var url = BuildApiUrl(OffersModuleApiName);
            var body = JsonSerializer.Serialize(new { data = new[] { payload } }, new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            using var client = await GetAuthenticatedHttpClientAsync();
            using var content = new StringContent(body, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                return (true, responseBody);

            // If Zoho rejects ClinicName.id specifically, retry once without ClinicName to avoid hard failure.
            if (HasInvalidLookupIdError(responseBody, "ClinicName"))
            {
                _logger.LogWarning("Offer push failed with INVALID_DATA on ClinicName.id. Retrying once without ClinicName lookup.");

                payload.ClinicName = null;
                var clinicFallbackBody = JsonSerializer.Serialize(new { data = new[] { payload } }, new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                });

                using var clinicFallbackClient = await GetAuthenticatedHttpClientAsync();
                using var clinicFallbackContent = new StringContent(clinicFallbackBody, Encoding.UTF8, "application/json");
                response = await clinicFallbackClient.PostAsync(url, clinicFallbackContent);
                responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return (true, responseBody);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await RefreshAccessTokenAsync();
                using var retryClient = await GetAuthenticatedHttpClientAsync();
                using var retryContent = new StringContent(body, Encoding.UTF8, "application/json");
                response = await retryClient.PostAsync(url, retryContent);
                responseBody = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                    return (true, responseBody);
            }

            _logger.LogError("Push offer record failed. Status={Status}, Body={Body}",
                response.StatusCode,
                string.IsNullOrWhiteSpace(responseBody) ? "(empty)" : (responseBody.Length > 1200 ? responseBody.Substring(0, 1200) + "..." : responseBody));

            return (false, responseBody);
        }

        /// <summary>
        /// Resolves the Zoho record ID for a doctor in CustomModule22.
        /// Priority: stored ZohoId → search by National_ID → search by Code.
        /// </summary>
        private async Task<string> ResolveDoctorLookupIdAsync(string doctorZohoId, string nationalId)
        {
            // 1. Try stored ZohoId directly
            if (IsLikelyZohoRecordId(doctorZohoId))
            {
                if (await CheckRecordExistsAsync(DoctorLookupModuleApiName, doctorZohoId))
                    return doctorZohoId;

                _logger.LogWarning("Doctor ZohoId {ZohoId} not found in CustomModule22, falling back to National_ID search", doctorZohoId);
            }

            // 2. Search by National_ID (the unique identifier in CustomModule22)
            if (!string.IsNullOrWhiteSpace(nationalId))
            {
                var foundById = await SearchRecordIdByCodeAsync(DoctorLookupModuleApiName, "National_ID", nationalId);
                if (IsLikelyZohoRecordId(foundById) && await CheckRecordExistsAsync(DoctorLookupModuleApiName, foundById))
                {
                    _logger.LogInformation("Resolved doctor in CustomModule22 by National_ID={NationalId} → ZohoId={ZohoId}", nationalId, foundById);
                    return foundById;
                }
            }

            _logger.LogWarning("Could not resolve doctor in CustomModule22. ZohoId={ZohoId}, NationalId={NationalId}", doctorZohoId, nationalId);
            return null;
        }

        private async Task<string> ResolveLookupIdAsync(string moduleApiName, string zohoId, string code, string codeFieldApiName)
        {
            if (IsLikelyZohoRecordId(zohoId))
            {
                var exists = await CheckRecordExistsAsync(moduleApiName, zohoId);
                if (exists)
                    return zohoId;
            }

            if (string.IsNullOrWhiteSpace(code))
                return null;

            var foundId = await SearchRecordIdByCodeAsync(moduleApiName, codeFieldApiName, code);
            if (!IsLikelyZohoRecordId(foundId))
                return null;

            var foundExists = await CheckRecordExistsAsync(moduleApiName, foundId);
            return foundExists ? foundId : null;
        }

        private static bool HasInvalidLookupIdError(string responseBody, string lookupApiName)
        {
            if (string.IsNullOrWhiteSpace(responseBody) || string.IsNullOrWhiteSpace(lookupApiName))
                return false;

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                if (!doc.RootElement.TryGetProperty("data", out var dataArray) || dataArray.ValueKind != JsonValueKind.Array)
                    return false;

                foreach (var item in dataArray.EnumerateArray())
                {
                    var code = GetJsonPropAsString(item, "code", "Code");
                    if (!string.Equals(code, "INVALID_DATA", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (!item.TryGetProperty("details", out var details) || details.ValueKind != JsonValueKind.Object)
                        continue;

                    var apiName = GetJsonPropAsString(details, "api_name", "Api_Name", "APIName");
                    var jsonPath = GetJsonPropAsString(details, "json_path", "jsonPath");

                    if (string.Equals(apiName, "id", StringComparison.OrdinalIgnoreCase)
                        && !string.IsNullOrWhiteSpace(jsonPath)
                        && jsonPath.IndexOf($".{lookupApiName}.id", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        private string NormalizeLookupIdForZoho(string lookupId, string lookupFieldApiName, int offerId)
        {
            if (string.IsNullOrWhiteSpace(lookupId))
                return null;

            var trimmed = lookupId.Trim();
            if (IsLikelyZohoRecordId(trimmed))
                return trimmed;

            _logger.LogWarning(
                "Offer {OfferId}: skipping invalid lookup id '{LookupId}' for field {LookupField}.",
                offerId,
                lookupId,
                lookupFieldApiName);

            return null;
        }

        private static bool IsLikelyZohoRecordId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            var trimmed = value.Trim();
            return trimmed.Length >= 10 && trimmed.All(char.IsDigit);
        }

        private async Task<bool> CheckRecordExistsAsync(string moduleApiName, string zohoId)
        {
            try
            {
                var url = BuildApiUrl($"{moduleApiName}/{Uri.EscapeDataString(zohoId)}");
                using var client = await GetAuthenticatedHttpClientAsync();
                var response = await client.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private async Task<string> SearchRecordIdByCodeAsync(string moduleApiName, string codeFieldApiName, string code)
        {
            try
            {
                var criteria = $"({codeFieldApiName}:equals:{code})";
                var url = BuildApiUrl($"{moduleApiName}/search?criteria={Uri.EscapeDataString(criteria)}");

                using var client = await GetAuthenticatedHttpClientAsync();
                var response = await client.GetAsync(url);
                var body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return null;

                using var doc = JsonDocument.Parse(body);
                if (!doc.RootElement.TryGetProperty("data", out var dataArray) || dataArray.ValueKind != JsonValueKind.Array || dataArray.GetArrayLength() == 0)
                    return null;

                return GetJsonPropAsString(dataArray[0], "id", "Id", "ID");
            }
            catch
            {
                return null;
            }
        }

        private async Task<object> BuildZohoImageRefForUploadAsync(string storedValue, string fieldApiName)
        {
            if (string.IsNullOrWhiteSpace(storedValue))
                return null;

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
                    return null;

                using var client = await GetAuthenticatedHttpClientAsync();
                var uploadUrl = BuildApiUrl("files");

                using var form = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(bytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                form.Add(fileContent, "file", fileName);

                var response = await client.PostAsync(uploadUrl, form);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return null;

                return ExtractEncryptedIdFromFileUploadResponse(responseBody);
            }
            catch
            {
                return null;
            }
        }

        private async Task<(byte[] Bytes, string FileName, string ContentType)> ResolveFileContentForZohoUploadAsync(string storedValue, string fieldApiName)
        {
            if (string.IsNullOrWhiteSpace(storedValue))
                return (null, null, null);

            var trimmed = storedValue.Trim();
            if (Uri.TryCreate(trimmed, UriKind.Absolute, out var absoluteUri))
            {
                using var httpClient = _httpClientFactory.CreateClient();
                using var response = await httpClient.GetAsync(absoluteUri, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                    return (null, null, null);

                var bytes = await response.Content.ReadAsByteArrayAsync();
                if (bytes == null || bytes.Length == 0)
                    return (null, null, null);

                var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                    ?? response.Content.Headers.ContentDisposition?.FileName
                    ?? System.IO.Path.GetFileName(absoluteUri.LocalPath)
                    ?? $"{fieldApiName}_{Guid.NewGuid():N}.bin";

                fileName = fileName.Trim('"');
                var contentType = response.Content.Headers.ContentType?.MediaType;
                if (string.IsNullOrWhiteSpace(contentType))
                    contentType = "application/octet-stream";

                return (bytes, fileName, contentType);
            }

            return (null, null, null);
        }

        private static string ExtractEncryptedIdFromFileUploadResponse(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return null;

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;
                if (!root.TryGetProperty("data", out var dataArray) || dataArray.ValueKind != JsonValueKind.Array || dataArray.GetArrayLength() == 0)
                    return null;

                var first = dataArray[0];
                if (first.TryGetProperty("details", out var details) && details.ValueKind == JsonValueKind.Object)
                {
                    var fromDetails = GetJsonPropAsString(details, "encrypted_id", "Encrypted_Id", "encryptedId", "id");
                    if (!string.IsNullOrWhiteSpace(fromDetails))
                        return fromDetails;
                }

                return GetJsonPropAsString(first, "encrypted_id", "Encrypted_Id", "encryptedId", "id");
            }
            catch
            {
                return null;
            }
        }

        private static List<string> BuildServiceNamesForOffer(HealthEntity_Offers offer)
        {
            var names = new List<string>();

            var en = offer?.ServiceNameEn?.Trim();
            var ar = offer?.ServiceNameAr?.Trim();

            if (!string.IsNullOrWhiteSpace(en) || !string.IsNullOrWhiteSpace(ar))
            {
                var combined = BuildServiceDisplayValue(en, ar);
                if (!string.IsNullOrWhiteSpace(combined))
                    names.Add(combined);
            }

            if (!names.Any())
            {
                var fallback = FirstNonEmpty(offer?.DeviceNameEn, offer?.DeviceNameAr, offer?.ServiceDescEn, offer?.ServiceDescAr);
                if (!string.IsNullOrWhiteSpace(fallback))
                    names.Add(TruncateForZohoPicklist(fallback));
            }

            return names.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static string MapOfferStatusToZohoStage(int status)
        {
            return status switch
            {
                (int)ClinicOfferEnum.Approve => "Approve",
                (int)ClinicOfferEnum.Comment => "Comment",
                (int)ClinicOfferEnum.InReview => "In review",
                _ => null
            };
        }

        private static string FirstNonEmpty(params string[] values)
        {
            if (values == null)
                return null;

            foreach (var value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                    return value.Trim();
            }

            return null;
        }

        private static string ExtractZohoRecordIdFromUpsertResponse(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return null;

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;
                if (!root.TryGetProperty("data", out var dataArray) || dataArray.ValueKind != JsonValueKind.Array || dataArray.GetArrayLength() == 0)
                    return null;

                var first = dataArray[0];
                if (first.TryGetProperty("details", out var details) && details.ValueKind == JsonValueKind.Object)
                {
                    var fromDetails = GetJsonPropAsString(details, "id", "Id", "ID");
                    if (!string.IsNullOrWhiteSpace(fromDetails))
                        return fromDetails;
                }

                return GetJsonPropAsString(first, "id", "Id", "ID");
            }
            catch
            {
                return null;
            }
        }

        private static string ExtractZohoErrorMessage(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return null;

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                if (!doc.RootElement.TryGetProperty("data", out var dataArray) || dataArray.ValueKind != JsonValueKind.Array || dataArray.GetArrayLength() == 0)
                    return null;

                var first = dataArray[0];
                var code = GetJsonPropAsString(first, "code", "Code");
                var message = GetJsonPropAsString(first, "message", "Message");

                if (!string.IsNullOrWhiteSpace(code) && !string.IsNullOrWhiteSpace(message))
                    return $"{code}: {message}";

                return message ?? code;
            }
            catch
            {
                return null;
            }
        }

        private int? NormalizeZohoIntegerValue(decimal? value, string fieldName, int offerId)
        {
            if (!value.HasValue)
                return null;

            var rounded = (int)Math.Round(value.Value, MidpointRounding.AwayFromZero);

            if (rounded > 999999)
            {
                _logger.LogWarning(
                    "Offer {OfferId}: {FieldName} value {OriginalValue} exceeds Zoho max length 6 digits. Capped to 999999.",
                    offerId,
                    fieldName,
                    value.Value);
                return 999999;
            }

            if (rounded < -999999)
            {
                _logger.LogWarning(
                    "Offer {OfferId}: {FieldName} value {OriginalValue} is below Zoho min length 6 digits. Capped to -999999.",
                    offerId,
                    fieldName,
                    value.Value);
                return -999999;
            }

            return rounded;
        }

        private async Task<bool> AddPickListValuesWithRetryAsync(string fieldId, string moduleApiName, List<string> values)
        {
            var fieldObject = new
            {
                id = fieldId,
                pick_list_values = values.Select(v => new { display_value = v, actual_value = v }).ToList()
            };

            var payload = new { fields = new[] { fieldObject } };
            var requestBody = JsonSerializer.Serialize(payload);
            var url = BuildApiUrl($"settings/fields/{fieldId}?module={Uri.EscapeDataString(moduleApiName)}");

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var content = new StringContent(requestBody, Encoding.UTF8, "application/json");
            var response = await client.PatchAsync(url, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                return true;

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                _logger.LogWarning("Offers picklist update received 401. Refreshing token and retrying once.");
                await RefreshAccessTokenAsync();

                using var retryClient = await GetAuthenticatedHttpClientAsync();
                retryClient.DefaultRequestHeaders.Accept.Clear();
                retryClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                using var retryContent = new StringContent(requestBody, Encoding.UTF8, "application/json");
                response = await retryClient.PatchAsync(url, retryContent);
                responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return true;
            }

            _logger.LogError(
                "Offers picklist update failed. FieldId={FieldId}, Module={Module}, Status={Status}, Body={Body}",
                fieldId,
                moduleApiName,
                response.StatusCode,
                string.IsNullOrWhiteSpace(responseBody)
                    ? "(empty)"
                    : (responseBody.Length > 1200 ? responseBody.Substring(0, 1200) + "..." : responseBody));

            return false;
        }

        private async Task<string> GetFieldIdAsync(string fieldApiName, string moduleApiName)
        {
            var url = BuildApiUrl($"settings/fields?module={Uri.EscapeDataString(moduleApiName)}");
            using var client = await GetAuthenticatedHttpClientAsync();
            var response = await client.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Failed to fetch fields metadata. Status: {response.StatusCode}, Body: {body}");

            try
            {
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                if (!TryGetFieldsArray(root, out var fieldsArray))
                {
                    var hint = BuildZohoSettingsErrorHint(body, moduleApiName);
                    throw new Exception($"Zoho fields response does not contain fields/data array. {hint} Body: {body}");
                }

                foreach (var field in fieldsArray.EnumerateArray())
                {
                    var apiName = GetJsonPropAsString(field, "api_name", "APIName", "ApiName");
                    if (!string.Equals(apiName, fieldApiName, StringComparison.OrdinalIgnoreCase))
                        continue;

                    var id = GetJsonPropAsString(field, "id", "Id", "ID");
                    if (!string.IsNullOrWhiteSpace(id))
                        return id;
                }

                throw new Exception($"Field '{fieldApiName}' was not found in module '{moduleApiName}'.");
            }
            catch
            {
                throw;
            }
        }

        private async Task<HashSet<string>> GetExistingPickListValuesAsync(string fieldId, string moduleApiName)
        {
            var url = BuildApiUrl($"settings/fields/{fieldId}?module={Uri.EscapeDataString(moduleApiName)}");
            using var client = await GetAuthenticatedHttpClientAsync();
            var response = await client.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Failed to fetch picklist values. Status: {response.StatusCode}, Body: {body}");

            var values = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (!TryGetFieldsArray(root, out var fieldsArray) || fieldsArray.GetArrayLength() == 0)
                return values;

            var field = fieldsArray[0];
            if (!field.TryGetProperty("pick_list_values", out var pickListValues) || pickListValues.ValueKind != JsonValueKind.Array)
                return values;

            foreach (var val in pickListValues.EnumerateArray())
            {
                var display = GetJsonPropAsString(val, "display_value", "DisplayValue", "value", "Value", "actual_value", "ActualValue");
                if (!string.IsNullOrWhiteSpace(display))
                    values.Add(display.Trim());
            }

            return values;
        }

        private static bool TryGetFieldsArray(JsonElement root, out JsonElement fieldsArray)
        {
            if (root.TryGetProperty("fields", out fieldsArray) && fieldsArray.ValueKind == JsonValueKind.Array)
                return true;

            if (root.TryGetProperty("data", out fieldsArray) && fieldsArray.ValueKind == JsonValueKind.Array)
                return true;

            fieldsArray = default;
            return false;
        }

        private static string BuildZohoSettingsErrorHint(string responseBody, string moduleApiName)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return string.Empty;

            if (responseBody.Contains("OAUTH_SCOPE_MISMATCH", StringComparison.OrdinalIgnoreCase) ||
                responseBody.Contains("ZohoCRM.settings.fields", StringComparison.OrdinalIgnoreCase))
            {
                return "Likely missing OAuth scopes: ZohoCRM.settings.fields.READ and ZohoCRM.settings.fields.UPDATE.";
            }

            if (responseBody.Contains("INVALID_MODULE", StringComparison.OrdinalIgnoreCase))
            {
                return $"Module '{moduleApiName}' may be invalid.";
            }

            return string.Empty;
        }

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

                var timeSinceLastRefresh = DateTime.UtcNow - _sharedLastTokenRefreshTime;
                if (timeSinceLastRefresh < TimeSpan.FromSeconds(2))
                    await Task.Delay(TimeSpan.FromSeconds(2) - timeSinceLastRefresh);

                using var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(30);

                var request = new Dictionary<string, string>
                {
                    { "grant_type", "refresh_token" },
                    { "client_id", _zohoSettings.ClientId },
                    { "client_secret", _zohoSettings.ClientSecret },
                    { "refresh_token", _zohoSettings.RefreshToken }
                };

                var response = await client.PostAsync(_zohoSettings.AuthUrl, new FormUrlEncodedContent(request));
                var body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Failed to refresh token. Status: {response.StatusCode}, Body: {body}");

                var tokenResponse = JsonSerializer.Deserialize<ZohoTokenResponse>(body,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (tokenResponse == null || string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
                    throw new Exception("Zoho token response did not contain access_token.");

                _sharedAccessToken = tokenResponse.AccessToken;
                _sharedTokenExpiryTime = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
                _sharedLastTokenRefreshTime = DateTime.UtcNow;

                return _sharedAccessToken;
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

        private string BuildApiUrl(string endpoint)
        {
            if (string.IsNullOrWhiteSpace(_zohoSettings?.ApiBaseUrl))
                throw new InvalidOperationException("Zoho API base URL is not configured.");

            var configuredBaseUrl = _zohoSettings.ApiBaseUrl.Trim();
            if (!configuredBaseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !configuredBaseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                configuredBaseUrl = "https://" + configuredBaseUrl.TrimStart('/');
            }

            return $"{configuredBaseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}";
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

        private static string BuildServiceDisplayValue(string name, string nameAr)
        {
            var en = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
            var ar = string.IsNullOrWhiteSpace(nameAr) ? null : nameAr.Trim();

            if (string.IsNullOrWhiteSpace(en))
                return null;

            if (string.IsNullOrWhiteSpace(ar))
                return TruncateForZohoPicklist(en);

            return TruncateForZohoPicklist($"{en}/{ar}");
        }

        private static string TruncateForZohoPicklist(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            var normalized = value.Trim();
            if (normalized.Length <= ZohoPicklistMaxLength)
                return normalized;

            return normalized.Substring(0, ZohoPicklistMaxLength - 3) + "...";
        }

        private static IEnumerable<IEnumerable<T>> Chunk<T>(IEnumerable<T> source, int size)
        {
            if (source == null)
                yield break;

            if (size <= 0)
                throw new ArgumentOutOfRangeException(nameof(size));

            var bucket = new List<T>(size);
            foreach (var item in source)
            {
                bucket.Add(item);
                if (bucket.Count < size)
                    continue;

                yield return bucket;
                bucket = new List<T>(size);
            }

            if (bucket.Count > 0)
                yield return bucket;
        }

        private sealed class ZohoTokenResponse
        {
            [JsonPropertyName("access_token")]
            public string AccessToken { get; set; }

            [JsonPropertyName("expires_in")]
            public int ExpiresIn { get; set; }
        }

        private sealed class ZohoOfferRecordPushDto
        {
            [JsonPropertyName("Name")]
            public string Name { get; set; }

            [JsonPropertyName("ClinicName")]
            public object ClinicName { get; set; }

            [JsonPropertyName("Doctor_offer")]
            public object DoctorOffer { get; set; }

            [JsonPropertyName("Phone")]
            public string Phone { get; set; }

            [JsonPropertyName("Service_Name")]
            public List<string> ServiceName { get; set; }

            [JsonPropertyName("Start_Date")]
            public DateTime? StartDate { get; set; }

            [JsonPropertyName("End_Date")]
            public DateTime? EndDate { get; set; }

            [JsonPropertyName("Service_Description")]
            public string ServiceDescription { get; set; }

            [JsonPropertyName("Price_Before")]
            public int? PriceBefore { get; set; }

            [JsonPropertyName("Discount")]
            public decimal? Discount { get; set; }

            [JsonPropertyName("Price_After")]
            public int? PriceAfter { get; set; }

            [JsonPropertyName("Doctor_Stage")]
            public string DoctorStage { get; set; }

            [JsonPropertyName("Record_Image")]
            public object RecordImage { get; set; }
        }
    }
}
