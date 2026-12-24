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
using SalamTech.DTO.HealthEntityDto;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace SalamTech.API.Controllers
{
   // [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DoctorClinicCSController : BaseController
    {
        public readonly IDoctorBLL _doctorBLL;
        private readonly IDoctorWebhookService _doctorWebhookService;
        private readonly IConfiguration _configuration;
        private readonly IZohoRegistrationService _zohoRegistrationService;
        private readonly ILogger<DoctorClinicCSController> _logger;

        public DoctorClinicCSController(IDoctorBLL doctorBLL, IDoctorWebhookService doctorWebhookService, IConfiguration configuration, IZohoRegistrationService zohoRegistrationService, ILogger<DoctorClinicCSController> logger)
        {

            _doctorBLL = doctorBLL;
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
        public async Task<ActionResult<GetDoctorClinicIdDto>> CreateDoctorClinicByCS([FromForm] CreateHealthEntityDoctorDto createHealthEntityDoctorDto, IFormFile clinicLogo, int userId, HealthEntityTypeEnum healthEntityTypeEnum=HealthEntityTypeEnum.PrivateClinic)
        {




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

                    var response = await _doctorBLL.CreateDoctorHealthEntity(createHealthEntityDoctorDto, userId, imageUrl, healthEntityTypeEnum,true);
                    if (response != null)
                    {
                        if (response.Success)
                        {
                            // Trigger webhook to sync health entity to Zoho (not for a repeated request: the first one already did)
                            if (response.Data?.ClinicId > 0 && !response.Data.AlreadyCreated)
                            {
                                // The clinic is already saved: a Zoho failure must not turn this into a 500 (retry → duplicate clinic).
                                try { await _doctorWebhookService.OnHealthEntityCreatedAsync(response.Data.ClinicId); }
                                catch (Exception ex) { _logger.LogError(ex, "Zoho Products sync failed for clinicId={Id}", response.Data.ClinicId); }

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

        /// <summary>
        /// Get doctor clinics 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorClinicDtoWithDetails>>> GetDoctorClinicsByCS(int DoctorID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorClinicsWithDetails(DoctorID, lang);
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
        /// <param name="createDoctorClinicWorkingSchedualDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateDoctorClinicSchedualByCS([FromBody] CreateDoctorClinicWorkingSchedualDto createDoctorClinicWorkingSchedualDto, int userId)
        {
            if (createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId != null && createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value != 0)
            {

            }
            else
            {
                createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId = (int)MedicalExaminationTypeEnumList.ClinicAppointment;
            }
            var response = await _doctorBLL.CreateDoctorClinicWorkingSchedual(createDoctorClinicWorkingSchedualDto, userId,true);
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
        public async Task<ActionResult<OperationStatues>> CreateDoctorClinicSchedualPolyClinicByCS([FromBody] CreateDoctorClinicWorkingSchedualPolyClinicDto createDoctorClinicWorkingSchedualDto, int userId)
        {
            
            var response = await _doctorBLL.CreateDoctorClinicWorkingSchedualPolyClinic(createDoctorClinicWorkingSchedualDto, userId, true);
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
        [HttpDelete]
        public async Task<ActionResult<List<GetHealthEntityGalleryDto>>> DeleteClinicGalleryCS([FromQuery] ClinicGalleryCSInputDto clinicGalleryInputDto)
        {
            setCulture(Request.Path.ToUriComponent());
           
            var response = await _doctorBLL.DeleteHealthEntityGallary(clinicGalleryInputDto.ClinicGalleryId, clinicGalleryInputDto.Doctor_UserID,true);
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

    }
}
