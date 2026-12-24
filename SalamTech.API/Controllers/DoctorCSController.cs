
using Helper;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SalamTech.BLL;
using SalamTech.BLL.Interfaces;
using SalamTech.DTO;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
namespace SalamTech.API.Controllers
{
    //[Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DoctorCSController : BaseController
    {
        public readonly IDoctorBLL _doctorBLL;
        public readonly IDoctorWebhookService _doctorWebhookService;
        private readonly IConfiguration _configuration;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="doctorBLL"></param>
        /// <param name="doctorWebhookService"></param>
        public DoctorCSController(IDoctorBLL doctorBLL, IDoctorWebhookService doctorWebhookService, IConfiguration configuration)
        {

            _doctorBLL = doctorBLL;
            _doctorWebhookService = doctorWebhookService;
            _configuration = configuration;
   
             
        }

        /// <summary>
        /// Gender 1 for Male 2 Female , upload image with maximum size 5MB with extensions(jpg,png,jpeg)
        /// </summary>
        /// <param name="profileByCSDto"></param>
        /// <param name="profileImage"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<DoctorProfileStatusDto>> CreateProfile([FromForm] createProfileByCSDto profileByCSDto, IFormFile profileImage)
        {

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

                    var response = await _doctorBLL.CreateProfile(profileByCSDto, profileByCSDto.UserId, imageUrl,true);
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



        /// <param name="updateDoctorProfileDto"></param>.
        /// <param name="profileImage"></param>.
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<DoctorProfileStatusDto>> UpdateDoctorCSProfile([FromForm] UpdateDoctorCSProfileDto updateDoctorProfileDto, IFormFile profileImage)
        {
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

            var response = await _doctorBLL.UpdateDoctorCSProfile(updateDoctorProfileDto, dbPath);
            if (response != null)
            {
                if (response.Success)
                {
                    // Sync to Zoho in the background: a doctor not in the CRM yet (no ZohoId) is pushed
                    // like a new doctor, otherwise updated. Errors are logged and never fail this request.
                    if (response.Data?.Id > 0)
                    {
                        _ = _doctorWebhookService.OnDoctorProfileUpdatedAsync(response.Data.Id);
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="createDoctorCertificateByCSDto"></param>
        /// <param name="certificateImage"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)] // 100 MB
        [RequestSizeLimit(104857600)]
        public async Task<ActionResult<GetDoctorCertificateDto>> CreateDoctorCertificate([FromForm] CreateDoctorCertificateByCSDto createDoctorCertificateByCSDto, IFormFile certificateImage)
        {
            setCulture(Request.Path.ToUriComponent());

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


                    var response = await _doctorBLL.CreateDoctorCertificateCS(createDoctorCertificateByCSDto,  imageUrl, createDoctorCertificateByCSDto.DoctorID);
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
                             });
                }
            }
            else
            {
                var response = await _doctorBLL.CreateDoctorCertificateCS(createDoctorCertificateByCSDto, null, createDoctorCertificateByCSDto.DoctorID);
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
        /// <summary>
        /// Upload Required Legal documents (lookUp/GetLegalDocument) image  with maximum size 5MB with extensions(jpg,png,jpeg)
        /// </summary>
        /// <param name="createDoctorDocumentByCSDto"></param>
        /// <param name="document"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorDocumentDto>> CreateDoctorDocuments([FromForm] CreateDoctorDocumentByCSDto createDoctorDocumentByCSDto, IFormFile document)
        {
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


                    var response = await _doctorBLL.CreateDoctorDocument(createDoctorDocumentByCSDto, createDoctorDocumentByCSDto.UserId, imageUrl,true);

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

                                Message = ErrorMessage.UploadDocumentImage,
                                MessageCode = StatusCodes.Status406NotAcceptable,
                                Sucess = false
                            });
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorCertificateDto>>> GetDoctorCertificate(int DoctorID)
        {


            var response = await _doctorBLL.GetDoctorCertificateByDoctorID(DoctorID);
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
        /// Get doctor document By userid
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorDocumentDto>>> GetDoctorDocuments(int DoctorID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _doctorBLL.GetAllDoctorDocumentByDoctorID(DoctorID, lang, true);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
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
    }
}
