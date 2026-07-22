using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalamTech.BLL.Interfaces;
using SalamTech.Core.Entities;
using SalamTech.DTO.ZohoCRM;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SalamTech.BLL.Services
{
    public class ZohoQandAService : IZohoQandAService
    {
        private readonly ILogger<ZohoQandAService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ZohoSettings _zohoSettings;
        private readonly IRepository<QandA> _qandARepository;
        private readonly IRepository<QandA_Answers> _qandAAnswersRepository;
        private readonly IRepository<Patient> _patientRepository;
        private readonly IRepository<Specialist> _specialistRepository;
        private readonly IZohoTokenService _zohoTokenService;

        private const string QandAModuleEndpoint = "CustomModule15";
        private const string UpsertAction = "/upsert";

        public ZohoQandAService(
            ILogger<ZohoQandAService> logger,
            IHttpClientFactory httpClientFactory,
            IOptions<ZohoSettings> zohoOptions,
            IRepository<QandA> qandARepository,
            IRepository<QandA_Answers> qandAAnswersRepository,
            IRepository<Patient> patientRepository,
            IRepository<Specialist> specialistRepository,
            IZohoTokenService zohoTokenService)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _zohoSettings = zohoOptions?.Value ?? new ZohoSettings();
            _qandARepository = qandARepository;
            _qandAAnswersRepository = qandAAnswersRepository;
            _patientRepository = patientRepository;
            _specialistRepository = specialistRepository;
            _zohoTokenService = zohoTokenService;
        }

        public async Task<ZohoQandAPushResultDto> PushQandAByIdAsync(int qandAId)
        {
            var result = new ZohoQandAPushResultDto();

            try
            {
                var qandA = _qandARepository.GetById(qandAId);
                if (qandA == null)
                {
                    result.Success = false;
                    result.Message = $"QandA #{qandAId} not found";
                    return result;
                }

                var patient = _patientRepository.GetById(qandA.PatientID);
                var specialist = _specialistRepository.GetById(qandA.SpecialistID);

                var answers = _qandAAnswersRepository.GetAll()
                    .Where(a => a.QandAID == qandAId && !a.IsCancelled)
                    .OrderByDescending(a => a.AnswerDate)
                    .ToList();

                var latestAnswer = answers.FirstOrDefault();

                var record = new ZohoQandAPushDto
                {
                    Name              = $"{patient?.FullName ?? "Patient"} - {qandA.QDate:yyyy-MM-dd}",
                    QandAId           = qandA.id,
                    Question          = qandA.Question,
                    PatientName       = patient?.FullName,
                    SpecialistName    = specialist?.NameAr ?? specialist?.Name,
                    PrevSurgery       = qandA.PrevSurgery,
                    ChronicDisease    = qandA.Chronic_disease,
                    IsForMe           = qandA.IsForMe == true,
                    Gender            = qandA.GenderID == 1 ? "Male" : "Female",
                    Age               = qandA.Age,
                    QuestionDate      = (qandA.QDate ?? DateTime.Now).ToString("yyyy-MM-ddTHH:mm:sszzz"),
                    HasDoctorResponse = latestAnswer != null,
                    DoctorAnswer      = latestAnswer?.Answer
                };

                var pushed = await PushRecordToZohoAsync(record);
                result.Success = pushed;
                result.Message = pushed ? "Pushed successfully" : "Failed to push to Zoho";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pushing QandA #{QandAId} to Zoho", qandAId);
                result.Success = false;
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ZohoQandAPushResultDto> UpdateDoctorAnswerInZohoAsync(int qandAId)
        {
            var result = new ZohoQandAPushResultDto();
            try
            {
                // Get latest doctor answer from local DB
                var latestAnswer = _qandAAnswersRepository.GetAll()
                    .Where(a => a.QandAID == qandAId && !a.IsCancelled)
                    .OrderByDescending(a => a.AnswerDate)
                    .FirstOrDefault();

                if (latestAnswer == null)
                {
                    result.Success = false;
                    result.Message = $"No answer found for QandA #{qandAId}";
                    return result;
                }

                using var client = await GetAuthenticatedHttpClientAsync();

                // Search Zoho CustomModule15 for record with QandA_ID = qandAId
                var searchUrl = BuildApiUrl($"CustomModule15/search?criteria=(QandA_ID:equals:{qandAId})&fields=id,QandA_ID");
                var searchResp = await client.GetAsync(searchUrl);
                var searchBody = await searchResp.Content.ReadAsStringAsync();

                string zohoRecordId = null;
                if (searchResp.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(searchBody);
                    if (doc.RootElement.TryGetProperty("data", out var dataArr))
                    {
                        var first = dataArr.EnumerateArray().FirstOrDefault();
                        if (first.TryGetProperty("id", out var idProp))
                            zohoRecordId = idProp.GetString();
                    }
                }

                if (string.IsNullOrWhiteSpace(zohoRecordId))
                {
                    result.Success = false;
                    result.Message = $"No Zoho record found for QandA_ID={qandAId}";
                    return result;
                }

                // Update only Doctor_Answer and Has_Doctor_Response
                var updatePayload = new
                {
                    data = new[]
                    {
                        new
                        {
                            id = zohoRecordId,
                            Has_Doctor_Response = true,
                            Doctor_Answer = latestAnswer.Answer
                        }
                    }
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(updatePayload),
                    Encoding.UTF8,
                    "application/json");

                var updateUrl = BuildApiUrl("CustomModule15");
                var updateResp = await client.PutAsync(updateUrl, content);
                var updateBody = await updateResp.Content.ReadAsStringAsync();

                if (!updateResp.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to update doctor answer in Zoho. Status: {Status}, Body: {Body}",
                        updateResp.StatusCode, updateBody);
                    result.Success = false;
                    result.Message = $"Zoho update failed: {updateBody}";
                    return result;
                }

                _logger.LogInformation("Updated doctor answer in Zoho for QandA_ID={QandAId} ZohoId={ZohoId}", qandAId, zohoRecordId);
                result.Success = true;
                result.Message = "Doctor answer updated in Zoho successfully";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating doctor answer in Zoho for QandA #{QandAId}", qandAId);
                result.Success = false;
                result.Message = ex.Message;
            }
            return result;
        }

        private static string WrapAsHtml(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;
            return $"<div>{System.Net.WebUtility.HtmlEncode(text)}</div>";
        }

        private async Task<bool> PushRecordToZohoAsync(ZohoQandAPushDto record)
        {
            using var client = await GetAuthenticatedHttpClientAsync();

            var requestData = new Dictionary<string, object>
            {
                ["data"] = new[] { record },
                ["duplicate_check_fields"] = new[] { "QandA_ID" }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestData),
                Encoding.UTF8,
                "application/json");

            var url = BuildApiUrl(QandAModuleEndpoint + UpsertAction);
            var response = await client.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to push QandA to Zoho. Status: {StatusCode}, Error: {Error}",
                    response.StatusCode, responseContent);
                return false;
            }

            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                if (doc.RootElement.TryGetProperty("data", out var dataArray) && dataArray.ValueKind == JsonValueKind.Array)
                {
                    var first = dataArray.EnumerateArray().FirstOrDefault();
                    if (first.ValueKind != JsonValueKind.Undefined &&
                        first.TryGetProperty("status", out var status))
                    {
                        return status.GetString()?.Equals("success", StringComparison.OrdinalIgnoreCase) == true;
                    }
                }
            }
            catch { }

            return true;
        }

        private async Task<HttpClient> GetAuthenticatedHttpClientAsync()
        {
            var token = await _zohoTokenService.GetAccessTokenAsync();
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromMinutes(3);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Zoho-oauthtoken", token);
            return client;
        }

        private string BuildApiUrl(string endpoint)
        {
            if (string.IsNullOrEmpty(_zohoSettings?.ApiBaseUrl))
                throw new InvalidOperationException("Zoho API base URL is not configured");

            return $"{_zohoSettings.ApiBaseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}";
        }
    }
}
