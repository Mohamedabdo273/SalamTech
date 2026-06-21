using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Interfaces;
using SalamTech.DTO.ZohoCRM;
using System;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZohoPatientController : ControllerBase
    {
        private readonly IZohoPatientService _zohoPatientService;
        private readonly ILogger<ZohoPatientController> _logger;

        public ZohoPatientController(
            IZohoPatientService zohoPatientService,
            ILogger<ZohoPatientController> logger)
        {
            _zohoPatientService = zohoPatientService ?? throw new ArgumentNullException(nameof(zohoPatientService));
            _logger             = logger             ?? throw new ArgumentNullException(nameof(logger));
        }

        // ════════════════════════════════════════════════════════════
        // PUSH  —  local DB → Zoho CRM
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Sync a batch of patients from the local database to Zoho CRM (Accounts module).
        /// Uses skip/take for pagination. Phone_1 is the duplicate-check field.
        /// </summary>
        /// <param name="skip">Number of records to skip.</param>
        /// <param name="take">Number of records to process.</param>
        [HttpPost("sync-patients")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> SyncPatients(
            [FromQuery] int skip = 0,
            [FromQuery] int take = 50)
        {
            if (take <= 0)
                return BadRequest(new Response<object>
                {
                    Success = false,
                    Message = "take must be greater than zero",
                    MessageCode = StatusCodes.Status400BadRequest
                });

            try
            {
                _logger.LogInformation("SyncPatients → Zoho CRM. skip={Skip}, take={Take}", skip, take);
                var result = await _zohoPatientService.SyncPatientsToZohoAsync(skip, take);

                return new Response<object>
                {
                    Success     = result,
                    Message     = result ? "Patients synced successfully" : "Some patients failed to sync — check logs",
                    Data        = new { Success = result },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing patients to Zoho CRM");
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<object>
                {
                    Success     = false,
                    Message     = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        // ════════════════════════════════════════════════════════════
        // PULL  —  Zoho CRM → local DB  (upsert)
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Pull a patient from Zoho CRM by phone and upsert into the local database.
        /// Creates a new User + Patient if not found locally; updates existing records otherwise.
        /// Returns 404 if no CRM record exists for the given phone.
        /// </summary>
        /// <param name="phone">Patient phone number to search in Zoho (Phone_1 field).</param>
        [HttpPost("pull-patient-by-phone")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> PullPatientByPhone([FromQuery] string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return BadRequest(new Response<object>
                {
                    Success     = false,
                    Message     = "phone is required",
                    MessageCode = StatusCodes.Status400BadRequest
                });

            try
            {
                _logger.LogInformation("PullPatientByPhone — phone={Phone}", phone);
                var result = await _zohoPatientService.UpsertPatientFromZohoByPhoneAsync(phone.Trim());

                if (!result)
                    return NotFound(new Response<object>
                    {
                        Success     = false,
                        Message     = $"No patient found in Zoho CRM with phone: {phone}",
                        MessageCode = StatusCodes.Status404NotFound
                    });

                return new Response<object>
                {
                    Success     = true,
                    Message     = "Patient pulled from Zoho and upserted locally",
                    Data        = new { Phone = phone },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pulling patient from Zoho. phone={Phone}", phone);
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<object>
                {
                    Success     = false,
                    Message     = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Fetch a single patient from Zoho CRM by Zoho record ID and upsert into the local database.
        /// Match priority: Code → ZohoId → Phone. Creates if not found, updates if found.
        /// </summary>
        [HttpPost("upsert-by-zoho-id")]
        public async Task<ActionResult<Response<object>>> UpsertPatientByZohoId([FromForm]string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                return BadRequest(new Response<object> { Success = false, Message = "zohoId is required", MessageCode = StatusCodes.Status400BadRequest });

            try
            {
                _logger.LogInformation("UpsertPatientByZohoId — zohoId={ZohoId}", zohoId);
                var (action, patientId) = await _zohoPatientService.UpsertPatientFromZohoByIdAsync(zohoId.Trim());

                if (action == "SKIPPED")
                    return NotFound(new Response<object> { Success = false, Message = $"No patient found in Zoho CRM with id: {zohoId}", MessageCode = StatusCodes.Status404NotFound });

                return new Response<object>
                {
                    Success     = action != "FAILED",
                    Message     = action == "CREATED" ? "Patient created from Zoho" : "Patient updated from Zoho",
                    Data        = new { Action = action, PatientId = patientId, ZohoId = zohoId },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting patient from Zoho. zohoId={ZohoId}", zohoId);
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<object> { Success = false, Message = ex.Message, MessageCode = StatusCodes.Status500InternalServerError });
            }
        }

        /// <summary>
        /// Pull all patients from Zoho CRM (Accounts) and upsert into the local database.
        /// Match priority: Code → ZohoId → Phone. Creates new records or updates existing ones.
        /// </summary>
        [HttpPost("import-patients")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> ImportPatients(
            [FromQuery] int skip = 0,
            [FromQuery] int take = 200)
        {
            if (take <= 0)
                return BadRequest(new Response<object>
                {
                    Success = false,
                    Message = "take must be greater than zero",
                    MessageCode = StatusCodes.Status400BadRequest
                });

            try
            {
                _logger.LogInformation("ImportPatients ← Zoho CRM. skip={Skip}, take={Take}", skip, take);
                var (created, updated, failed) = await _zohoPatientService.ImportPatientsFromZohoAsync(skip, take);

                return new Response<object>
                {
                    Success     = failed == 0,
                    Message     = $"Import complete — Created: {created}, Updated: {updated}, Failed: {failed}",
                    Data        = new { Skip = skip, Take = take, Created = created, Updated = updated, Failed = failed },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing patients from Zoho CRM");
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<object>
                {
                    Success     = false,
                    Message     = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        // ════════════════════════════════════════════════════════════
        // READ-ONLY from Zoho  (no local DB change)
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Read patient data from Zoho CRM by phone number. Does NOT modify the local database.
        /// </summary>
        /// <param name="phone">Patient phone number (searches Phone_1 field).</param>
        [HttpGet("patient/by-phone/{phone}")]
        [ProducesResponseType(typeof(Response<ZohoPatientDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<ZohoPatientDto>>> GetPatientByPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return BadRequest(new Response<object>
                {
                    Success     = false,
                    Message     = "phone is required",
                    MessageCode = StatusCodes.Status400BadRequest
                });

            try
            {
                _logger.LogInformation("GetPatientByPhone — phone={Phone}", phone);
                var patient = await _zohoPatientService.PullPatientFromZohoByPhoneAsync(phone.Trim());

                if (patient == null)
                    return NotFound(new Response<object>
                    {
                        Success     = false,
                        Message     = $"Patient not found in Zoho CRM with phone: {phone}",
                        MessageCode = StatusCodes.Status404NotFound
                    });

                return new Response<ZohoPatientDto>
                {
                    Success     = true,
                    Message     = "Patient retrieved from Zoho CRM",
                    Data        = patient,
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching patient from Zoho. phone={Phone}", phone);
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<ZohoPatientDto>
                {
                    Success     = false,
                    Message     = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Read patient data from Zoho CRM by Zoho record ID. Does NOT modify the local database.
        /// </summary>
        /// <param name="zohoId">Zoho CRM record ID.</param>
        [HttpGet("patient/by-zoho-id/{zohoId}")]
        [ProducesResponseType(typeof(Response<ZohoPatientDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<ZohoPatientDto>>> GetPatientByZohoId(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                return BadRequest(new Response<object>
                {
                    Success     = false,
                    Message     = "zohoId is required",
                    MessageCode = StatusCodes.Status400BadRequest
                });

            try
            {
                _logger.LogInformation("GetPatientByZohoId — zohoId={ZohoId}", zohoId);
                var patient = await _zohoPatientService.PullPatientFromZohoByIdAsync(zohoId.Trim());

                if (patient == null)
                    return NotFound(new Response<object>
                    {
                        Success     = false,
                        Message     = $"Patient not found in Zoho CRM with id: {zohoId}",
                        MessageCode = StatusCodes.Status404NotFound
                    });

                return new Response<ZohoPatientDto>
                {
                    Success     = true,
                    Message     = "Patient retrieved from Zoho CRM",
                    Data        = patient,
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching patient from Zoho. zohoId={ZohoId}", zohoId);
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<ZohoPatientDto>
                {
                    Success     = false,
                    Message     = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }
    }
}
