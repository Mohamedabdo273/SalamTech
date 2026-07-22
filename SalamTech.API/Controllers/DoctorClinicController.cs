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
using SalamTech.BLL.Interfaces;
using SalamTech.DTO;
using SalamTech.DTO.DoctorSearchOutput;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.Offers;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace SalamTech.API.Controllers
{
   // [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DoctorClinicController : BaseController
    {
        public readonly IDoctorBLL _doctorBLL;
        public readonly IHealthEntityBLL _healthEntityBLL;
        private readonly IDoctorWebhookService _doctorWebhookService;
        private readonly IConfiguration _configuration;
        private readonly IZohoRegistrationService _zohoRegistrationService;
        private readonly ILogger<DoctorClinicController> _logger;

        public DoctorClinicController(IDoctorBLL doctorBLL, IHealthEntityBLL healthEntityBLL, IDoctorWebhookService doctorWebhookService, IConfiguration configuration, IZohoRegistrationService zohoRegistrationService, ILogger<DoctorClinicController> logger)
        {

            _doctorBLL = doctorBLL;
            _healthEntityBLL = healthEntityBLL;
            _doctorWebhookService = doctorWebhookService;
            _configuration = configuration;
            _zohoRegistrationService = zohoRegistrationService;
            _logger = logger;

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="createHealthEntityDoctorDto"></param>
        /// <param name="clinicLogo"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorClinicIdDto>> CreateDoctorClinic([FromForm] CreateHealthEntityDoctorDto createHealthEntityDoctorDto, IFormFile clinicLogo, HealthEntityTypeEnum healthEntityTypeEnum = HealthEntityTypeEnum.PrivateClinic)
        {
            setCulture(Request.Path.ToUriComponent());
            if (clinicLogo != null)
            {


                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(clinicLogo.FileName, clinicLogo.Length);
                if (imageValidation == null)
                {
                    var imageResize = reSizeImage.ResizeImage(Image.Load(clinicLogo.OpenReadStream()), 700, 700);
                    var imageUrl = await UploadImageToBlobAsync(imageResize, "Doctor/Clinic");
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

                    var userId = GetUserIdFromToken();
                    var response = await _doctorBLL.CreateDoctorHealthEntity(createHealthEntityDoctorDto, int.Parse(userId), imageUrl, healthEntityTypeEnum, false);
                    if (response != null)
                    {
                        if (response.Success)
                        {
                            // Trigger webhook to sync health entity to Zoho
                            if (response.Data?.ClinicId > 0)
                            {
                                await _doctorWebhookService.OnHealthEntityCreatedAsync(response.Data.ClinicId);

                                _ = Task.Run(async () =>
                                {
                                    try { await _zohoRegistrationService.PushClinicToZohoAsync(response.Data.ClinicId); }
                                    catch (Exception ex) { _logger.LogError(ex, "Zoho clinic push failed for clinicId={Id}", response.Data.ClinicId); }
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
                             });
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
        public async Task<ActionResult<GetDoctorClinicIdDto>> CreateExtraInfoInDoctorClinic([FromForm] CreateExtraInfoInHealthEntityDto createExtraInfoInHealthEntityDto)
        {


            setCulture(Request.Path.ToUriComponent());

            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.CreateExtraInfoInDoctorHealthEntity(createExtraInfoInHealthEntityDto, int.Parse(userId));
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
        public async Task<ActionResult<HealthEntityOffer>> CreateClinicOffer(CreateHealthEntityOffersDTO createHealthEntityOffersDTO)
        {



            setCulture(Request.Path.ToUriComponent());

            var response = await _doctorBLL.CreateClinicOffer(createHealthEntityOffersDTO);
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
        public async Task<ActionResult<List<GetHealthEntityOffersDTO>>> GetHealthEntityOffer(int doctorID = 0)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetHealthEntityOfeer(Convert.ToInt32(userId), lang, doctorID);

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
        public async Task<ActionResult<List<GetHealthEntityOffersDTO>>> GetDoctorswithOffers()
        {
            setCulture(Request.Path.ToUriComponent());
            var response = await _doctorBLL.GetDoctorswithOffers();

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
        public async Task<ActionResult<List<GetHealthEntityGalleryDto>>> GetHealthEntityOfferById(int offerId)
        {
            setCulture(Request.Path.ToUriComponent());
            var response = await _doctorBLL.GetHealthEntityOfferByOfferId(offerId);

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
        [Authorize]
        public async Task<ActionResult<GetHealthEntityOffersDTO>> UpdateHealthEntityOfferByOfferId([FromBody] UpdateHealthEntityOffer updateHealthEntityOffer)
        {
            setCulture(Request.Path.ToUriComponent());
            var acount = await _doctorBLL.UpdateHealthEntityOfferByOfferId(updateHealthEntityOffer);
            if (acount != null)
            {
                if (acount.Success)
                {
                    return Ok(acount);
                }
                else
                {
                    return BadRequest(acount);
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
        public async Task<ActionResult<List<GetHealthEntityOfferGalleryDto>>> GetClinicOfferGalleryByOfferId([FromQuery] HealthEntityOffer healthEntityOffer)
        {
            setCulture(Request.Path.ToUriComponent());

            var response = await _doctorBLL.GetHealthEntityOfferGallary(healthEntityOffer.offerId);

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
        [HttpDelete]
        public async Task<ActionResult<List<OperationStatues>>> DeleteOfferGallery([FromQuery] HelthEntityOfferGallaryInputDto helthEntityOfferGallaryInputDto)
        {
            setCulture(Request.Path.ToUriComponent());

            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.DeleteOfferGallary(helthEntityOfferGallaryInputDto.ClinicOfferGalleryId, Convert.ToInt32(userId));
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clinicGalleryInputDto"></param>
        /// <returns></returns>
        /// 
        /// <summary>
        /// 
        /// </summary>
        /// <param name="createHealthEntityGalleryDto"></param>
        /// <param name="clinicGallery"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetHealthEntityDoctorDto>> CreateOfferGallery([FromForm] HealthEntityOfferGalleryDto offerGalleryDto, IFormFile clinicGallery)
        {
            setCulture(Request.Path.ToUriComponent());
            if (clinicGallery != null)
            {
                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(clinicGallery.FileName, clinicGallery.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(clinicGallery.OpenReadStream()), 700, 700);
                    var imageUrl = await UploadImageToBlobAsync(imageResize, "Doctor/Clinic");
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
                    var userId = GetUserIdFromToken();
                    var response = await _doctorBLL.CreateHealthEntityOfeerGallary(offerGalleryDto, imageUrl, Convert.ToInt32(userId));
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

                                    Message = ErrorMessage.UploadImage,
                                    MessageCode = StatusCodes.Status406NotAcceptable,
                                    Sucess = false
                                }); ; ;
            }



        }

        /// <summary>
        ///  Update Clinic 
        /// </summary>
        /// <param name="updateHealthEntityDoctorDto"></param>
        /// <param name="clinicLogo"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorClinicIdDto>> UpdateDoctorClinic([FromForm] UpdateHealthEntityDoctorDto updateHealthEntityDoctorDto, IFormFile clinicLogo)
        {
            setCulture(Request.Path.ToUriComponent());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            if (clinicLogo != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(clinicLogo.FileName, clinicLogo.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(clinicLogo.OpenReadStream()), 700, 700);
                    var imageUrl = await UploadImageToBlobAsync(imageResize, "Doctor/Clinic");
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

                    var response = await _doctorBLL.UpdateDoctorHealthEntity(updateHealthEntityDoctorDto, imageUrl, lang, Convert.ToInt32(userId));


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
                var response = await _doctorBLL.UpdateDoctorHealthEntity(updateHealthEntityDoctorDto, null, lang, Convert.ToInt32(userId));


                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }





            }
        }




        ///// <summary>
        /////  Update Clinic 
        ///// </summary>
        ///// <param name="updateHealthEntityDoctorDto"></param>
        ///// <param name="clinicLogo"></param>
        ///// <returns></returns>
        //[Route("[action]")]
        //[HttpPost]
        //public async Task<ActionResult<GetDoctorClinicIdDto>> UpdateDoctorClinic([FromForm] UpdateHealthEntityDoctorDto updateHealthEntityDoctorDto, IFormFile clinicLogo)
        //{
        //    var userId = GetUserIdFromToken();
        //    if (clinicLogo != null)
        //    {

        //        ReSizeImage reSizeImage = new Helper.ReSizeImage();
        //        var imageValidation = reSizeImage.CheckImageSizeExtension(clinicLogo.FileName, clinicLogo.Length);
        //        if (imageValidation == null)
        //        {

        //            var imageResize = reSizeImage.ResizeImage(Image.Load(clinicLogo.OpenReadStream()), 700, 700);
        //            var folderName = Path.Combine("Images", "Doctor\\Clinic");
        //            var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

        //            var fileName = ContentDispositionHeaderValue.Parse(clinicLogo.ContentDisposition).FileName.Trim('"');
        //            fileName = Guid.NewGuid() + Path.GetExtension(fileName);
        //            var fullPath = Path.Combine(pathToSave, fileName);
        //            var dbPath = Path.Combine("/Images/Doctor/Clinic/", fileName);
        //            using (var stream = new FileStream(fullPath, FileMode.Create))
        //            {
        //                imageResize.SaveAsJpeg(stream);
        //                //clinicLogo.CopyTo(stream);
        //            }

        //            var response = await _doctorBLL.UpdateDoctorHealthEntity(updateHealthEntityDoctorDto, dbPath, Convert.ToInt32(userId));


        //            if (response.Success)
        //            {
        //                return Ok(response);
        //            }
        //            else
        //            {
        //                return BadRequest(response);
        //            }
        //        }
        //        else
        //        {
        //            return BadRequest(
        //                     new BaseResponse()
        //                     {
        //                         Message = imageValidation,
        //                         MessageCode = StatusCodes.Status406NotAcceptable,
        //                         Sucess = false
        //                     });
        //        }


        //    }

        //    else
        //    {
        //        var response = await _doctorBLL.UpdateDoctorHealthEntity(updateHealthEntityDoctorDto, null, Convert.ToInt32(userId));


        //        if (response.Success)
        //        {
        //            return Ok(response);
        //        }
        //        else
        //        {
        //            return BadRequest(response);
        //        }





        //    }
        //}


        /// <summary>
        ///  Update Clinic 
        /// </summary>
        /// <param name="updateHealthEntityDoctorDto"></param>
        /// <param name="clinicLogo"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorClinicIdDto>> UpdateDoctorClinic2([FromForm] UpdateDoctorClinicDto updateHealthEntityDoctorDto, IFormFile clinicLogo)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            if (clinicLogo != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(clinicLogo.FileName, clinicLogo.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(clinicLogo.OpenReadStream()), 700, 700);
                    var imageUrl = await UploadImageToBlobAsync(imageResize, "Doctor/Clinic");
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

                    var response = await _doctorBLL.UpdateDoctorHealthEntity2(updateHealthEntityDoctorDto, imageUrl, Convert.ToInt32(userId));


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
                var response = await _doctorBLL.UpdateDoctorHealthEntity2(updateHealthEntityDoctorDto, null, Convert.ToInt32(userId));


                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }





            }
        }
        /// <summary>
        /// Get doctor clinics 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetHealthEntityDoctorDto>>> GetDoctorClinics()
        {
            setCulture(Request.Path.ToUriComponent());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.GetDoctorClinics(int.Parse(userId), lang);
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
        /// <summary>
        /// Get clinic data by clinic Id
        /// </summary>
        /// <param name="clinicInputDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetHealthEntityDoctorDto>> GetDoctorClinicByClinicId([FromQuery] ClinicInputDto clinicInputDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorClinicById(clinicInputDto.ClinicId, lang);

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
        public async Task<ActionResult<GetHealthEntityDoctorDto>> GetDoctorPolyClinicByClinicId([FromQuery] PolyClinicInputDto clinicInputDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorPolyClinicSchedualByClinicId(clinicInputDto.ClinicId, clinicInputDto.DoctorID,   lang);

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
        /// <param name="createHealthEntityGalleryDto"></param>
        /// <param name="clinicGallery"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetHealthEntityDoctorDto>> CreateClinicGallery([FromForm] CreateHealthEntityGalleryDto createHealthEntityGalleryDto, IFormFile clinicGallery)
        {
            setCulture(Request.Path.ToUriComponent());
            if (clinicGallery != null)
            {
                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(clinicGallery.FileName, clinicGallery.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(clinicGallery.OpenReadStream()), 700, 700);
                    var imageUrl = await UploadImageToBlobAsync(imageResize, "Doctor/Clinic");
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
                    var userId = GetUserIdFromToken();
                    var response = await _doctorBLL.CreateHealthEntityGallary(createHealthEntityGalleryDto, imageUrl, Convert.ToInt32(userId));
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

                                    Message = ErrorMessage.UploadImage,
                                    MessageCode = StatusCodes.Status406NotAcceptable,
                                    Sucess = false
                                }); ; ;
            }



        }



        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<List<GetHealthEntityGalleryDto>>> DeleteClinicGallery([FromQuery] ClinicGalleryInputDto clinicGalleryInputDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.DeleteHealthEntityGallary(clinicGalleryInputDto.ClinicGalleryId, Convert.ToInt32(userId),false);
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
        /// <summary>
        /// Get clinic gallery by clinic id
        /// </summary>
        /// <param name="clinicInputDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<List<GetHealthEntityGalleryDto>>> DeleteHealthEntityVideo([FromQuery] ClinicVideoInputDto clinicVideoInputDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.DeleteHealthEntityVideo(clinicVideoInputDto.ClinicVideoId, Convert.ToInt32(userId));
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
        [HttpGet]
        public async Task<ActionResult<List<GetHealthEntityGalleryDto>>> GetClinicGalleryByClinicId([FromQuery] ClinicInputDto clinicInputDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var response = await _doctorBLL.GetHealthEntityGallary(clinicInputDto.ClinicId);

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
        public async Task<ActionResult<List<GetHealthEntityVideoDto>>> GetClinicVideoByClinicId([FromQuery] ClinicInput clinicInputDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var response = await _doctorBLL.GetHealthEntityVideo(clinicInputDto.ClinicId);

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
        /// <param name="createDoctorClinicWorkingSchedualDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateDoctorClinicSchedual([FromBody] CreateDoctorClinicWorkingSchedualDto createDoctorClinicWorkingSchedualDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();

            if (createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId != null && createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value != 0)
            {

            }
            else
            {
                createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId = (int)MedicalExaminationTypeEnumList.ClinicAppointment;
            }
            var response = await _doctorBLL.CreateDoctorClinicWorkingSchedual(createDoctorClinicWorkingSchedualDto, int.Parse(userId));
            if (response != null)
            {
                if (response.Success)
                {
                    _ = Task.Run(async () =>
                    {
                        try { await _zohoRegistrationService.PushClinicSchedulesToZohoAsync(createDoctorClinicWorkingSchedualDto.ClinicId); }
                        catch (Exception ex) { _logger.LogError(ex, "Zoho schedule push failed for clinicId={Id}", createDoctorClinicWorkingSchedualDto.ClinicId); }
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

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }






        }



        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateDoctorClinicSchedualPolyClinic([FromBody] CreateDoctorClinicWorkingSchedualPolyClinicDto createDoctorClinicWorkingSchedualDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var userId = GetUserIdFromToken();


            var response = await _doctorBLL.CreateDoctorClinicWorkingSchedualPolyClinic(createDoctorClinicWorkingSchedualDto, int.Parse(userId));
            if (response != null)
            {
                if (response.Success)
                {
                    _ = Task.Run(async () =>
                    {
                        try { await _zohoRegistrationService.PushClinicSchedulesToZohoAsync(createDoctorClinicWorkingSchedualDto.ClinicId); }
                        catch (Exception ex) { _logger.LogError(ex, "Zoho schedule push failed for clinicId={Id}", createDoctorClinicWorkingSchedualDto.ClinicId); }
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

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }






        }
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateDoctorClinicVideo([FromForm] HealthEntityVideoDto videoDto, IFormFile VideoFile)
        {

            var userId = Convert.ToInt32(GetUserIdFromToken());
            if (VideoFile != null)
            {

                if (VideoFile.Length > 15101546)
                {
                    return BadRequest(
                            new BaseResponse()
                            {
                                Message = "Invalid Size",
                                MessageCode = StatusCodes.Status406NotAcceptable,
                                Sucess = false
                            });
                }
                if (Path.GetExtension(VideoFile.FileName).ToLower().Equals(".mpg") || Path.GetExtension(VideoFile.FileName).ToLower().Equals(".mpeg")
                    || Path.GetExtension(VideoFile.FileName).ToLower().Equals(".avi"))
                {
                    return BadRequest(
                          new BaseResponse()
                          {
                              Message = "Invalid Extension",
                              MessageCode = StatusCodes.Status406NotAcceptable,
                              Sucess = false
                          });
                }


                var dbPath = await UploadVideoToBlobAsync(VideoFile, "Video/Doctor/Clinic");
                if (string.IsNullOrWhiteSpace(dbPath))
                {
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        new BaseResponse
                        {
                            Message = "Failed to upload video to Azure Blob Storage",
                            MessageCode = StatusCodes.Status500InternalServerError,
                            Sucess = false
                        });
                }

                var response = await _doctorBLL.CreateDoctorClinicVideo(videoDto, userId, dbPath);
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
        /// Update clinic schedual
        /// </summary>
        /// <param name="updateDoctorClinicWorkingSchedualDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
         public async Task<ActionResult<OperationStatues>> UpdateDoctorClinicSchedual(
        [FromBody] UpdateDoctorClinicWorkingSchedualDto updateDoctorClinicWorkingSchedualDto)
        {
            setCulture(Request.Path.ToUriComponent());

            var userIdRaw = GetUserIdFromToken();
            if (string.IsNullOrWhiteSpace(userIdRaw) || !int.TryParse(userIdRaw, out var userId))
            {
                return Unauthorized(new BaseResponse
                {
                    MessageCode = StatusCodes.Status401Unauthorized,
                    Message = "Invalid token"
                });
            }

            var response = await _doctorBLL.UpdateDoctorClinicSchedual(updateDoctorClinicWorkingSchedualDto, userId);

            if (response.Success)
                return Ok(response);
            else
                return BadRequest(response);
        }
        /// <summary>
        /// Get All clinic schedual by clinic id 
        /// </summary>
        /// <param name="clinicInputDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetClinicSchedualByClinicId([FromQuery] ClinicInputDto clinicInputDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorClinicSchedualByClinicId(clinicInputDto.ClinicId, clinicInputDto.MedicalExaminationTypeId ?? 0, lang);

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
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetPolyClinicDoctorsVideo([FromQuery] int PolyInfoID)
        {
            setCulture(Request.Path.ToUriComponent());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetPolyClinicDoctorsVideo(PolyInfoID);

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
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetPolyClinicSchedualByClinicId([FromQuery] PolyClinicInputDto clinicInputDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorPolyClinicSchedualByClinicId(clinicInputDto.ClinicId, clinicInputDto.DoctorID, lang);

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
        /// Get clinic day period  schedual by clinic id and day id
        /// </summary>
        /// <param name="clinicSchedualInputDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetDoctorServiceWorkingSchedualDto>>> GetClinicSchedualByClinicDayId([FromQuery] ClinicSchedualInputDto clinicSchedualInputDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorClinicSchedualByClinicDayId(clinicSchedualInputDto.ClinicId, clinicSchedualInputDto.DayId, clinicSchedualInputDto.MedicalExaminationTypeId ?? 0, clinicSchedualInputDto.BookDate, lang);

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
        [AllowAnonymous]
        public async Task<ActionResult<List<GetDoctorServiceWorkingSchedualDto>>> GetPolyClinicSchedualByClinicDayId([FromQuery] PolyClinicSchedualInputDto clinicSchedualInputDto)
        {
            setCulture(Request.Path.ToUriComponent());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorPolyClinicSchedualByClinicDayId(clinicSchedualInputDto.DoctorID, clinicSchedualInputDto.ClinicId, clinicSchedualInputDto.DayId, clinicSchedualInputDto.BookDate, lang);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {

                return BadRequest(response);
            }

        }

        //[Route("[action]")]
        //[HttpGet]
        //public async Task<ActionResult<List<GetDoctorServiceWorkingSchedualDto>>> GetClinicSchedualByClinicDayId([FromQuery] ClinicSchedualInputDto clinicSchedualInputDto)
        //{
        //    var lang = Request.Path.ToUriComponent().Split('/')[2];
        //    var response = await _doctorBLL.GetDoctorClinicSchedualByClinicDayId(clinicSchedualInputDto.ClinicId, clinicSchedualInputDto.DayId, clinicSchedualInputDto.MedicalExaminationTypeId ?? 0, clinicSchedualInputDto.BookDate, lang);

        //    if (response.Success)
        //    {
        //        return Ok(response);
        //    }
        //    else
        //    {

        //        return BadRequest(response);
        //    }








        //}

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
            setCulture(Request.Path.ToUriComponent());
            if (clinicLogo != null)
            {
                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(clinicLogo.FileName, clinicLogo.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(clinicLogo.OpenReadStream()), 700, 700);
                    var imageUrl = await UploadImageToBlobAsync(imageResize, "HealthEntity/Logo");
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

                    var response = await _healthEntityBLL.CreateDoctorHealthEntity(createHealthEntityDoctorDto, healthEntityTypeEnum, imageUrl);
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


        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetScheduale>>> GetSchedualeById(int SchedualeId)
        {
            setCulture(Request.Path.ToUriComponent());
            var response = await _doctorBLL.GetSchedualeById(SchedualeId);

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
        public async Task<ActionResult<OperationStatues>> DeleteDoctorClinicSchedual([FromBody] DeleteHealthEntityDoctorWorkingSchedualDto deleteHealthEntityDoctorWorkingSchedualDto)
        {
            var userId = GetUserIdFromToken();
            setCulture(Request.Path.ToUriComponent());
            var response = await _doctorBLL.DeleteDoctorClinicSchedual(deleteHealthEntityDoctorWorkingSchedualDto.SchedualId, deleteHealthEntityDoctorWorkingSchedualDto.IsApproved ?? false, Convert.ToInt32(userId));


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

        private async Task<string> UploadVideoToBlobAsync(IFormFile videoFile, string blobFolder)
        {
            var connectionString = _configuration["AzureBlob:ConnectionString"];
            if (string.IsNullOrWhiteSpace(connectionString))
                return null;

            var containerName = _configuration["AzureBlob:ContainerName"];
            if (string.IsNullOrWhiteSpace(containerName))
                containerName = "images";

            var extension = Path.GetExtension(videoFile.FileName);
            if (string.IsNullOrWhiteSpace(extension))
                extension = ".mp4";

            var blobPath = $"{blobFolder.Trim('/')}/{Guid.NewGuid():N}{extension}";

            var containerClient = new BlobContainerClient(connectionString, containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            var blobClient = containerClient.GetBlobClient(blobPath);
            await using var inputStream = videoFile.OpenReadStream();

            await blobClient.UploadAsync(inputStream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = string.IsNullOrWhiteSpace(videoFile.ContentType) ? "application/octet-stream" : videoFile.ContentType
                }
            });

            return blobClient.Uri.ToString();
        }
    }

}
