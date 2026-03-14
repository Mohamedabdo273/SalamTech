using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Interfaces;
using SalamTech.BLL.Services;
using System;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class ZohoPolyClinicController : ControllerBase
    {
        private readonly IPolyClinicService _polyClinicService;
        private readonly ILogger<ZohoPolyClinicController> _logger;
        private readonly IPolyClinic _polyClinic;

        public ZohoPolyClinicController(
            IPolyClinicService polyClinicService,
            ILogger<ZohoPolyClinicController> logger,
            IPolyClinic polyClinic)
        {
            _polyClinicService = polyClinicService ?? throw new ArgumentNullException(nameof(polyClinicService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this._polyClinic = polyClinic;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var records = await _polyClinicService.GetAllPolyClinicsAsync();
                return Ok(new
                {
                    success = true,
                    data = records
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PolyClinic list from Zoho");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string zohoId = null, [FromQuery] string code = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(zohoId) && string.IsNullOrWhiteSpace(code))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Pass either zohoId or code"
                    });
                }

                var record = await _polyClinicService.GetPolyClinicAsync(zohoId, code);
                if (record == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "PolyClinic record not found"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = record
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PolyClinic from Zoho");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet("by-zoho-id/{zohoId}")]
        public async Task<IActionResult> GetByZohoId(string zohoId)
        {
            try
            {
                var record = await _polyClinicService.GetPolyClinicByZohoIdAsync(zohoId);
                if (record == null)
                    return NotFound(new { success = false, message = "PolyClinic record not found" });

                return Ok(new { success = true, data = record });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PolyClinic by ZohoId: {ZohoId}", zohoId);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("by-code/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            try
            {
                var record = await _polyClinicService.GetPolyClinicByCodeAsync(code);
                if (record == null)
                    return NotFound(new { success = false, message = "PolyClinic record not found" });

                return Ok(new { success = true, data = record });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PolyClinic by Code: {Code}", code);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("file-uploads")]
        public async Task<IActionResult> GetFileUploads([FromQuery] string zohoId = null, [FromQuery] string code = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(zohoId) && string.IsNullOrWhiteSpace(code))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Pass either zohoId or code"
                    });
                }

                var record = await _polyClinicService.GetPolyClinicAsync(zohoId, code);
                if (record == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "PolyClinic record not found"
                    });
                }

                var files = _polyClinicService.GetPolyClinicFileUploadReferences(record);
                return Ok(new
                {
                    success = true,
                    polyClinicId = record.Id,
                    code = record.Code,
                    fileUploads = files
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PolyClinic file uploads from Zoho");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost("file-uploads/download")]
        public async Task<IActionResult> DownloadFileUploads([FromQuery] string zohoId = null, [FromQuery] string code = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(zohoId) && string.IsNullOrWhiteSpace(code))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Pass either zohoId or code"
                    });
                }

                var record = await _polyClinicService.GetPolyClinicAsync(zohoId, code);
                if (record == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "PolyClinic record not found"
                    });
                }

                var savedFiles = await _polyClinicService.DownloadPolyClinicFileUploadsAsync(record);
                return Ok(new
                {
                    success = true,
                    polyClinicId = record.Id,
                    code = record.Code,
                    downloadedFiles = savedFiles
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading PolyClinic file uploads from Zoho");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost("create-from-zoho")]
        public async Task<IActionResult> CreateFromZoho([FromQuery] string zohoId = null, [FromQuery] string code = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(zohoId) && string.IsNullOrWhiteSpace(code))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Pass either zohoId or code"
                    });
                }

                var result = await _polyClinicService.CreatePolyClinicFromZohoAsync(zohoId, code);
                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "PolyClinic record not found in Zoho"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating PolyClinic from Zoho. ZohoId: {ZohoId}, Code: {Code}", zohoId, code);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost("health-entities/pull/{zohoId}")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Response<object>>> PullHealthEntityByZohoId(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                return BadRequest(new Response<object>
                {
                    Success = false,
                    Message = "zohoId is required",
                    MessageCode = StatusCodes.Status400BadRequest
                });
            }

            try
            {
                var id = await _polyClinic.UpsertHealthEntityFromProductAsync(zohoId);
                if (id == null)
                {
                    return NotFound(new Response<object>
                    {
                        Success = false,
                        Message = $"Zoho Product not found or failed to upsert. ZohoId: {zohoId}",
                        MessageCode = StatusCodes.Status404NotFound
                    });
                }

                return new Response<object>
                {
                    Success = true,
                    Message = "HealthEntity upserted successfully",
                    Data = new { HealthEntityId = id },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pulling HealthEntity from Zoho by ZohoId: {ZohoId}", zohoId);
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<object>
                {
                    Success = false,
                    Message = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }
    }
}
