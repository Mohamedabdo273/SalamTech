using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO.HealthEntityDto;
using SixLabors.ImageSharp;
using System;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class LabController : BaseController
    {
        private readonly IHealthEntityBLL _healthEntityBLL;
        private readonly IConfiguration _configuration;

        public LabController(IHealthEntityBLL healthEntityBLL, IConfiguration configuration)
        {
            _healthEntityBLL = healthEntityBLL;
            _configuration = configuration;
        }

        // ── Registration ──────────────────────────────────────────────────────────────

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CreateLabOwner([FromForm] CreateLabOwnerDto dto, IFormFile idFrontImage, IFormFile idBackImage)
        {
            try
            {
                string frontImagePath = null;
                string backImagePath = null;
                var reSizeImage = new ReSizeImage();

                if (idFrontImage != null && idFrontImage.Length > 0)
                {
                    var imageResize = reSizeImage.ResizeImage(Image.Load(idFrontImage.OpenReadStream()), 700, 700);
                    frontImagePath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Lab_Owner");
                }

                if (idBackImage != null && idBackImage.Length > 0)
                {
                    var imageResize = reSizeImage.ResizeImage(Image.Load(idBackImage.OpenReadStream()), 700, 700);
                    backImagePath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Lab_Owner");
                }

                var response = await _healthEntityBLL.CreateLabOwner(dto, frontImagePath, backImagePath);
                if (response.Success) return Ok(response);
                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CreateLabInfo([FromForm] CreateLabInfoDto dto, IFormFile logo)
        {
            try
            {
                string logoPath = null;
                if (logo != null && logo.Length > 0)
                {
                    var reSizeImage = new ReSizeImage();
                    var imageResize = reSizeImage.ResizeImage(Image.Load(logo.OpenReadStream()), 700, 700);
                    logoPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Lab_Logo");
                }

                var response = await _healthEntityBLL.CreateLabInfo(dto, logoPath);
                if (response.Success) return Ok(response);
                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

[Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetLabInfo()
        {
            var userId = GetUserIdFromToken();
            var response = await _healthEntityBLL.GetLabInfo(int.Parse(userId));
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        // ── Dashboard ─────────────────────────────────────────────────────────────────

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetLabDashboard(DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            if (dateTo == null) dateTo = DateTime.Now.Date;
            if (dateFrom == null) dateFrom = DateTime.Now.Date;

            var response = await _healthEntityBLL.GetLabDashboard(int.Parse(userId), lang, dateFrom.Value, dateTo.Value);
            if (response.Success) return Ok(response);
            return Unauthorized(new { message = "Unauthorized", messageCode = 401, success = false, Data = "" });
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetLabAppointments(string patientName = null, DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetBranchAppointments(int.Parse(userId), lang, patientName, dateFrom, dateTo);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> ChangeLabAppointmentStatus([FromBody] StatusDto statusDto)
        {
            var response = await _healthEntityBLL.ChangeAppointmentStatus(statusDto);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CancelLabAppointment([FromBody] CancelAppointment cancelRequest)
        {
            var response = await _healthEntityBLL.CancelAppointmentAsync(cancelRequest);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        // ── Lab Services (Tests) ──────────────────────────────────────────────────────

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetLabServices(int labId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetLabServices(labId, lang);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetLabAvailability(int labId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetLabAvailabilityByLabId(labId, lang);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> AddLabService([FromBody] AddLabServiceDto dto)
        {
            var response = await _healthEntityBLL.AddLabService(dto);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpPut]
        public async Task<IActionResult> UpdateLabService([FromBody] UpdateLabServiceDto dto)
        {
            var response = await _healthEntityBLL.UpdateLabService(dto);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpDelete]
        public async Task<IActionResult> DeleteLabService(int labId, int serviceId)
        {
            var response = await _healthEntityBLL.DeleteLabService(labId, serviceId);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        // ── Lab Availability ──────────────────────────────────────────────────────────

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CreateLabAvailability([FromBody] CreateLabAvailabilityDto dto)
        {
            var response = await _healthEntityBLL.CreateLabAvailability(dto);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpPut]
        public async Task<IActionResult> EditLabAvailability([FromBody] EditLabAvailabilityDto dto)
        {
            var response = await _healthEntityBLL.EditLabAvailability(dto);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpDelete]
        public async Task<IActionResult> DeleteLabAvailability(int id)
        {
            var response = await _healthEntityBLL.DeleteLabAvailability(id);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        // ── Helpers ───────────────────────────────────────────────────────────────────

        private async Task<string> UploadImageToBlobAsync(Image image, string blobFolder)
        {
            var connectionString = _configuration["AzureBlob:ConnectionString"];
            if (string.IsNullOrWhiteSpace(connectionString)) return null;

            var containerName = _configuration["AzureBlob:ContainerName"] ?? "images";
            var blobPath = $"{blobFolder.Trim('/')}/{Guid.NewGuid():N}.jpg";

            var containerClient = new BlobContainerClient(connectionString, containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            var blobClient = containerClient.GetBlobClient(blobPath);
            using var stream = new System.IO.MemoryStream();
            image.SaveAsJpeg(stream);
            stream.Position = 0;

            await blobClient.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = "image/jpeg" }
            });

            return blobClient.Uri.ToString();
        }
    }
}
