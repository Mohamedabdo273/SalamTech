using AutoMapper;
using Helper;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.BLL.Interfaces;
using SalamTech.Core.Entities;
using SalamTech.DTO;
using SalamTech.DTO.Day;
using SalamTech.DTO.DoctorExcel;
using SalamTech.DTO.DoctorRate;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.QandA;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;

using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using SalamTech.DTO.ZohoCRM;
using Microsoft.Extensions.Logging;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]

    public class DoctorController : BaseController
    {
        public readonly IDoctorBLL _doctorBLL;
        public readonly ILookUpBLL _lookUpBLL;
        public readonly IDoctorWebhookService _doctorWebhookService;
        private readonly IUserBLL _userBLL;
        private readonly IConfiguration _configuration;
        private readonly IZohoRegistrationService _zohoRegistrationService;
        private readonly ILogger<DoctorController> _logger;

        public DoctorController(IDoctorBLL doctorBLL, ILookUpBLL lookUpBLL, IDoctorWebhookService doctorWebhookService, IConfiguration configuration, IUserBLL userBLL, IZohoRegistrationService zohoRegistrationService, ILogger<DoctorController> logger)
        {

            _doctorBLL = doctorBLL;
            _lookUpBLL = lookUpBLL;
            _doctorWebhookService = doctorWebhookService;
            _configuration = configuration;
            _userBLL = userBLL;
            _zohoRegistrationService = zohoRegistrationService;
            _logger = logger;

        }
        #region Admin panel APIs
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<List<GetDoctorDto>>> GetAllDoctors(DoctorSearchDto pagedResultRequestDto)
        {
            var response = _doctorBLL.GetALLDoctors(pagedResultRequestDto);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }


        [Route("[action]")]
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<DoctorShortDTO>>> GetAllDoctors_ShortData()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response =await _doctorBLL.GetAllDoctors_ShortData(lang);
            if (response != null)
            {

                return Ok(response);


            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }


        [Route("[action]")]
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<DoctorClinicsShortDTO>>> GetDoctorClinics_ShortData( int DoctorID)
        {
            var response =await _doctorBLL.GetDoctorClinics_ShortData(DoctorID);
            if (response != null)
            {

                return Ok(response);


            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }
        //    [Route("[action]")]
        //    [HttpPost]
        //    [AllowAnonymous]
        //    public async Task<ActionResult<List<GetDoctorPopularDto>>> GetPopularDoctors()
        //    {


        //        var lang = Request.Path.ToUriComponent().Split('/')[2];
        //        var search = _doctorBLL.DoctorPopular(lang);
        //        if (search != null)
        //        {


        //                return Ok(search);



        //    }
        //        else
        //        {
        //           return BadRequest(search);
        //}

        //    }
        [Route("[action]")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetDoctorPopularDto>>> GetPopularDoctors([FromBody] DoctorPopularFilterDto filter)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.DoctorPopularAsync(filter, lang);

            if (!response.Success)
            {
                return StatusCode(response.MessageCode, response);
            }

            return Ok(response);
        }
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<List<GetDoctorExportDto>>> GetAllExportDoctors()
        {
            var response = _doctorBLL.GetDoctorList();
            if (response != null)
            {
               
                    return Ok(response);
                

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }

        /// <summary>
        /// Get spcified doctor profile data by doctor id (Admin panel API)
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous] 
        public async Task<ActionResult<GetDoctorProfileDto>> GetDoctorProfileByDoctorId([FromQuery] DoctorInputDto doctorInputDto)
        {
            int userId = Convert.ToInt32(GetUserIdFromToken());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorProfileByDoctorId(doctorInputDto.DoctorId, userId,lang);
            //response.Data.Image = 
            if (response != null)
            {
                if (response.Success)
                {

                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }


        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<GetDoctorProfileAndClinicDto>> GetDoctorProfileByDoctorIdAndClinicID([FromQuery] Doctor_ClinicInputDto doctorInputDto)
        {
            int userId = Convert.ToInt32(GetUserIdFromToken());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorProfileByDoctorIdAndClinicID(doctorInputDto.DoctorId, doctorInputDto.ClinicId, userId, lang);
            //response.Data.Image = 
            if (response != null)
            {
                if (response.Success)
                {

                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }
        #endregion
        /// <summary>
        /// Gender 1 for Male 2 Female , upload image with maximum size 5MB with extensions(jpg,png,jpeg)
        /// </summary>
        /// <param name="createProfileDto"></param>
        /// <param name="profileImage"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<DoctorProfileStatusDto>> CreateProfile([FromForm] createProfileDto createProfileDto, IFormFile profileImage)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            if (profileImage != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);

                    var imageUrl = await UploadDoctorImageToBlobAsync(imageResize, "Doctor/Profile");
                    if (string.IsNullOrWhiteSpace(imageUrl))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new BaseResponse
                            {
                                Message = "Failed to upload image to Azure Blob Storage",
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            });
                    }

                    var response = await _doctorBLL.CreateProfile(createProfileDto, int.Parse(userId), imageUrl,false);
                    if (response.Success)
                    {
                        // Trigger webhook to sync doctor to Zoho
                        if (response.Data?.Id > 0)
                        {
                            _ = _doctorWebhookService.OnDoctorCreatedAsync(response.Data.Id);
                        }
                        return Ok(response);
                    }
                    else
                    {
                        return BadRequest(response);
                    }


                }
                else
                {
                    return BadRequest(
                             new BaseResponse()
                             {
                                 Message = imageValidation,
                                 MessageCode = StatusCodes.Status406NotAcceptable,
                                 Sucess = false
                             });
                }
            }

            else
            {
                return BadRequest(

                             new BaseResponse()
                             {

                                 Message = ErrorMessage.UploadProfileImage,
                                 MessageCode = StatusCodes.Status406NotAcceptable,
                                 Sucess = false
                             }); ; ;
            }

        }


        /// <summary>
        /// All doctor profile data can be updated while StatusId not equal 1 
        /// </summary>
        /// <param name="updateDoctorProfileDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<DoctorProfileStatusDto>> UpdateProfile([FromForm] UpdateDoctorProfileDto updateDoctorProfileDto, IFormFile profileImage)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            var dbPath = string.Empty;
            if (profileImage != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);

                    dbPath = await UploadDoctorImageToBlobAsync(imageResize, "Doctor/Profile");
                    if (string.IsNullOrWhiteSpace(dbPath))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new BaseResponse
                            {
                                Message = "Failed to upload image to Azure Blob Storage",
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            });
                    }




                }
                else
                {
                    return BadRequest(
                             new BaseResponse()
                             {
                                 Message = imageValidation,
                                 MessageCode = StatusCodes.Status406NotAcceptable,
                                 Sucess = false
                             });
                }

            }

            var response = await _doctorBLL.UpdateProfile(updateDoctorProfileDto, int.Parse(userId), dbPath);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }



        /// <summary>
        /// All doctor profile data can be updated while StatusId not equal 1 
        /// </summary>
        /// <param name="updateDoctorProfileDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<DoctorProfileStatusDto>> UpdateDoctorProfileFirstStep([FromForm] UpdateDoctorProfileDto updateDoctorProfileDto, IFormFile profileImage)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            var dbPath = string.Empty;
            if (profileImage != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);

                    dbPath = await UploadDoctorImageToBlobAsync(imageResize, "Doctor/Profile");
                    if (string.IsNullOrWhiteSpace(dbPath))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new BaseResponse
                            {
                                Message = "Failed to upload image to Azure Blob Storage",
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            });
                    }




                }
                else
                {
                    return BadRequest(
                             new BaseResponse()
                             {
                                 Message = imageValidation,
                                 MessageCode = StatusCodes.Status406NotAcceptable,
                                 Sucess = false
                             });
                }

            }

            var response = await _doctorBLL.UpdateDoctorProfile(updateDoctorProfileDto, int.Parse(userId), dbPath);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }
        /// <summary>
        /// </summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<DoctorProfileStatusDto>> CreateExtraInfo( CreateExtraInfo  createExtraInfo)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
           var response = await _doctorBLL.CreateExtraDoctorProfileInfo(createExtraInfo, int.Parse(userId));
            if (response != null)
            {
                if (response.Success)
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            var profile = await _doctorBLL.GetDoctorProfile(int.Parse(userId), "en");
                            if (profile?.Success == true && profile.Data?.Id > 0)
                                await _zohoRegistrationService.SyncDoctorsToZohoAsyncId(profile.Data.Id);
                        }
                        catch (Exception ex) { _logger.LogError(ex, "Zoho push failed after CreateExtraInfo for userId={Id}", userId); }
                    });
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetDoctorProfileDto>> GetDoctorProfile()
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = int.Parse(GetUserIdFromToken());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorProfile(userId, lang);
            //response.Data.Image = 
            if (response != null)
            {
                if (response.Success)
                {

                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="createDoctorCertificateDto"></param>
        /// <param name="certificateImage"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)] // 100 MB
        [RequestSizeLimit(104857600)]
        public async Task<ActionResult<GetDoctorCertificateDto>> CreateDoctorCertificate([FromForm] CreateDoctorCertificateDto createDoctorCertificateDto, IFormFile certificateImage)
        {
            setCulture(Request.Path.ToUriComponent());

            var userId = GetUserIdFromToken();
           
            if (certificateImage != null)
            {
                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(certificateImage.FileName, certificateImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(certificateImage.OpenReadStream()), 700, 700);

                    var imageUrl = await UploadDoctorImageToBlobAsync(imageResize, "Doctor/Certificate");
                    if (string.IsNullOrWhiteSpace(imageUrl))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new BaseResponse
                            {
                                Message = "Failed to upload image to Azure Blob Storage",
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            });
                    }


                    var response = await _doctorBLL.CreateDoctorCertificate(createDoctorCertificateDto, int.Parse(userId), imageUrl,false);

                    if (response.Success)
                    {
                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                var prof = await _doctorBLL.GetDoctorProfile(int.Parse(userId), "en");
                                if (prof?.Success == true && prof.Data?.Id > 0)
                                    await _zohoRegistrationService.PushDoctorCertificatesToZohoAsync(prof.Data.Id);
                            }
                            catch (Exception ex) { _logger.LogError(ex, "Zoho push failed after CreateDoctorCertificate for userId={Id}", userId); }
                        });
                        return Ok(response);
                    }
                    else
                    {
                        return BadRequest(response);
                    }


                }
                else
                {
                    return BadRequest(
                             new BaseResponse()
                             {
                                 Message = imageValidation,
                                 MessageCode = StatusCodes.Status406NotAcceptable,
                                 Sucess = false
                             });
                }

            }
            else
            {
                var response = await _doctorBLL.CreateDoctorCertificate(createDoctorCertificateDto, int.Parse(userId), null, false);

                if (response.Success)
                {
                    _ = Task.Run(async () =>
                    {
                        try
                            {
                                var prof = await _doctorBLL.GetDoctorProfile(int.Parse(userId), "en");
                                if (prof?.Success == true && prof.Data?.Id > 0)
                                    await _zohoRegistrationService.PushDoctorCertificatesToZohoAsync(prof.Data.Id);
                            }
                        catch (Exception ex) { _logger.LogError(ex, "Zoho push failed after CreateDoctorCertificate (no image) for userId={Id}", userId); }
                    });
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
        }


        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorCertificateDto>> CreateDoctorCertificatePolyclinic([FromForm] CreateDoctorCertificatePolyclinicDto createDoctorCertificateDto, IFormFile certificateImage)
        {
            setCulture(Request.Path.ToUriComponent());

            var userId = GetUserIdFromToken();

            if (certificateImage != null)
            {
                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(certificateImage.FileName, certificateImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(certificateImage.OpenReadStream()), 700, 700);

                    var imageUrl = await UploadDoctorImageToBlobAsync(imageResize, "Doctor/Certificate");
                    if (string.IsNullOrWhiteSpace(imageUrl))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new BaseResponse
                            {
                                Message = "Failed to upload image to Azure Blob Storage",
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            });
                    }


                    var response = await _doctorBLL.CreateDoctorCertificatePolyclinic(createDoctorCertificateDto, imageUrl);
                    
                    if (response.Success)
                    {
                        return Ok(response);
                    }
                    else
                    {
                        return BadRequest(response);
                    }


                }
                else
                {
                    return BadRequest(
                             new BaseResponse()
                             {
                                 Message = imageValidation,
                                 MessageCode = StatusCodes.Status406NotAcceptable,
                                 Sucess = false
                             });
                }

            }
            else
            {
                return BadRequest(

                           new BaseResponse()
                           {

                               Message = ErrorMessage.UplaodCertificateImage,
                               MessageCode = StatusCodes.Status406NotAcceptable,
                               Sucess = false
                           }); ; ;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="updateDoctorCertificateDto"></param>
        /// <param name="certificateImage"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorCertificateDto>> UpdateDoctorCertificate([FromForm] UpdateDoctorCertificateDto updateDoctorCertificateDto, IFormFile certificateImage)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            if (certificateImage != null)
            {
                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(certificateImage.FileName, certificateImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(certificateImage.OpenReadStream()), 700, 700);

                    var imageUrl = await UploadDoctorImageToBlobAsync(imageResize, "Doctor/Certificate");
                    if (string.IsNullOrWhiteSpace(imageUrl))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new BaseResponse
                            {
                                Message = "Failed to upload image to Azure Blob Storage",
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            });
                    }


                    var response = await _doctorBLL.UpdateDoctorCertificate(updateDoctorCertificateDto,Convert.ToInt32( userId), imageUrl);
                    if (response != null)
                    {
                        if (response.Success)
                        {
                            return Ok(response);
                        }
                        else
                        {
                            return BadRequest(response);
                        }

                    }
                    else
                    {
                        return Unauthorized(
                          new BaseResponse()
                          {

                              MessageCode = StatusCodes.Status404NotFound,
                          });
                    }

                }
                else
                {
                    return BadRequest(
                                 new BaseResponse()
                                 {
                                     Message = imageValidation,
                                     MessageCode = StatusCodes.Status406NotAcceptable,
                                 });
                }
            }
            else
            {
                var response = await _doctorBLL.UpdateDoctorCertificate(updateDoctorCertificateDto, Convert.ToInt32(userId), null);
                if (response != null)
                {
                    if (response.Success)
                    {
                        return Ok(response);
                    }
                    else
                    {
                        return BadRequest(response);
                    }

                }
                else
                {
                    return Unauthorized(
                      new BaseResponse()
                      {

                          MessageCode = StatusCodes.Status404NotFound,
                      });
                }

            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<IResponse<DoctorCertificateExcelUpdateResultDto>>> UpdateDoctorCertificateUrlsFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new Response<DoctorCertificateExcelUpdateResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status400BadRequest,
                    Message = "Please provide a valid Excel file"
                });
            }

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (fileExtension != ".xlsx" && fileExtension != ".xls")
            {
                return BadRequest(new Response<DoctorCertificateExcelUpdateResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status400BadRequest,
                    Message = "Please provide an Excel file (.xlsx or .xls)"
                });
            }

            var expectedHeaders = new List<string>
            {
                "Phone",
                "FullName",
                "FullNameAr",
                "SyndicateId",
                "Url"
            };

            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                        var rowCount = worksheet?.Dimension?.Rows ?? 0;
                        var columnCount = worksheet?.Dimension?.Columns ?? 0;

                        if (worksheet == null || rowCount <= 1)
                        {
                            return BadRequest(new Response<DoctorCertificateExcelUpdateResultDto>
                            {
                                Success = false,
                                MessageCode = StatusCodes.Status400BadRequest,
                                Message = "Excel file must contain header and at least one data row"
                            });
                        }

                        var foundHeaders = new List<string>();
                        for (int col = 1; col <= expectedHeaders.Count; col++)
                        {
                            foundHeaders.Add(worksheet.Cells[1, col].Text?.Trim() ?? string.Empty);
                        }

                        var mismatchedColumns = new List<string>();
                        for (int i = 0; i < expectedHeaders.Count; i++)
                        {
                            var expected = NormalizeExcelHeader(expectedHeaders[i]);
                            var actual = NormalizeExcelHeader(foundHeaders.ElementAtOrDefault(i) ?? string.Empty);
                            if (!string.Equals(expected, actual, StringComparison.Ordinal))
                            {
                                mismatchedColumns.Add($"Column {i + 1}: expected '{expectedHeaders[i]}' but found '{foundHeaders.ElementAtOrDefault(i) ?? string.Empty}'");
                            }
                        }

                        if (columnCount < expectedHeaders.Count)
                        {
                            mismatchedColumns.Add($"Excel sheet has {columnCount} columns, expected at least {expectedHeaders.Count}");
                        }

                        if (mismatchedColumns.Any())
                        {
                            return BadRequest(new Response<DoctorCertificateExcelUpdateResultDto>
                            {
                                Success = false,
                                MessageCode = StatusCodes.Status400BadRequest,
                                Message = string.Join(" | ", mismatchedColumns)
                            });
                        }

                        var rows = new List<DoctorCertificateExcelRowUpdateDto>();
                        for (int row = 2; row <= rowCount; row++)
                        {
                            var phone = worksheet.Cells[row, 1].Text?.Trim() ?? string.Empty;
                            var fullName = worksheet.Cells[row, 2].Text?.Trim() ?? string.Empty;
                            var fullNameAr = worksheet.Cells[row, 3].Text?.Trim() ?? string.Empty;
                            var syndicateId = worksheet.Cells[row, 4].Text?.Trim() ?? string.Empty;
                            var url = worksheet.Cells[row, 5].Text?.Trim() ?? string.Empty;

                            if (string.IsNullOrWhiteSpace(phone)
                                && string.IsNullOrWhiteSpace(fullName)
                                && string.IsNullOrWhiteSpace(fullNameAr)
                                && string.IsNullOrWhiteSpace(syndicateId)
                                && string.IsNullOrWhiteSpace(url))
                            {
                                continue;
                            }

                            rows.Add(new DoctorCertificateExcelRowUpdateDto
                            {
                                RowNumber = row,
                                Phone = phone,
                                FullName = fullName,
                                FullNameAr = fullNameAr,
                                SyndicateId = syndicateId,
                                Url = url
                            });
                        }

                        var response = await _doctorBLL.UpdateDoctorCertificateUrlsFromExcelAsync(rows);
                        if (response.Success)
                        {
                            return Ok(response);
                        }

                        return BadRequest(response);
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<DoctorCertificateExcelUpdateResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error processing Excel file: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// 
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorCertificateDto>>> GetDoctorCertificatePolyClinic(int DoctorID)
        {
            setCulture(Request.Path.ToUriComponent());

            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.GetDoctorCertificate(int.Parse(userId),DoctorID);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorCertificateDto>>> GetDoctorCertificate()
        {
            setCulture(Request.Path.ToUriComponent());

            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.GetDoctorCertificate(int.Parse(userId),null);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="certificateInputDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<List<GetDoctorCertificateDto>>> DeleteDoctorCertificates([FromQuery] CertificateInputDto certificateInputDto)
        {
            var userId = GetUserIdFromToken();
            setCulture(Request.Path.ToUriComponent());
            var response = await _doctorBLL.DeleteDoctorCertificate(certificateInputDto.CertificateId,Convert.ToInt32(userId));
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorCertificateDto>>> GetDoctorCertificateByCertificateId([FromQuery] CertificateInputDto certificateInputDto)
        {

            setCulture(Request.Path.ToUriComponent());
            var response = await _doctorBLL.GetDoctorCertificateByCertificateId(certificateInputDto.CertificateId);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }
        /// <summary>
        /// Upload Required Legal documents (lookUp/GetLegalDocument) image  with maximum size 5MB with extensions(jpg,png,jpeg)
        /// </summary>
        /// <param name="doctorDocumentDto"></param>
        /// <param name="document"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorDocumentDto>> CreateDoctorDocuments([FromForm] CreateDoctorDocumentDto doctorDocumentDto, IFormFile document)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            if (document != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(document.FileName, document.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(document.OpenReadStream()), 700, 700);

                    var imageUrl = await UploadDoctorImageToBlobAsync(imageResize, "Doctor/Document");
                    if (string.IsNullOrWhiteSpace(imageUrl))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new BaseResponse
                            {
                                Message = "Failed to upload image to Azure Blob Storage",
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            });
                    }


                    var response = await _doctorBLL.CreateDoctorDocument(doctorDocumentDto, int.Parse(userId), imageUrl,false);

                    if (response.Success)
                    {
                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                var profile = await _doctorBLL.GetDoctorProfile(int.Parse(userId), "en");
                                if (profile?.Success == true && !string.IsNullOrEmpty(profile.Data?.Code))
                                    await _zohoRegistrationService.PushDocumentImageToZohoAsync(profile.Data.Code, imageUrl, "Document_Photo");
                            }
                            catch (Exception ex) { _logger.LogError(ex, "Zoho push failed after CreateDoctorDocuments for userId={Id}", userId); }
                        });
                        return Ok(response);
                    }
                    else
                    {
                        return BadRequest(response);
                    }


                }
                else
                {
                    return BadRequest(
                             new BaseResponse()
                             {
                                 Message = imageValidation,
                                 MessageCode = StatusCodes.Status406NotAcceptable,
                                 Sucess = false
                             });
                }
            }

            else
            {
                return BadRequest(

                            new BaseResponse()
                            {

                                Message = ErrorMessage.UploadDocumentImage,
                                MessageCode = StatusCodes.Status406NotAcceptable,
                                Sucess = false
                            });
            }

        }


        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorDocumentDto>> CreateDoctorDocumentsPolyClinic([FromForm] CreateDoctorDocumentPolyClinicDto doctorDocumentDto, IFormFile document)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            if (document != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(document.FileName, document.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(document.OpenReadStream()), 700, 700);

                    var imageUrl = await UploadDoctorImageToBlobAsync(imageResize, "Doctor/Document");
                    if (string.IsNullOrWhiteSpace(imageUrl))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new BaseResponse
                            {
                                Message = "Failed to upload image to Azure Blob Storage",
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            });
                    }


                    var response = await _doctorBLL.CreateDoctorDocumentPolyClinic(doctorDocumentDto,  imageUrl);

                    if (response.Success)
                    {
                        // Trigger Zoho webhook based on document type/order
                        if (response.Data?.Id > 0)
                        {
                            var doctorDoc = new DoctorDocument
                            {
                                Id = response.Data.Id,
                                DoctorId = doctorDocumentDto.DoctorID,
                                LegalDocumentTypeId = doctorDocumentDto.LegalDocumentTypeId,
                                DocumentUrl = imageUrl,
                                DocumentOrder = doctorDocumentDto.DocumentOrder
                            };

                            switch (doctorDocumentDto.LegalDocumentTypeId)
                            {
                                case 1: // National ID
                                        _ = _doctorWebhookService.OnDoctorNationalIdPhoto1CreatedAsync(doctorDoc);
                                    break;
                                case 2: // Syndicate
                                    _ = _doctorWebhookService.OnDoctorSyndicateIdPhotoCreatedAsync(doctorDoc);
                                    break;
                                case 3: // Medical License
                                        _ = _doctorWebhookService.OnDoctorMedicalLicensePhoto1CreatedAsync(doctorDoc);
                                    break;
                                case 5: // Form
                                    _ = _doctorWebhookService.OnDoctorFormCreatedAsync(doctorDoc);
                                    break;
                                case 6: // Approval
                                    _ = _doctorWebhookService.OnDoctorApprovalCreatedAsync(doctorDoc);
                                    break;
                            }

                            // Push to Zoho CustomModule22 using doctor Code
                            _ = Task.Run(async () =>
                            {
                                try
                                {
                                    var doctorProfile = await _doctorBLL.GetDoctorProfileByDoctorId(doctorDocumentDto.DoctorID, 0, "en");
                                    if (doctorProfile?.Success == true && !string.IsNullOrEmpty(doctorProfile.Data?.Code))
                                    {
                                        await _zohoRegistrationService.UpsertDoctorAsync(new ZohoRegistrationDoctorDto
                                        {
                                            Code = doctorProfile.Data.Code
                                        });
                                    }
                                }
                                catch (Exception zohoEx)
                                {
                                    _logger.LogError(zohoEx, "Zoho push failed after CreateDoctorDocumentsPolyClinic for doctorId={DoctorId}", doctorDocumentDto.DoctorID);
                                }
                            });
                        }
                        return Ok(response);
                    }
                    else
                    {
                        return BadRequest(response);
                    }


                }
                else
                {
                    return BadRequest(
                             new BaseResponse()
                             {
                                 Message = imageValidation,
                                 MessageCode = StatusCodes.Status406NotAcceptable,
                                 Sucess = false
                             });
                }
            }

            else
            {
                return BadRequest(

                            new BaseResponse()
                            {

                                Message = ErrorMessage.UploadDocumentImage,
                                MessageCode = StatusCodes.Status406NotAcceptable,
                                Sucess = false
                            });
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorDocumentDto>>> GetDoctorDocuments()
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorDocuments(int.Parse(userId), lang,false,0 );

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }


        }
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorDocumentDto>>> GetDoctorDocumentsPolyClinic(int DoctorID )
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorDocuments(int.Parse(userId), lang, false, DoctorID);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }


        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorDocumentDto>>> GetDoctorLegalDocuments()
        {

            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetAllDoctorDocument2(int.Parse(userId), lang);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }


        }
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorDocumentDto>>> GetDoctorLegalDocuments2()
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetAllDoctorDocument2(int.Parse(userId), lang,false,0);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }


        }
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorDocumentDto>>> GetDoctorLegalDocumentsPolyClinic(int DoctorID)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetAllDoctorDocument2(int.Parse(userId), lang,false,DoctorID);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }


        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="documentInputDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<List<OperationStatues>>> DeleteDoctorDocument([FromQuery] DocumentInputDto documentInputDto)
        {


            var response = await _doctorBLL.DeleteDoctorDocument(documentInputDto.DocumentId);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }


        }


        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<DoctorProfileStatusDto>> CreateDoctorToPolyclinic([FromForm] createProfileDto createProfileDto, IFormFile profileImage, int clinicId, int userId)
        {
            setCulture(Request.Path.ToUriComponent());
            //var userId = GetUserIdFromToken();
            if (profileImage != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);

                    var imageUrl = await UploadDoctorImageToBlobAsync(imageResize, "Doctor/Profile");
                    if (string.IsNullOrWhiteSpace(imageUrl))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new BaseResponse
                            {
                                Message = "Failed to upload image to Azure Blob Storage",
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            });
                    }

                    var response = await _doctorBLL.CreateDoctorToPolyClinic(createProfileDto, userId, imageUrl, clinicId);
                    if (response.Success)
                    {
                        return Ok(response);
                    }
                    else
                    {
                        return BadRequest(response);
                    }


                }
                else
                {
                    return BadRequest(
                             new BaseResponse()
                             {
                                 Message = imageValidation,
                                 MessageCode = StatusCodes.Status406NotAcceptable,
                                 Sucess = false
                             });
                }
            }

            else
            {
                return BadRequest(

                             new BaseResponse()
                             {

                                 Message = ErrorMessage.UploadProfileImage,
                                 MessageCode = StatusCodes.Status406NotAcceptable,
                                 Sucess = false
                             }); ; ;
            }

        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> AnswerpatientQ( AnswerQandADto answer)
        {

            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.AnswerpatientQ(answer.id, Convert.ToInt32(userId), answer.Answer);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {

                return BadRequest(response);
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorDto>>> GetDoctorByClinicId([FromQuery] ClinicInputDto clinicInputDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorByClinicId(clinicInputDto.ClinicId,lang, clinicInputDto.SpecID, clinicInputDto.IsApproved);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {

                return BadRequest(response);
            }





        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="updateDoctorCertificateDto"></param>
        /// <param name="certificateImage"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorCertificateDto>> UpdateDoctorDocument([FromForm] updateDoctorDocumentDto updateDoctorDocumentDto, IFormFile documentUrl)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            if (documentUrl != null)
            {
                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(documentUrl.FileName, documentUrl.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(documentUrl.OpenReadStream()), 700, 700);

                    var imageUrl = await UploadDoctorImageToBlobAsync(imageResize, "Doctor/Document");
                    if (string.IsNullOrWhiteSpace(imageUrl))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new BaseResponse
                            {
                                Message = "Failed to upload image to Azure Blob Storage",
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            });
                    }


                    var response = await _doctorBLL.UpdateDoctorDocument(updateDoctorDocumentDto, Convert.ToInt32(userId), imageUrl);
                    if (response != null)
                    {
                        if (response.Success)
                        {
                            return Ok(response);
                        }
                        else
                        {
                            return BadRequest(response);
                        }

                    }
                    else
                    {
                        return Unauthorized(
                          new BaseResponse()
                          {

                              MessageCode = StatusCodes.Status404NotFound,
                          });
                    }

                }
                else
                {
                    return BadRequest(
                                 new BaseResponse()
                                 {
                                     Message = imageValidation,
                                     MessageCode = StatusCodes.Status406NotAcceptable,
                                 });
                }
            }
            else
            {
                var response = await _doctorBLL.UpdateDoctorDocument(updateDoctorDocumentDto, Convert.ToInt32(userId), null);
                if (response != null)
                {
                    if (response.Success)
                    {
                        return Ok(response);
                    }
                    else
                    {
                        return BadRequest(response);
                    }

                }
                else
                {
                    return Unauthorized(
                      new BaseResponse()
                      {

                          MessageCode = StatusCodes.Status404NotFound,
                      });
                }

            }
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetQandADto>>> GetAllQandAByDoctorId(int? DoctorID)
        {
            var userId = GetUserIdFromToken();
            // Validate language parameter (only en/ar)
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patient = await _lookUpBLL.GetAllQandAByDoctorId(int.Parse(userId), DoctorID, lang);
            if (patient != null)
            {
                if (patient.Success)
                {
                    return Ok(patient);
                }
                else
                {
                    return BadRequest(patient);
                }
            }
            else
            {
                return Unauthorized(

                     new BaseResponse()
                     {

                         MessageCode = StatusCodes.Status404NotFound,
                     });
            }
        }

        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<OperationStatues>> DeleteDoctorVideo([FromQuery] int VideoID)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.DeleteDoctorVideo(VideoID );
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            else
            {
                return BadRequest(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }

        [Route("[action]/{doctorId}")]
        [HttpDelete]
        public async Task<ActionResult<OperationStatues>> DeleteDoctorWithRelations(int doctorId)
        {
            var userId = GetUserIdFromToken();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new BaseResponse
                {
                    Message = "User not authenticated",
                    MessageCode = StatusCodes.Status401Unauthorized,
                    Sucess = false
                });
            }

            var userResponse = await _userBLL.GetUser(int.Parse(userId));
            if (userResponse == null || userResponse.Data == null || userResponse.Data.RoleID != 1)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new BaseResponse
                {
                    Message = "You are not authorized to delete doctor. Only Admin users can perform this action.",
                    MessageCode = StatusCodes.Status403Forbidden,
                    Sucess = false
                });
            }

            var response = await _doctorBLL.DeleteDoctorWithRelations(doctorId);

            if (response.Success)
                return Ok(response);

            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorVideoDto>>> GetDoctorVideos([FromQuery] int DoctorID)
        {
            setCulture(Request.Path.ToUriComponent());
            var response = await _doctorBLL.GetDoctorVideo(DoctorID);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {

                return BadRequest(response);
            }

        }
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateDoctorVideo([FromBody] DoctorVideoDto videoDto)
        {

            var userId = Convert.ToInt32(GetUserIdFromToken());
            var response = await _doctorBLL.CreateDoctorVideo(videoDto, userId);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {

                    return BadRequest(response);
                }

            }
            else
            {
                return BadRequest(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }
        }
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CancelQuestion(   int QuestionID)
        {

            var userId = Convert.ToInt32(GetUserIdFromToken());
            var response = await _doctorBLL.CancelQuestion(userId, QuestionID);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {

                    return BadRequest(response);
                }

            }
            else
            {
                return BadRequest(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }






        }

        private async Task<string> UploadDoctorImageToBlobAsync(Image image, string blobFolder)
        {
            var connectionString = _configuration["AzureBlob:ConnectionString"];
            if (string.IsNullOrWhiteSpace(connectionString))
                return null;

            var containerName = _configuration["AzureBlob:ContainerName"];
            if (string.IsNullOrWhiteSpace(containerName))
                containerName = "images";

            var blobPath = $"{blobFolder.Trim('/')}/{Guid.NewGuid():N}.jpg";

            var containerClient = new BlobContainerClient(connectionString, containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            var blobClient = containerClient.GetBlobClient(blobPath);
            using var stream = new MemoryStream();
            image.SaveAsJpeg(stream);
            stream.Position = 0;

            await blobClient.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = "image/jpeg"
                }
            });

            return blobClient.Uri.ToString();
        }

        private static string NormalizeExcelHeader(string header)
        {
            if (string.IsNullOrWhiteSpace(header))
                return string.Empty;

            return header.Trim().Replace(" ", string.Empty).ToLowerInvariant();
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <returns></returns>
        //[Route("[action]")]
        //[HttpGet]
        //public async Task<ActionResult<List<OperationStatues>>> DoctorStatus(DoctorStatus doctorStatus)
        //{
        //    var user = GetUserIdFromToken();
        //    var response = await _doctorBLL.DoctorStatus(int.Parse(user),doctorStatus);
        //    if (response != null)
        //    {
        //        if (response.Success)
        //        {
        //            return Ok(response);
        //        }
        //        else
        //        {
        //            return BadRequest(response);
        //        }

        //    }
        //    else
        //    {
        //        return Unauthorized(
        //          new BaseResponse()
        //          {

        //              MessageCode = StatusCodes.Status404NotFound,
        //          });
        //    }

        //}

        /// <summary>
        /// <summary>
        /// Get complete profile information for all approved doctors with search and pagination
        /// Searchable fields: Phone, Name (EN & AR), NationalId, SyndicateId, LicenseNumber, NickName, NickNameAr
        /// </summary>
        /// <param name="searchText">Search text (optional) - searches in phone, names, IDs, and nicknames</param>
        /// <param name="skipCount">Number of records to skip for pagination (default: 0)</param>
        /// <param name="maxResultCount">Number of records to return (default: 10)</param>
        /// <param name="lang">Language code (en or ar)</param>
        /// <returns>Paginated list of complete doctor profiles with all details</returns>
        [HttpGet("GetDoctorsCompleteProfile")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDoctorsCompleteProfile(string searchText = "", int skipCount = 0, int maxResultCount = 10)
        {
            try
            {
                var lang = Request.Path.ToUriComponent().Split('/')[2];
                var searchDto = new DoctorCompleteProfileSearchDto
                {
                    SearchText = searchText,
                    SkipCount = skipCount,
                    MaxResultCount = maxResultCount
                };

                var response = await _doctorBLL.GetDoctorsCompleteProfile(searchDto, lang);
                return Ok(response);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse()
                {
                    MessageCode = StatusCodes.Status500InternalServerError,
                    Message = ErrorMessage.InternalServerError
                });
            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> ImportDoctorsFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { Success = false, Message = "No file uploaded" });

            var ext = Path.GetExtension(file.FileName).ToLower();
            if (ext != ".xlsx" && ext != ".xls")
                return BadRequest(new { Success = false, Message = "File must be .xlsx or .xls" });

            using var stream = file.OpenReadStream();
            var result = await _doctorBLL.ImportDoctorsFromExcelAsync(stream);
            return Ok(result);
        }

    }
}
