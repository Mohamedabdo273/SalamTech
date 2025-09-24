using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using SalamTech.BLL.Interfaces;

namespace SalamTech.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZohoController : ControllerBase
    {
        private readonly IZohoCrmService _zohoCrmService;
        private readonly ILogger<ZohoController> _logger;

        public ZohoController(IZohoCrmService zohoCrmService, ILogger<ZohoController> logger)
        {
            _zohoCrmService = zohoCrmService;
            _logger = logger;
        }

        // Trigger the import manually
        [HttpPost("import-users")]
        public async Task<IActionResult> ImportUsers()
        {
            try
            {
                var addedCount = await _zohoCrmService.ImportUsersFromZohoAsync();
                return Ok(new { added = addedCount });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while importing users from Zoho via endpoint");
                return StatusCode(500, new { message = "Error importing users from Zoho", error = ex.Message });
            }
        }
    }
}
