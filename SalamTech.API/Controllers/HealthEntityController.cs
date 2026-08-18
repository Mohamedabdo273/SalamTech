using Helper;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SalamTech.BLL;
using SalamTech.BLL.Enums;
using SalamTech.DTO;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.Core.Entities;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using OfficeOpenXml;
using System.Globalization;
using SalamTech.BLL.BaseReponse;

namespace SalamTech.API.Controllers
{
    //[Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class HealthEntityController : BaseController
    {
        public readonly IHealthEntityBLL _healthEntityBLL;
        public readonly IDoctorBLL _doctorBLL;
        private readonly IUserBLL _userBLL;
        private readonly IConfiguration _configuration;



        /// <summary>
        /// 
        /// </summary>
        /// <param name="healthEntityBLL"></param>
        public HealthEntityController(IHealthEntityBLL healthEntityBLL, IDoctorBLL doctorBLL,IUserBLL userBLL, IConfiguration configuration)
        {

            _healthEntityBLL = healthEntityBLL;
            _doctorBLL = doctorBLL;
            this._userBLL = userBLL;
            _configuration = configuration;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="createHealthEntityDoctorDto"></param>
        /// <param name="clinicLogo"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorClinicIdDto>> CreateHealthEntity([FromForm] CreateHealthEntityDoctorDto createHealthEntityDoctorDto, HealthEntityTypeEnum healthEntityTypeEnum, IFormFile clinicLogo)
        {
            try
            {
                var userId = GetUserIdFromToken();
                if (clinicLogo != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(clinicLogo.FileName, clinicLogo.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(clinicLogo.OpenReadStream()), 700, 700);


                        var dbPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Logo");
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

                        var response = await _healthEntityBLL.CreateDoctorHealthEntity(createHealthEntityDoctorDto, healthEntityTypeEnum, dbPath, Convert.ToInt32(userId));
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
                                         Sucess = false
                                     }); ;


                    }
                }
                else
                {
                    return BadRequest(

                                new BaseResponse()
                                {

                                    Message = ErrorMessage.UploadClinicLogo,
                                    MessageCode = StatusCodes.Status406NotAcceptable,
                                    Sucess = false
                                }); ; ;
                }
            }

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }





        /// <summary>
        /// 
        /// </summary>
        /// <param name="GetHealthEntity"></param>
        /// <param name="healthEntityTypeEnum"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorClinicIdDto>> GetHealthEntity(HealthEntitySearchDto healthEntityTypeEnum)
        {

            var response = await _healthEntityBLL.GetHealthEntity(healthEntityTypeEnum);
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

                                Message = ErrorMessage.UploadClinicLogo,
                                MessageCode = StatusCodes.Status406NotAcceptable,
                                Sucess = false
                            }); ; ;
            }

        }


        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> ChangeStatusPolyClinic(int PolyInfoID, int StatusID)
        {

            var response = await _healthEntityBLL.ChangeStatusPolyClinic(PolyInfoID, StatusID);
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

                                Message = ErrorMessage.UploadClinicLogo,
                                MessageCode = StatusCodes.Status406NotAcceptable,
                                Sucess = false
                            }); ; ;
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<OwnerDTO>> GetpolyOwnerByID(int ownerID)
        {

            var response = await _healthEntityBLL.GetPolyClinicOwner(ownerID);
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

                                Message = ErrorMessage.InternalServerError,
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            }); ; ;
            }

        }


        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetDoctorClinicIdDto>> GetPolyClinicInfoByID(int InfoID)
        {

            var response = await _healthEntityBLL.GetPolyClinicInfo(InfoID);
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

                                Message = ErrorMessage.InternalServerError,
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            }); ; ;
            }

        }


        /// <summary>
        /// GetHealthEntityPagedList
        /// </summary>
        /// <param name="clinicRatePagedList"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult> GetHealthEntityPagedList([FromQuery] HealthEntityRatePagedList clinicRatePagedList, int? specId,string searchByName = "", string searchedByAddress = "", string searchByDoctor = "")
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            if (!string.IsNullOrWhiteSpace(searchByDoctor))
            {
                var doctorResponse = await _healthEntityBLL.SearchDoctorInHealthEntity(searchByDoctor, null, specId, clinicRatePagedList.SkipCount, clinicRatePagedList.MaxResultCount, lang);
                if (doctorResponse.Success)
                    return Ok(doctorResponse);
                else
                    return BadRequest(doctorResponse);
            }

            var response = await _healthEntityBLL.GetAllHealthEntity(clinicRatePagedList, lang, searchByName, searchedByAddress);
            if (response.Success)
                return Ok(response);
            else
                return BadRequest(response);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<List<GetHealthEntityDoctorDto>>> GetFilteredHealthEntity(HealthEntitySearchedResult pagedResultRequestDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetNewHealthEntity(pagedResultRequestDto, lang);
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
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetDoctorClinicDto>>> GetFilteredPolyClinics(PolyClinicSearchDTO pagedResultRequestDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            int  HealthEntity = 6;
            if (!string.IsNullOrWhiteSpace(pagedResultRequestDto.searchByDoctor))
            {
                var doctorResponse = await _healthEntityBLL.SearchDoctorInHealthEntity(pagedResultRequestDto.searchByDoctor, HealthEntity , pagedResultRequestDto.SpecID, pagedResultRequestDto.SkipCount,pagedResultRequestDto.MaxResultCount, lang);
                if (doctorResponse.Success)
                    return Ok(doctorResponse);
                else
                    return BadRequest(doctorResponse);
            }
            var response = await _doctorBLL.GetFilteredPolyClinics(pagedResultRequestDto, lang);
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
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<PolyClinicResponse>> GetNewFilteredPolyClinics(PolyClinicSearchDTO pagedResultRequestDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetNewFilteredPolyClinics(pagedResultRequestDto, lang);

            if (response?.Success == true)
            {
                Response.Headers.Add("X-PolyClinics-Count", response.Data.Count.ToString());
                return Ok(response);
            }
            return BadRequest(response);
        }


        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetDoctorClinicDto>>> GetFilteredPolyClinics2([FromQuery] PolyClinicSearchDTO pagedResultRequestDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetFilteredPolyClinics(pagedResultRequestDto, lang);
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
        [HttpPost]
        public async Task<ActionResult<OwnerDTO>> UpdatePolyClinicOwner([FromForm] OwnerDTO ownerDTO, IFormFile ID_Front)
        {
            try
            {
                var dbPath = "";
                if (ID_Front != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(ID_Front.FileName, ID_Front.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(ID_Front.OpenReadStream()), 700, 700);


                        dbPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Poly_Owner");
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
                                     }); ;


                    }
                }
                var response = await _healthEntityBLL.UpdatePolyClinicOwner(ownerDTO, dbPath);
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

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }
        /// <summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<InfoDto>> UpdatePolyClinicInfo([FromForm] InfoDto info, IFormFile TaxCertificateImage)
        {
            try
            {
                var dbPath = "";
                if (TaxCertificateImage != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(TaxCertificateImage.FileName, TaxCertificateImage.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(TaxCertificateImage.OpenReadStream()), 700, 700);


                        dbPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Poly_Info");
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
                                     }); ;


                    }
                }
                var response = await _healthEntityBLL.UpdatePolyClinicInfo(info, dbPath);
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

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }
        /// <summary>
        /// UpdateServiceEmailByEmail
        /// </summary>
        /// <param name="Email"></param>
        /// <returns></returns>


        ///// <summary>
        ///// 
        ///// </summary>
        ///// <returns></returns>
        //[Route("[action]")]
        //[HttpGet]
        //public async Task<ActionResult<OperationStatues>> DeleteHealthEntity(int ClinicId)
        //{
        //    var response = await _doctorBLL.DeleteClinic(ClinicId);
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
        /// Delete HealthEntity and all its related records (offers, gallery, videos, appointments, etc.)
        /// Only Admin users (UserTypeId == 1) are authorized to delete
        /// </summary>
        /// <param name="healthEntityId">The ID of the HealthEntity to delete</param>
        /// <returns>Operation status</returns>
        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<OperationStatues>> DeleteHealthEntityWithRelations(int healthEntityId)
        {
            try
            {
                // Get user ID from token
                var userId = GetUserIdFromToken();
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(
                      new BaseResponse()
                      {
                          Message = "User not authenticated",
                          MessageCode = StatusCodes.Status401Unauthorized,
                          Sucess = false
                      });
                }

                // Check user role authorization - only UserTypeId 1 (Admin) can delete
                var userResponse = await _userBLL.GetUser(int.Parse(userId));
                if (userResponse == null || userResponse.Data == null || userResponse.Data.RoleID != 1)
                {
                    return StatusCode(StatusCodes.Status403Forbidden,
                      new BaseResponse()
                      {
                          Message = "You are not authorized to delete HealthEntity. Only Admin users can perform this action.",
                          MessageCode = StatusCodes.Status403Forbidden,
                          Sucess = false
                      });
                }

                var response = await _doctorBLL.DeleteHealthEntityWithRelations(healthEntityId);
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
                    return NotFound(
                      new BaseResponse()
                      {
                          Message = "HealthEntity not found",
                          MessageCode = StatusCodes.Status404NotFound,
                          Sucess = false
                      });
                }
            }
            catch (Exception)
            {
                return BadRequest(
                    new BaseResponse()
                    {
                        Message = ErrorMessage.InternalServerError,
                        MessageCode = 500,
                        Sucess = false
                    });
            }
        }



        ///Poly Clinic
        ///
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OwnerIdDto>> CreatePolyClinicOwner([FromForm] OwnerDTO ownerDTO, IFormFile ID_Front)
        {
            try
            {
                var dbPath = "";
                if (ID_Front != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(ID_Front.FileName, ID_Front.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(ID_Front.OpenReadStream()), 700, 700);


                        dbPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Poly_Owner");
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
                                     }); ;


                    }
                }
                var response = await _healthEntityBLL.CreatePolyClinicOwner(ownerDTO, dbPath);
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

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }



        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OwnerIdDto>> CreatePolyClinicOwnerBackImg([FromForm] OwnerIdDto ownerDTO, IFormFile ID_Back)
        {
            try
            {
                if (ID_Back != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(ID_Back.FileName, ID_Back.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(ID_Back.OpenReadStream()), 700, 700);


                        var dbPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Poly_Owner");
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

                        var response = await _healthEntityBLL.CreatePolyClinicOwnerBackImg(ownerDTO, dbPath);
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
                                         Sucess = false
                                     }); ;


                    }
                }
                else
                {
                    return BadRequest(

                                new BaseResponse()
                                {

                                    Message = ErrorMessage.UploadClinicLogo,
                                    MessageCode = StatusCodes.Status406NotAcceptable,
                                    Sucess = false
                                }); ; ;
                }
            }

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }



        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<InfoIDDto>> CreatePolyClinicInfo([FromForm] InfoDto info, IFormFile TaxCertificateImage)
        {
            try
            {
                var dbPath = "";
                if (TaxCertificateImage != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(TaxCertificateImage.FileName, TaxCertificateImage.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(TaxCertificateImage.OpenReadStream()), 700, 700);


                        dbPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Poly_Info");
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
                                     }); ;


                    }
                }
                var response = await _healthEntityBLL.CreatePolyClinicInfo(info, dbPath);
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

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }



        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<List<InfoIDDto>>> CreatePolyClinicInfoImg2([FromForm] InfoIDDto info, IFormFile TaxCertificateImage2)
        {
            try
            {
                if (TaxCertificateImage2 != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(TaxCertificateImage2.FileName, TaxCertificateImage2.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(TaxCertificateImage2.OpenReadStream()), 700, 700);


                        var dbPath = await UploadImageToBlobAsync(imageResize, "HealthEntity/Poly_Info");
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

                        var response = await _healthEntityBLL.CreatePolyClinicInfoImg2(info, dbPath);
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
                                         Sucess = false
                                     }); ;


                    }
                }
                else
                {
                    return BadRequest(

                                new BaseResponse()
                                {

                                    Message = ErrorMessage.UploadClinicLogo,
                                    MessageCode = StatusCodes.Status406NotAcceptable,
                                    Sucess = false
                                }); ; ;
                }
            }

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }


        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<InfoDto>> GetPolyInfoList()
        {

            var response = await _healthEntityBLL.GetPolyInfoList();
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

                                Message = ErrorMessage.InternalServerError,
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            }); ; ;
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetHealthEntityDoctorDto>> GetPolyClinicList(int infoID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetPolyClinicList(infoID, lang);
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

                                Message = ErrorMessage.InternalServerError,
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            }); ; ;
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetServiceTestsDto>>> GetServicesByType([FromQuery] int typeId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var services = await _healthEntityBLL.GetServicesByType(typeId, lang);

            if (services != null && services.Data.Any())
            {
                return Ok(services);
            }
            else
            {
                return NotFound(new BaseResponse { MessageCode = StatusCodes.Status404NotFound });
            }
        }


        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<LabDto>>> GetLabsByTypeId([FromQuery] int typeId, string labName = null)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var labs = await _healthEntityBLL.GetLabsByTypeId(typeId, lang, labName);

            if (labs != null && labs.Data.Any())
            {
                return Ok(labs);
            }
            else
            {
                return NotFound(new BaseResponse { MessageCode = StatusCodes.Status404NotFound, Message = "No labs found" });
            }
        }



        //[Route("[action]")]
        //[HttpPost]
        //public async Task<ActionResult<List<GetLabDto>>> GetLabsByServices([FromBody] LabServiceInputDto inputDto)
        //{
        //    var lang = Request.Path.ToUriComponent().Split('/')[2];  
        //    var serviceIds = inputDto.ServiceIds ?? new List<int>();  

        //    var labs = await _healthEntityBLL.GetLabsByServices(serviceIds, inputDto.TypeId, lang);

        //    if (labs != null && labs.Data.Any())
        //    {
        //        return Ok(labs);
        //    }
        //    else
        //    {
        //        return NotFound(new BaseResponse { MessageCode = StatusCodes.Status404NotFound });
        //    }
        //}


        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> GetLabsByFilters([FromBody] LabsRequestDto request)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            if (request.ServiceIds == null || !request.ServiceIds.Any())
            {
                return BadRequest(new { message = "Service IDs are required." });
            }

            if (request.TypeId <= 0)
            {
                return BadRequest(new { message = "Type ID is required." });
            }

            var result = await _healthEntityBLL.GetLabsByServicesAndLocation(request.ServiceIds, request.TypeId, lang, request.CityId, request.AreaId,request.LabName);

            if (result.Success)
            {
                return Ok(result);
            }

            return NotFound(new BaseResponse { MessageCode = StatusCodes.Status404NotFound });
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> GetLabBranches([FromBody] LabBranchesRequestDto request)
        {
            try
            {
                var lang = Request.Path.ToUriComponent().Split('/')[2];

                var response = await _healthEntityBLL.GetLabBranchesByServicesAndLocation(
                    request.LabId,
                    request.ServiceIds,
                    request.CityId,
                    request.AreaId,
                    request.TypeId,
                    lang
                );

                if (response.Data == null || !response.Data.Any())
                {
                    return NotFound(new { Message = "No branches found" });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing your request.", Details = ex.Message });
            }
        }


        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetLabAvailabilityByLabId(int labId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _healthEntityBLL.GetLabAvailabilityByLabId(labId, lang);

            if (result == null || result.Data == null || !result.Data.Any())
            {
                return NotFound(

               new BaseResponse()
               {

                   Message = "No availability found for the given LabId.",
                   MessageCode = 404,
                   Sucess = false
               });

               
            }

            return Ok(result);
        }


        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CreateLaboratoryReservation([FromBody] CreateAppointmentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetUserIdFromToken();

                var result = await _healthEntityBLL.CreateAppointmentAsync(int.Parse(userId), request.LabAvailabilityId, request.BranchId, request.ServiceIds, request.AppointmentDate);

                if (!result.Success)
                {
                    return BadRequest(new { message = result.Message });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal Server Error: {ex.Message}" });
            }
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetPatientAppointments()
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _healthEntityBLL.GetAppointmentsByPatientIdAsync(int.Parse(userId), lang);

            if (response.Success)
            {
                return Ok(response);
            }
            return NotFound(response.Message);
        }

        /// <summary>
        /// Import HealthEntity data from Excel file
        /// </summary>
        /// <param name="file">Excel file containing HealthEntity data</param>
        /// <param name="healthEntityTypeId">Type of HealthEntity to import</param>
        /// <returns>Operation status with count of imported records</returns>
        [HttpPost("import-from-excel")]
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)] // 100MB limit
        [RequestSizeLimit(104857600)]
        public async Task<ActionResult<Response<int>>> ImportFromExcel(IFormFile file, int healthEntityTypeId) 
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new Response<int> 
                    { 
                        Success = false, 
                        Message = "Please select a file to upload.",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new Response<int> 
                    { 
                        Success = false, 
                        Message = "Only .xlsx files are allowed.",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                //var userId = GetUserIdFromToken();
                //if (string.IsNullOrEmpty(userId))
                //{
                //    return Unauthorized(new Response<int> 
                //    { 
                //        Success = false, 
                //        Message = "User not authenticated.",
                //        MessageCode = StatusCodes.Status401Unauthorized
                //    });
                //}

                var healthEntities = new List<HealthEntity>();
                var errors = new List<string>();
                int rowNumber = 2; // Start from row 2 (1-based) to skip header

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        var rowCount = worksheet.Dimension?.Rows ?? 0;

                        // Validate header row
                        var headerRow = 1;
                        var expectedHeaders = new[] { "Name", "NameAr", "CityId", "PhoneNumbers", "Address" };
                        for (int i = 0; i < expectedHeaders.Length; i++)
                        {
                            var header = worksheet.Cells[headerRow, i + 1].Text?.Trim();
                            if (header != expectedHeaders[i])
                            {
                                return BadRequest(new Response<int>
                                {
                                    Success = false,
                                    Message = $"Invalid Excel format. Expected header at column {i + 1} to be '{expectedHeaders[i]}' but found '{header}'",
                                    MessageCode = StatusCodes.Status400BadRequest
                                });
                            }
                        }

                        // Process data rows
                        for (rowNumber = 2; rowNumber <= rowCount; rowNumber++)
                        {
                            try
                            {
                                var name = worksheet.Cells[rowNumber, 1].Text?.Trim();
                                var nameAr = worksheet.Cells[rowNumber, 2].Text?.Trim();
                                var cityIdStr = worksheet.Cells[rowNumber, 3].Text?.Trim();
                                var phone = worksheet.Cells[rowNumber, 4].Text?.Trim();
                                var address = worksheet.Cells[rowNumber, 5].Text?.Trim();

                                var rowErrors = new List<string>();
                                if (string.IsNullOrWhiteSpace(name))
                                    rowErrors.Add("Name is required");
                                if (string.IsNullOrWhiteSpace(nameAr))
                                    rowErrors.Add("NameAr is required");
                                if (string.IsNullOrWhiteSpace(address))
                                    rowErrors.Add("address is required");
                                int cityId = 0; 
                                if (string.IsNullOrWhiteSpace(cityIdStr) || !int.TryParse(cityIdStr, out cityId))
                                {
                                    rowErrors.Add("Valid CityId is required");
                                }

                                if (rowErrors.Any())
                                {
                                    errors.Add($"Row {rowNumber}: {string.Join(", ", rowErrors)}");
                                    continue;
                                }

                               

                                var healthEntity = new HealthEntity
                                {
                                    Name = name,
                                    NameAr = nameAr,
                                    CityId = cityId,
                                    CountryId=1,
                                    Address = address,
                                    HealthEntityTypeId = healthEntityTypeId,
                                    CreatedDate = DateTime.Now,
                                    Inactive = false,
                                    IsApproved = true,
                                    HealthEntityPhones = string.IsNullOrWhiteSpace(phone) ? 
                                        new List<HealthEntityPhone>() : 
                                        new List<HealthEntityPhone> 
                                        { 
                                            new HealthEntityPhone 
                                            { 
                                                Phone = phone,
                                                Name = "Primary",
                                                NameAr = "رئيسي"
                                            } 
                                        }
                                };

                                healthEntities.Add(healthEntity);
                            }
                            catch (Exception ex)
                            {
                                errors.Add($"Error processing row {rowNumber}: {ex.Message}");
                            }
                        }
                    }
                }



                if (!healthEntities.Any())
                {
                    var errorMessage = "No valid data found in the Excel file.";
                    if (errors.Any())
                    {
                        errorMessage += "\n\nErrors:\n" + string.Join("\n", errors);
                    }

                    return BadRequest(new Response<int> 
                    { 
                        Success = false, 
                        Message = errorMessage,
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                // Save to database
                var successCount = 0;
                foreach (var entity in healthEntities)
                {
                    try
                    {
                        // Use your existing BLL method to save the entity
                        var result = await _healthEntityBLL.CreateHealthEntityFromImport(entity);
                        if (result.Success)
                            successCount++;
                        else
                            errors.Add($"Failed to save {entity.Name}: {result.Message}");
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Error saving {entity.Name}: {ex.Message}");
                    }
                }

                // Build the response message with success/error details
                var message = $"Successfully imported {successCount} out of {healthEntities.Count} records.";
                if (errors.Any())
                {
                    message += "\n\nErrors:\n" + string.Join("\n", errors);
                }

                var response = new Response<int>
                {
                    Success = successCount > 0,
                    Message = message,
                    Data = successCount,
                    MessageCode = successCount > 0 ? StatusCodes.Status200OK : StatusCodes.Status400BadRequest
                };

                if (successCount > 0)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<int> 
                { 
                    Success = false, 
                    Message = $"An error occurred while processing the file: {ex.Message}",
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Update HealthEntity Address from Excel file (NameAr, Address columns)
        /// </summary>
        /// <param name="excelFile">Excel file with NameAr and Address columns</param>
        /// <returns>Update result summary</returns>
        [HttpPost("UpdateAddressFromExcel")]
        public async Task<IActionResult> UpdateAddressFromExcel(
      IFormFile excelFile)
        {
            try
            {
                if (excelFile == null || excelFile.Length == 0)
                {
                    return BadRequest(new Response<UpdateHealthEntityAddressExcelResultDto>
                    {
                        Success = false,
                        Message = "Please upload a valid Excel file",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                // Validate file extension
                var fileExtension = Path.GetExtension(excelFile.FileName).ToLower();
                if (fileExtension != ".xlsx" && fileExtension != ".xls")
                {
                    return BadRequest(new Response<UpdateHealthEntityAddressExcelResultDto>
                    {
                        Success = false,
                        Message = "Only Excel files (.xlsx, .xls) are allowed",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                var addressUpdates = new List<UpdateHealthEntityAddressDto>();

                // Read Excel file
                using (var stream = new MemoryStream())
                {
                    await excelFile.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        var workSheet = package.Workbook.Worksheets[0];
                        int rowCount = workSheet.Dimension?.Rows ?? 0;

                        if (rowCount == 0)
                        {
                            return BadRequest(new Response<UpdateHealthEntityAddressExcelResultDto>
                            {
                                Success = false,
                                Message = "Excel file is empty",
                                MessageCode = StatusCodes.Status400BadRequest
                            });
                        }

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var idCell = workSheet.Cells[row, 1]?.Value?.ToString()?.Trim();
                            var addressCell = workSheet.Cells[row, 2]?.Value?.ToString()?.Trim();

                            if (long.TryParse(idCell, out var id) && id > 0)
                            {
                                addressUpdates.Add(new UpdateHealthEntityAddressDto
                                {
                                    Id = id,
                                    Address = addressCell
                                });
                            }
                        }

                    }
                }

                if (addressUpdates.Count == 0)
                {
                    return BadRequest(new Response<UpdateHealthEntityAddressExcelResultDto>
                    {
                        Success = false,
                        Message = "No valid data found in Excel file",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                // Call BLL method
                var response = await _healthEntityBLL.UpdateHealthEntityAddressFromExcel(addressUpdates);

                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<UpdateHealthEntityAddressExcelResultDto>
                {
                    Success = false,
                    Message = $"An error occurred while processing the file: {ex.Message}",
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Update HealthEntity CityId/AreaId from Excel file (Id, CityId, AreaId columns), restricted to HealthEntityTypeId = 1
        /// </summary>
        /// <param name="excelFile">Excel file with Id, CityId, AreaId columns</param>
        /// <returns>Update result summary</returns>
        [HttpPost("UpdateCityAreaFromExcel")]
        public async Task<IActionResult> UpdateCityAreaFromExcel(
      IFormFile excelFile)
        {
            try
            {
                if (excelFile == null || excelFile.Length == 0)
                {
                    return BadRequest(new Response<UpdateHealthEntityCityAreaExcelResultDto>
                    {
                        Success = false,
                        Message = "Please upload a valid Excel file",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                var fileExtension = Path.GetExtension(excelFile.FileName).ToLower();
                if (fileExtension != ".xlsx" && fileExtension != ".xls")
                {
                    return BadRequest(new Response<UpdateHealthEntityCityAreaExcelResultDto>
                    {
                        Success = false,
                        Message = "Only Excel files (.xlsx, .xls) are allowed",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                var cityAreaUpdates = new List<UpdateHealthEntityCityAreaDto>();

                using (var stream = new MemoryStream())
                {
                    await excelFile.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        var workSheet = package.Workbook.Worksheets[0];
                        int rowCount = workSheet.Dimension?.Rows ?? 0;

                        if (rowCount == 0)
                        {
                            return BadRequest(new Response<UpdateHealthEntityCityAreaExcelResultDto>
                            {
                                Success = false,
                                Message = "Excel file is empty",
                                MessageCode = StatusCodes.Status400BadRequest
                            });
                        }

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var idCell = workSheet.Cells[row, 1]?.Value?.ToString()?.Trim();
                            var cityIdCell = workSheet.Cells[row, 2]?.Value?.ToString()?.Trim();
                            var areaIdCell = workSheet.Cells[row, 3]?.Value?.ToString()?.Trim();

                            if (long.TryParse(idCell, out var id) && id > 0)
                            {
                                int? cityId = int.TryParse(cityIdCell, out var cityIdValue) ? cityIdValue : (int?)null;
                                int? areaId = int.TryParse(areaIdCell, out var areaIdValue) ? areaIdValue : (int?)null;

                                cityAreaUpdates.Add(new UpdateHealthEntityCityAreaDto
                                {
                                    Id = id,
                                    CityId = cityId,
                                    AreaId = areaId
                                });
                            }
                        }
                    }
                }

                if (cityAreaUpdates.Count == 0)
                {
                    return BadRequest(new Response<UpdateHealthEntityCityAreaExcelResultDto>
                    {
                        Success = false,
                        Message = "No valid data found in Excel file",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                var response = await _healthEntityBLL.UpdateHealthEntityCityAreaFromExcel(cityAreaUpdates);

                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<UpdateHealthEntityCityAreaExcelResultDto>
                {
                    Success = false,
                    Message = $"An error occurred while processing the file: {ex.Message}",
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        [HttpPost("UpdateDoctorHealthEntityAddressFromExcel")]
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        public async Task<IActionResult> UpdateDoctorHealthEntityAddressFromExcel(IFormFile excelFile)
        {
            try
            {
                if (excelFile == null || excelFile.Length == 0)
                {
                    return BadRequest(new Response<UpdateDoctorHealthEntityAddressExcelResultDto>
                    {
                        Success = false,
                        Message = "Please upload a valid Excel file",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                var extension = Path.GetExtension(excelFile.FileName).ToLower();
                if (extension != ".xlsx" && extension != ".xls")
                {
                    return BadRequest(new Response<UpdateDoctorHealthEntityAddressExcelResultDto>
                    {
                        Success = false,
                        Message = "Only Excel files (.xlsx, .xls) are allowed",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                var addressUpdates = new List<UpdateDoctorHealthEntityAddressDto>();
                var errors = new List<string>();

                using (var stream = new MemoryStream())
                {
                    await excelFile.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        var rowCount = worksheet.Dimension?.Rows ?? 0;

                        if (rowCount < 2)
                        {
                            return BadRequest(new Response<UpdateDoctorHealthEntityAddressExcelResultDto>
                            {
                                Success = false,
                                Message = "Excel file must contain at least one data row.",
                                MessageCode = StatusCodes.Status400BadRequest
                            });
                        }

                        var expectedHeaders = new[]
                        {
                            "SyndicateID",
                            "HealthEntityName_EN",
                            "HealthEntityName_AR",
                            "Street",
                            "Land Mark",
                            "BlockNo",
                            "FloorNo",
                            "ApartmentNo",
                            "CityName_AR",
                            "AreaName_AR",
                            "AddressFull"
                        };

                        for (int col = 1; col <= expectedHeaders.Length; col++)
                        {
                            var header = worksheet.Cells[1, col]?.Text?.Trim();
                            if (!NormalizeHeader(header).Equals(NormalizeHeader(expectedHeaders[col - 1]), StringComparison.OrdinalIgnoreCase))
                            {
                                return BadRequest(new Response<UpdateDoctorHealthEntityAddressExcelResultDto>
                                {
                                    Success = false,
                                    Message = $"Invalid Excel header at column {col}. Expected '{expectedHeaders[col - 1]}', found '{header}'",
                                    MessageCode = StatusCodes.Status400BadRequest
                                });
                            }
                        }

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var syndicateId = worksheet.Cells[row, 1]?.Text?.Trim();
                            var healthEntityNameEn = worksheet.Cells[row, 2]?.Text?.Trim();
                            var healthEntityNameAr = worksheet.Cells[row, 3]?.Text?.Trim();
                            var street = worksheet.Cells[row, 4]?.Text?.Trim();
                            var landmark = worksheet.Cells[row, 5]?.Text?.Trim();
                            var blockNo = worksheet.Cells[row, 6]?.Text?.Trim();
                            var floorNo = worksheet.Cells[row, 7]?.Text?.Trim();
                            var apartmentNo = worksheet.Cells[row, 8]?.Text?.Trim();
                            var cityNameAr = worksheet.Cells[row, 9]?.Text?.Trim();
                            var areaNameAr = worksheet.Cells[row, 10]?.Text?.Trim();
                            var addressFull = worksheet.Cells[row, 11]?.Text?.Trim();

                            if (string.IsNullOrWhiteSpace(syndicateId) && string.IsNullOrWhiteSpace(healthEntityNameEn) && string.IsNullOrWhiteSpace(healthEntityNameAr))
                            {
                                continue;
                            }

                            addressUpdates.Add(new UpdateDoctorHealthEntityAddressDto
                            {
                                RowNumber = row,
                                SyndicateId = syndicateId,
                                HealthEntityNameEN = healthEntityNameEn,
                                HealthEntityNameAR = healthEntityNameAr,
                                Street = street,
                                Landmark = landmark,
                                BlockNo = blockNo,
                                FloorNo = floorNo,
                                ApartmentNo = apartmentNo,
                                CityNameAR = cityNameAr,
                                AreaNameAR = areaNameAr,
                                AddressFull = addressFull
                            });
                        }
                    }
                }

                if (addressUpdates.Count == 0)
                {
                    return BadRequest(new Response<UpdateDoctorHealthEntityAddressExcelResultDto>
                    {
                        Success = false,
                        Message = "No valid rows found in the uploaded Excel file.",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                var response = await _healthEntityBLL.UpdateDoctorHealthEntityAddressFromExcel(addressUpdates);
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<UpdateDoctorHealthEntityAddressExcelResultDto>
                {
                    Success = false,
                    Message = $"An error occurred while processing the file: {ex.Message}",
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        private string NormalizeHeader(string header)
        {
            if (string.IsNullOrWhiteSpace(header))
                return string.Empty;

            return new string(header.Trim().Replace(" ", string.Empty).Replace("_", string.Empty).ToLowerInvariant().ToCharArray());
        }

        /// <summary>
        /// Update HealthEntity Name from Excel file (Id, Name columns)
        /// </summary>
        /// <param name="excelFile">Excel file with Id and Name columns</param>
        /// <returns>Update result summary</returns>
        [HttpPost("UpdateNameFromExcel")]
        public async Task<IActionResult> UpdateNameFromExcel(IFormFile excelFile)
        {
            try
            {
                if (excelFile == null || excelFile.Length == 0)
                {
                    return BadRequest(new Response<UpdateHealthEntityNameExcelResultDto>
                    {
                        Success = false,
                        Message = "Please upload a valid Excel file",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                var fileExtension = Path.GetExtension(excelFile.FileName).ToLower();
                if (fileExtension != ".xlsx" && fileExtension != ".xls")
                {
                    return BadRequest(new Response<UpdateHealthEntityNameExcelResultDto>
                    {
                        Success = false,
                        Message = "Only Excel files (.xlsx, .xls) are allowed",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                var nameUpdates = new List<UpdateHealthEntityNameDto>();

                using (var stream = new MemoryStream())
                {
                    await excelFile.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        var workSheet = package.Workbook.Worksheets[0];
                        int rowCount = workSheet.Dimension?.Rows ?? 0;

                        if (rowCount == 0)
                        {
                            return BadRequest(new Response<UpdateHealthEntityNameExcelResultDto>
                            {
                                Success = false,
                                Message = "Excel file is empty",
                                MessageCode = StatusCodes.Status400BadRequest
                            });
                        }

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var idCell = workSheet.Cells[row, 1]?.Value?.ToString()?.Trim();
                            var nameCell = workSheet.Cells[row, 2]?.Value?.ToString()?.Trim();

                            if (long.TryParse(idCell, out var id) && id > 0)
                            {
                                nameUpdates.Add(new UpdateHealthEntityNameDto
                                {
                                    Id = id,
                                    Name = nameCell
                                });
                            }
                        }
                    }
                }

                if (nameUpdates.Count == 0)
                {
                    return BadRequest(new Response<UpdateHealthEntityNameExcelResultDto>
                    {
                        Success = false,
                        Message = "No valid data found in Excel file",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                var response = await _healthEntityBLL.UpdateHealthEntityNameFromExcel(nameUpdates);

                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<UpdateHealthEntityNameExcelResultDto>
                {
                    Success = false,
                    Message = $"An error occurred while processing the file: {ex.Message}",
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        private async Task<string> UploadImageToBlobAsync(Image image, string blobFolder)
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
    }
}


