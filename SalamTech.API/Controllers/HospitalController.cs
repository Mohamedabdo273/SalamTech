using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Interfaces;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.Hospital;
using SalamTech.DTO.HealthEntityDto;
using SixLabors.ImageSharp;
using System;
using System.IO;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class HospitalController : BaseController
    {
        private readonly IHospitalBLL _hospitalBLL;
        private readonly IDoctorDashboardBLL _dashboardBLL;
        private readonly IConfiguration _configuration;
        private readonly IUserBLL _userBLL;

        public HospitalController(IHospitalBLL hospitalBLL, IDoctorDashboardBLL dashboardBLL, IConfiguration configuration, IUserBLL userBLL)
        {
            _hospitalBLL = hospitalBLL;
            _dashboardBLL = dashboardBLL;
            _configuration = configuration;
            _userBLL = userBLL;
        }

        // ══════════════════════════════════════════════════════════════
        // Registration Flow (Owner → BackImg → Info)
        // ══════════════════════════════════════════════════════════════

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OwnerIdDto>> CreateHospitalOwner([FromForm] HospitalOwnerDTO ownerDTO, IFormFile ID_Front, IFormFile ID_Back)
        {
            try
            {
                var frontPath = "";
                var backPath = "";
                ReSizeImage reSizeImage = new ReSizeImage();

                if (ID_Front != null)
                {
                    var validation = reSizeImage.CheckImageSizeExtension(ID_Front.FileName, ID_Front.Length);
                    if (validation != null)
                        return BadRequest(new BaseResponse { Message = validation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                    var resized = reSizeImage.ResizeImage(Image.Load(ID_Front.OpenReadStream()), 700, 700);
                    frontPath = await UploadImageToBlobAsync(resized, "HealthEntity/Hospital_Owner");
                    if (string.IsNullOrWhiteSpace(frontPath))
                        return StatusCode(500, new BaseResponse { Message = "Failed to upload ID Front image", MessageCode = 500, Sucess = false });
                }

                if (ID_Back != null)
                {
                    var validation = reSizeImage.CheckImageSizeExtension(ID_Back.FileName, ID_Back.Length);
                    if (validation != null)
                        return BadRequest(new BaseResponse { Message = validation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                    var resized = reSizeImage.ResizeImage(Image.Load(ID_Back.OpenReadStream()), 700, 700);
                    backPath = await UploadImageToBlobAsync(resized, "HealthEntity/Hospital_Owner");
                    if (string.IsNullOrWhiteSpace(backPath))
                        return StatusCode(500, new BaseResponse { Message = "Failed to upload ID Back image", MessageCode = 500, Sucess = false });
                }

                var response = await _hospitalBLL.CreateHospitalOwnerAsync(ownerDTO, frontPath, backPath);
                if (response == null) return Unauthorized(new BaseResponse { MessageCode = 404 });
                return response.Success ? Ok(response) : BadRequest(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<InfoIDDto>> CreateHospitalInfo([FromBody] HospitalInfoDTO info)
        {
            try
            {
                var response = await _hospitalBLL.CreateHospitalInfoAsync(info, "");
                if (response == null) return Unauthorized(new BaseResponse { MessageCode = 404 });
                return response.Success ? Ok(response) : BadRequest(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> UploadHospitalLogo(int HospitalInfoID, IFormFile Logo)
        {
            try
            {
                if (Logo == null)
                    return BadRequest(new BaseResponse { Message = "No image provided", MessageCode = 400, Sucess = false });

                ReSizeImage reSizeImage = new ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(Logo.FileName, Logo.Length);
                if (imageValidation != null)
                    return BadRequest(new BaseResponse { Message = imageValidation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                var imageResize = reSizeImage.ResizeImage(Image.Load(Logo.OpenReadStream()), 700, 700);
                var dbPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Hospital_Logo");
                if (string.IsNullOrWhiteSpace(dbPath))
                    return StatusCode(500, new BaseResponse { Message = "Failed to upload image", MessageCode = 500, Sucess = false });

                var result = await _hospitalBLL.UpdateHospitalLogoAsync(HospitalInfoID, dbPath);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult> UploadHospitalInfoImage(int InfoID, IFormFile TaxCertificateImage)
        {
            try
            {
                if (TaxCertificateImage == null)
                    return BadRequest(new BaseResponse { Message = "No image provided", MessageCode = 400, Sucess = false });

                ReSizeImage reSizeImage = new ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(TaxCertificateImage.FileName, TaxCertificateImage.Length);
                if (imageValidation != null)
                    return BadRequest(new BaseResponse { Message = imageValidation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                var imageResize = reSizeImage.ResizeImage(Image.Load(TaxCertificateImage.OpenReadStream()), 700, 700);
                var dbPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Hospital_Info");
                if (string.IsNullOrWhiteSpace(dbPath))
                    return StatusCode(500, new BaseResponse { Message = "Failed to upload image", MessageCode = 500, Sucess = false });

                var response = await _hospitalBLL.UpdateHospitalInfoImageAsync(InfoID, dbPath);
                return response.Success ? Ok(response) : BadRequest(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetHospitalDashboard(int HospitalInfoID, int? DoctorID, DateTime? DateFrom, DateTime? DateTo, int? ClinicID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var from = DateFrom ?? DateTime.Today;
            var to = DateTo ?? DateTime.Today;
            var result = await _dashboardBLL.GetHospitalDashboard(HospitalInfoID, DoctorID, from, to, ClinicID, lang);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetHospitalInfoByID(int InfoID)
        {
            setCulture(Request.Path);
            var result = await _hospitalBLL.GetHospitalInfoByIdAsync(InfoID, Request.Path.ToUriComponent().Split('/')[2]);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> UpdateHospitalOwner([FromForm] HospitalOwnerDTO ownerDTO, IFormFile ID_Front, IFormFile ID_Back)
        {
            try
            {
                var frontPath = "";
                var backPath = "";
                ReSizeImage reSizeImage = new ReSizeImage();

                if (ID_Front != null)
                {
                    var validation = reSizeImage.CheckImageSizeExtension(ID_Front.FileName, ID_Front.Length);
                    if (validation != null)
                        return BadRequest(new BaseResponse { Message = validation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });
                    var resized = reSizeImage.ResizeImage(Image.Load(ID_Front.OpenReadStream()), 700, 700);
                    frontPath = await UploadImageToBlobAsync(resized, "HealthEntity/Hospital_Owner");
                }

                if (ID_Back != null)
                {
                    var validation = reSizeImage.CheckImageSizeExtension(ID_Back.FileName, ID_Back.Length);
                    if (validation != null)
                        return BadRequest(new BaseResponse { Message = validation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });
                    var resized = reSizeImage.ResizeImage(Image.Load(ID_Back.OpenReadStream()), 700, 700);
                    backPath = await UploadImageToBlobAsync(resized, "HealthEntity/Hospital_Owner");
                }

                var response = await _hospitalBLL.UpdateHospitalOwnerAsync(ownerDTO, frontPath, backPath);
                if (response == null) return Unauthorized(new BaseResponse { MessageCode = 404 });
                return response.Success ? Ok(response) : BadRequest(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> UpdateHospitalInfo([FromForm] HospitalInfoDTO info, IFormFile TaxCertificateImage)
        {
            try
            {
                var dbPath = "";
                if (TaxCertificateImage != null)
                {
                    ReSizeImage reSizeImage = new ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(TaxCertificateImage.FileName, TaxCertificateImage.Length);
                    if (imageValidation == null)
                    {
                        var imageResize = reSizeImage.ResizeImage(Image.Load(TaxCertificateImage.OpenReadStream()), 700, 700);
                        dbPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Hospital_Info");
                        if (string.IsNullOrWhiteSpace(dbPath))
                            return StatusCode(500, new BaseResponse { Message = "Failed to upload image", MessageCode = 500, Sucess = false });
                    }
                    else
                        return BadRequest(new BaseResponse { Message = imageValidation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });
                }

                var response = await _hospitalBLL.UpdateHospitalInfoAsync(info, dbPath);
                if (response == null) return Unauthorized(new BaseResponse { MessageCode = 404 });
                return response.Success ? Ok(response) : BadRequest(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        // ══════════════════════════════════════════════════════════════
        // Clinics
        // ══════════════════════════════════════════════════════════════

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CreateHospitalClinic([FromBody] CreateHospitalClinicDto dto)
        {
            try
            {
                var userId = GetUserIdFromToken();
                int.TryParse(userId, out int userIdInt);
                var result = await _hospitalBLL.CreateHospitalClinicAsync(dto, "", userIdInt);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> UploadHospitalClinicLogo(int ClinicId, IFormFile clinicLogo)
        {
            try
            {
                if (clinicLogo == null)
                    return BadRequest(new BaseResponse { Message = "No image provided", MessageCode = 400, Sucess = false });

                ReSizeImage reSizeImage = new ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(clinicLogo.FileName, clinicLogo.Length);
                if (imageValidation != null)
                    return BadRequest(new BaseResponse { Message = imageValidation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                var imageResize = reSizeImage.ResizeImage(Image.Load(clinicLogo.OpenReadStream()), 700, 700);
                var dbPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Hospital_Clinic");
                if (string.IsNullOrWhiteSpace(dbPath))
                    return StatusCode(500, new BaseResponse { Message = "Failed to upload image", MessageCode = 500, Sucess = false });

                var result = await _hospitalBLL.UpdateHospitalClinicLogoAsync(ClinicId, dbPath);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetHospitalClinicList(int HospitalInfoID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _hospitalBLL.GetHospitalClinicListAsync(HospitalInfoID, lang);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // ══════════════════════════════════════════════════════════════
        // Doctors
        // ══════════════════════════════════════════════════════════════

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> AddDoctorToHospital([FromBody] AddDoctorToDepartmentDto dto)
        {
            try
            {
                var result = await _hospitalBLL.AddDoctorToDepartmentAsync(dto);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetHospitalDoctorList(int departmentId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _hospitalBLL.GetDoctorsByDepartmentAsync(departmentId, lang);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> RemoveDoctorFromHospital(int healthEntityDoctorId)
        {
            var result = await _hospitalBLL.RemoveDoctorFromDepartmentAsync(healthEntityDoctorId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // ══════════════════════════════════════════════════════════════
        // Commented — replaced by Owner/Info registration flow above
        // ══════════════════════════════════════════════════════════════

        //[HttpPost("CreateHospital")]
        //public async Task<IActionResult> CreateHospital([FromRoute] string culture, [FromBody] CreateHospitalDto dto)
        //{
        //    setCulture(Request.Path);
        //    var result = await _hospitalBLL.CreateHospitalAsync(dto);
        //    return Ok(result);
        //}

        //[HttpPut("UpdateHospital")]
        //public async Task<IActionResult> UpdateHospital([FromRoute] string culture, [FromBody] UpdateHospitalDto dto)
        //{
        //    setCulture(Request.Path);
        //    var result = await _hospitalBLL.UpdateHospitalAsync(dto);
        //    return Ok(result);
        //}

        //[HttpGet("GetHospitalById/{hospitalId}")]
        //public async Task<IActionResult> GetHospitalById([FromRoute] string culture, int hospitalId)
        //{
        //    setCulture(Request.Path);
        //    var result = await _hospitalBLL.GetHospitalByIdAsync(hospitalId, culture);
        //    return Ok(result);
        //}

        //[HttpGet("GetAllHospitals")]
        //public async Task<IActionResult> GetAllHospitals([FromRoute] string culture, [FromQuery] int? cityId, [FromQuery] int? areaId, [FromQuery] string searchByName)
        //{
        //    setCulture(Request.Path);
        //    var result = await _hospitalBLL.GetAllHospitalsAsync(culture, cityId, areaId, searchByName);
        //    return Ok(result);
        //}

        // ── Department Management ──────────────────────────────────────────────────────

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CreateHospitalDepartment([FromBody] CreateHospitalDepartmentDto dto)
        {
            var result = await _hospitalBLL.CreateDepartmentAsync(dto);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        [Route("[action]")]
        [HttpPut]
        public async Task<IActionResult> UpdateHospitalDepartment([FromBody] UpdateHospitalDepartmentDto dto)
        {
            var result = await _hospitalBLL.UpdateDepartmentAsync(dto);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetHospitalDepartmentList(int hospitalId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _hospitalBLL.GetDepartmentsByHospitalAsync(hospitalId, lang);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        [Route("[action]")]
        [HttpDelete]
        public async Task<IActionResult> DeleteHospitalDepartment(int departmentId)
        {
            var result = await _hospitalBLL.DeleteDepartmentAsync(departmentId);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        [Route("[action]")]
        [HttpDelete]
        public async Task<IActionResult> RemoveHospitalUserByPhone(string phone)
        {
            var result = await _userBLL.RemoveUserByPhone(phone, 7);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        // ══════════════════════════════════════════════════════════════
        // Helper
        // ══════════════════════════════════════════════════════════════

        private async Task<string> UploadImageToBlobAsync(Image image, string blobFolder)
        {
            var connectionString = _configuration["AzureBlob:ConnectionString"];
            if (string.IsNullOrWhiteSpace(connectionString)) return null;

            var containerName = _configuration["AzureBlob:ContainerName"] ?? "images";
            var blobPath = $"{blobFolder.Trim('/')}/{Guid.NewGuid():N}.jpg";

            var containerClient = new BlobContainerClient(connectionString, containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            var blobClient = containerClient.GetBlobClient(blobPath);
            using var stream = new MemoryStream();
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
