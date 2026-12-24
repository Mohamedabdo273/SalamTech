using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Helper;
using Localization;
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
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
        private readonly IDoctorBLL _doctorBLL;

        public HospitalController(IHospitalBLL hospitalBLL, IDoctorDashboardBLL dashboardBLL, IConfiguration configuration, IUserBLL userBLL, IDoctorBLL doctorBLL)
        {
            _hospitalBLL = hospitalBLL;
            _dashboardBLL = dashboardBLL;
            _configuration = configuration;
            _userBLL = userBLL;
            _doctorBLL = doctorBLL;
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

        /// <summary>The owner linked to this hospital (hospitalId = the hospital's HealthEntity id).</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetHospitalOwner(int hospitalId)
        {
            var result = await _hospitalBLL.GetHospitalOwnerAsync(hospitalId);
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
        public async Task<IActionResult> UpdateHospitalInfo([FromForm] UpdateHospitalInfoDTO info, IFormFile TaxCertificateImage)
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

        /// <summary>Adds a clinic to a hospital — same form fields as DoctorClinic/CreateDoctorClinic, plus HospitalId
        /// (the hospital's HealthEntity id). Doctors are then added with AddDoctorToClinic.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorClinicIdDto>> AddClinicToHospital([FromForm] AddClinicToHospitalDto dto, IFormFile clinicLogo)
        {
            try
            {
                if (dto.HospitalId <= 0)
                    return BadRequest(new BaseResponse { Message = "HospitalId is required", MessageCode = 400, Sucess = false });

                var logoPath = "";
                if (clinicLogo != null)
                {
                    ReSizeImage reSizeImage = new ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(clinicLogo.FileName, clinicLogo.Length);
                    if (imageValidation != null)
                        return BadRequest(new BaseResponse { Message = imageValidation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                    var imageResize = reSizeImage.ResizeImage(Image.Load(clinicLogo.OpenReadStream()), 700, 700);
                    logoPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Hospital_Clinic");
                    if (string.IsNullOrWhiteSpace(logoPath))
                        return StatusCode(500, new BaseResponse { Message = "Failed to upload image", MessageCode = 500, Sucess = false });
                }

                var createHealthEntityDoctorDto = new CreateHealthEntityDoctorDto
                {
                    Name = dto.Name,
                    NameAr = dto.NameAr,
                    Email = dto.Email,
                    CountryId = dto.CountryId,
                    CityId = dto.CityId,
                    AreaId = dto.AreaId,
                    SubAreaID = dto.SubAreaID,
                    Address = dto.Address,
                    Street = dto.Street,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    BlockNo = dto.BlockNo,
                    FloorNo = dto.FloorNo,
                    ApartmentNo = dto.ApartmentNo,
                    FixedFee = dto.FixedFee,
                    FollowUp_Period = dto.FollowUp_Period,
                    MedicalExaminationTypeId = dto.MedicalExaminationTypeId,
                    Area_PackageID = dto.Area_PackageID,
                    HealthEntityPhoneDtos = dto.HealthEntityPhoneDtos,
                    HealthEntityServiceDtos = dto.HealthEntityServiceDtos,
                    HealthEntityFeaturesDtos = dto.HealthEntityFeaturesDtos,
                    insurance_CompaniesID = dto.insurance_CompaniesID,
                    insurance_CompaniesNames = dto.insurance_CompaniesNames
                };

                var result = await _hospitalBLL.AddClinicToHospitalAsync(createHealthEntityDoctorDto, dto.HospitalId, logoPath);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        /// <summary>Adds a doctor to a hospital clinic — same as Doctor/CreateDoctorToPolyclinic
        /// (createProfileDto + profileImage + clinicId + userId; the user account must already exist).
        /// Call it again with the same clinicId to add more doctors.</summary>
        [Route("[action]")]
        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        [RequestSizeLimit(104857600)]
        public async Task<ActionResult<DoctorProfileStatusDto>> AddDoctorToClinic([FromForm] createProfileDto createProfileDto, IFormFile profileImage, int clinicId, int userId)
        {
            setCulture(Request.Path.ToUriComponent());
            try
            {
                if (profileImage == null)
                    return BadRequest(new BaseResponse { Message = ErrorMessage.UploadProfileImage, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                ReSizeImage reSizeImage = new ReSizeImage();
                var validation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                if (validation != null)
                    return BadRequest(new BaseResponse { Message = validation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                var resized = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);
                var imageUrl = await UploadImageToBlobAsync(resized, "Doctor/Profile");
                if (string.IsNullOrWhiteSpace(imageUrl))
                    return StatusCode(500, new BaseResponse { Message = "Failed to upload image to Azure Blob Storage", MessageCode = 500, Sucess = false });

                var result = await _hospitalBLL.AddDoctorToClinicAsync(createProfileDto, userId, imageUrl, clinicId);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        /// <summary>Doctors registered in a hospital clinic.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetClinicDoctors(int clinicId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _hospitalBLL.GetDoctorsByDepartmentAsync(clinicId, lang);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>Removes a doctor from a hospital clinic (his schedules in this clinic are deactivated).
        /// The doctor stays in the hospital and his other clinics.</summary>
        [Route("[action]")]
        [HttpDelete]
        public async Task<IActionResult> DeleteDoctorFromClinic(int clinicId, int doctorId)
        {
            var result = await _hospitalBLL.DeleteDoctorFromClinicAsync(clinicId, doctorId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>All clinics of a hospital (hospitalId = the hospital's HealthEntity id).</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetHospitalClinicList(int hospitalId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _hospitalBLL.GetHospitalClinicListAsync(hospitalId, lang);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>Links an existing hospital doctor to a hospital clinic. A clinic can have many doctors.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> AssignDoctorToHospitalClinic([FromBody] AssignDoctorToHospitalClinicDto dto)
        {
            var result = await _hospitalBLL.AssignDoctorToHospitalClinicAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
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

        // ══════════════════════════════════════════════════════════════
        // Branches
        // ══════════════════════════════════════════════════════════════

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CreateHospitalBranch([FromBody] CreateHospitalBranchDto dto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _hospitalBLL.CreateBranchAsync(dto, lang);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> UpdateHospitalBranch([FromBody] UpdateHospitalBranchDto dto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _hospitalBLL.UpdateBranchAsync(dto, lang);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetHospitalBranches(int hospitalId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _hospitalBLL.GetBranchesByHospitalAsync(hospitalId, lang);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> DeleteHospitalBranch(int branchId)
        {
            var result = await _hospitalBLL.DeleteBranchAsync(branchId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // ══════════════════════════════════════════════════════════════
        // Clinic Gallery
        // ══════════════════════════════════════════════════════════════

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> AddClinicGalleryImages([FromForm] AddClinicGalleryImagesDto dto, List<IFormFile> images)
        {
            try
            {
                if (images == null || images.Count == 0)
                    return BadRequest(new BaseResponse { Message = "No images provided", MessageCode = 400, Sucess = false });

                ReSizeImage reSizeImage = new ReSizeImage();
                var imageUrls = new List<string>();
                foreach (var image in images)
                {
                    if (image == null) continue;
                    var validation = reSizeImage.CheckImageSizeExtension(image.FileName, image.Length);
                    if (validation != null)
                        return BadRequest(new BaseResponse { Message = validation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                    var resized = reSizeImage.ResizeImage(Image.Load(image.OpenReadStream()), 1024, 1024);
                    var imageUrl = await UploadImageToBlobAsync(resized, "HealthEntity/Hospital_Clinic/Gallery");
                    if (!string.IsNullOrWhiteSpace(imageUrl))
                        imageUrls.Add(imageUrl);
                }

                var result = await _hospitalBLL.AddClinicGalleryImagesAsync(dto.ClinicId, imageUrls);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> DeleteClinicGalleryImage([FromBody] DeleteClinicGalleryImageDto dto)
        {
            try
            {
                var result = await _hospitalBLL.DeleteClinicGalleryImageAsync(dto.GalleryImageId);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetClinicGallery(int clinicId)
        {
            var result = await _hospitalBLL.GetClinicGalleryAsync(clinicId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // ══════════════════════════════════════════════════════════════
        // Doctors
        // ══════════════════════════════════════════════════════════════

        [Route("[action]")]
        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        [RequestSizeLimit(104857600)]
        public async Task<IActionResult> AddDoctorToHospital([FromForm] AddDoctorToDepartmentDto dto, IFormFile profileImage = null)
        {
            try
            {
                var result = await _hospitalBLL.AddDoctorToDepartmentAsync(dto);
                if (!result.Success) return BadRequest(result);

                if (profileImage != null && result.Data > 0)
                {
                    ReSizeImage reSizeImage = new ReSizeImage();
                    var validation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                    if (validation != null)
                        return BadRequest(new BaseResponse { Message = validation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                    var resized = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);
                    var imageUrl = await UploadImageToBlobAsync(resized, "Doctor/Profile");
                    if (!string.IsNullOrWhiteSpace(imageUrl))
                        await _hospitalBLL.UpdateDoctorImageAsync(result.Data, imageUrl);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        /// <summary>Full doctor edit by DoctorId (hospital admin). Every field is optional — send only what changed.
        /// Send an empty DoctorSubSpecialist array to clear it.</summary>
        [Route("[action]")]
        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        [RequestSizeLimit(104857600)]
        public async Task<IActionResult> UpdateDoctor([FromForm] UpdateDoctorByIdDto dto, IFormFile profileImage = null)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            try
            {
                var imageUrl = "";
                if (profileImage != null)
                {
                    ReSizeImage reSizeImage = new ReSizeImage();
                    var validation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                    if (validation != null)
                        return BadRequest(new BaseResponse { Message = validation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                    var resized = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);
                    imageUrl = await UploadImageToBlobAsync(resized, "Doctor/Profile");
                    if (string.IsNullOrWhiteSpace(imageUrl))
                        return StatusCode(500, new BaseResponse { Message = "Failed to upload image", MessageCode = 500, Sucess = false });
                }

                var result = await _hospitalBLL.UpdateDoctorByIdAsync(dto, imageUrl, lang);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        [RequestSizeLimit(104857600)]
        public async Task<IActionResult> UploadDoctorImage(int doctorId, IFormFile profileImage)
        {
            try
            {
                if (profileImage == null)
                    return BadRequest(new BaseResponse { Message = "No image provided", MessageCode = 400, Sucess = false });

                ReSizeImage reSizeImage = new ReSizeImage();
                var validation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                if (validation != null)
                    return BadRequest(new BaseResponse { Message = validation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                var resized = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);
                var imageUrl = await UploadImageToBlobAsync(resized, "Doctor/Profile");
                if (string.IsNullOrWhiteSpace(imageUrl))
                    return StatusCode(500, new BaseResponse { Message = "Failed to upload image", MessageCode = 500, Sucess = false });

                var result = await _hospitalBLL.UpdateDoctorImageAsync(doctorId, imageUrl);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        [RequestSizeLimit(104857600)]
        public async Task<IActionResult> CreateDoctorCertificate([FromForm] CreateDoctorCertificateByCSDto dto, IFormFile certificateImage = null)
        {
            try
            {
                string imageUrl = null;
                if (certificateImage != null)
                {
                    ReSizeImage reSizeImage = new ReSizeImage();
                    var validation = reSizeImage.CheckImageSizeExtension(certificateImage.FileName, certificateImage.Length);
                    if (validation != null)
                        return BadRequest(new BaseResponse { Message = validation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                    var resized = reSizeImage.ResizeImage(Image.Load(certificateImage.OpenReadStream()), 700, 700);
                    imageUrl = await UploadImageToBlobAsync(resized, "Doctor/Certificate");
                    if (string.IsNullOrWhiteSpace(imageUrl))
                        return StatusCode(500, new BaseResponse { Message = "Failed to upload certificate image", MessageCode = 500, Sucess = false });
                }

                var result = await _doctorBLL.CreateDoctorCertificateCS(dto, imageUrl, dto.DoctorID);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetDoctorCertificateByDoctorId(int doctorId)
        {
            var result = await _doctorBLL.GetDoctorCertificateByDoctorID(doctorId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Route("[action]")]
        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        [RequestSizeLimit(104857600)]
        public async Task<IActionResult> CreateDoctorDocuments([FromForm] CreateDoctorDocumentByCSDto dto, IFormFile document = null)
        {
            try
            {
                string documentUrl = null;
                if (document != null)
                {
                    ReSizeImage reSizeImage = new ReSizeImage();
                    var validation = reSizeImage.CheckImageSizeExtension(document.FileName, document.Length);
                    if (validation != null)
                        return BadRequest(new BaseResponse { Message = validation, MessageCode = StatusCodes.Status406NotAcceptable, Sucess = false });

                    var resized = reSizeImage.ResizeImage(Image.Load(document.OpenReadStream()), 700, 700);
                    documentUrl = await UploadImageToBlobAsync(resized, "Doctor/Document");
                    if (string.IsNullOrWhiteSpace(documentUrl))
                        return StatusCode(500, new BaseResponse { Message = "Failed to upload document image", MessageCode = 500, Sucess = false });
                }

                var result = await _doctorBLL.CreateDoctorDocument(dto, dto.UserId, documentUrl, true);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetDoctorDocumentsByDoctorId(int doctorId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _doctorBLL.GetAllDoctorDocumentByDoctorID(doctorId, lang, true);
            if (result.Success && result.Data != null)
                result.Data = result.Data.Where(d => d.URLs != null && d.URLs.Count > 0).ToList();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetHospitalDoctorList(int hospitalId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _hospitalBLL.GetDoctorsByDepartmentAsync(hospitalId, lang);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> RemoveDoctorFromHospital(int healthEntityDoctorId)
        {
            var result = await _hospitalBLL.RemoveDoctorFromDepartmentAsync(healthEntityDoctorId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>Permanently deletes the doctor and every relation owned by them, system-wide
        /// (not just this hospital) — all clinic links, schedules, appointments, queue tickets,
        /// certificates, documents, sub-specialists, rates, contracts, videos, favorites, and the
        /// login account. Irreversible. "hospitalId" is unused (kept for backward compatibility) — the
        /// deletion is global, not scoped to one hospital.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> DeleteDoctorFromHospital(int hospitalId, int doctorId)
        {
            var result = await _doctorBLL.DeleteDoctorCompletelyAsync(doctorId, hospitalId);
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


        // ══════════════════════════════════════════════════════════════
        // Doctor Schedule
        // ══════════════════════════════════════════════════════════════

        /// <summary>Same body as DoctorClinic/CreateDoctorClinicSchedual.
        /// doctorId (query) is optional: send it when the hospital admin adds the schedule for a doctor;
        /// without it the doctor is taken from the token, exactly like CreateDoctorClinicSchedual.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> AddDoctorSchedule([FromBody] CreateDoctorClinicWorkingSchedualDto createDoctorClinicWorkingSchedualDto, [FromQuery] int? doctorId = null)
        {
            setCulture(Request.Path.ToUriComponent());
            try
            {
                if (createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId == null || createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value == 0)
                    createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId = (int)SalamTech.BLL.Enums.MedicalExaminationTypeEnumList.ClinicAppointment;

                int? doctorUserId = null;
                if (!doctorId.HasValue)
                {
                    if (!int.TryParse(GetUserIdFromToken(), out var tokenUserId))
                        return BadRequest(new BaseResponse { Message = "Send doctorId or call with the doctor's token", MessageCode = 400, Sucess = false });
                    doctorUserId = tokenUserId;
                }

                var result = await _hospitalBLL.AddDoctorScheduleAsync(createDoctorClinicWorkingSchedualDto, doctorId, doctorUserId);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetDoctorSchedule(int healthEntityId)
        {
            var result = await _hospitalBLL.GetDoctorScheduleAsync(healthEntityId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Route("[action]")]
        [HttpPut]
        public async Task<IActionResult> UpdateDoctorSchedule([FromBody] UpdateDoctorScheduleDto dto)
        {
            try
            {
                var result = await _hospitalBLL.UpdateDoctorScheduleAsync(dto);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpDelete]
        public async Task<IActionResult> DeleteDoctorSchedule(int workingDayTimeId)
        {
            var result = await _hospitalBLL.DeleteDoctorScheduleAsync(workingDayTimeId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Route("[action]")]
        [HttpPut]
        public async Task<IActionResult> UpdateHospitalClinic([FromBody] UpdateHospitalClinicDto dto)
        {
            try
            {
                var lang = Request.Path.ToUriComponent().Split('/')[2];
                var result = await _hospitalBLL.UpdateHospitalClinicAsync(dto, lang);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new BaseResponse { Message = ex.Message, MessageCode = 400, Sucess = false });
            }
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetClinicByDoctorId(int doctorId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _hospitalBLL.GetClinicByDoctorIdAsync(doctorId, lang);
            return result.Success ? Ok(result) : BadRequest(result);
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
