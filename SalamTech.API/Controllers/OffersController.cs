using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.CRM;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.Offers;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;
using SixLabors.ImageSharp;

namespace SalamTech.API.Controllers
{
    [AllowAnonymous]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class OffersController : BaseController
    {

        public readonly IOffersBLL _offersBLL;
        public readonly IDoctorBLL _doctorBLL;
        private readonly IConfiguration _configuration;

        public OffersController(IOffersBLL offersBLL, IDoctorBLL doctorBLL, IConfiguration configuration)
        {

            _offersBLL = offersBLL;
            _doctorBLL = doctorBLL;
            _configuration = configuration;



        }

        [Route("[action]")]

        [HttpGet]

        public async Task<ActionResult<ActiveOffersCountDTO>> GetActiveOffers()
        {
            //var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _offersBLL.GetActiveOffers(lang);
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

                      MessageCode = StatusCodes.Status204NoContent,
                  });
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetClinicSchedualByClinicId([FromQuery] ClinicInputDto clinicInputDto)
        {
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
        public async Task<ActionResult<ActiveOffersDTO>> GetActiveOffersDetails(int? OfferCategoryID)
        {
            //var userId = GetUserIdFromToken();
            int catID = 0;
           if (OfferCategoryID.HasValue) catID = OfferCategoryID.Value; 
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _offersBLL.GetActiveOffersDetails(lang,catID);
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

                      MessageCode = StatusCodes.Status204NoContent,
                  });
            }

        }


        [Route("[action]")]

        [HttpGet]
        public async Task<ActionResult<ActiveOffersDTO>> GetActiveOffersByOfferID(int OfferID)
        {
            //var userId = GetUserIdFromToken();
            
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _offersBLL.GetActiveOffersByOfferID(lang, OfferID);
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

                      MessageCode = StatusCodes.Status204NoContent,
                  });
            }

        }

        [Route("CreateActiveOffers_Totals")]
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateActiveOffers_Totals([FromForm] CreateActiveOffers_TotalsDto dto, IFormFile imageFile)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                string imagePath = null;

                if (imageFile != null)
                {
                    try
                    {
                        using (var image = Image.Load(imageFile.OpenReadStream()))
                        {
                            var reSizeImage = new Helper.ReSizeImage();
                            var imageValidation = reSizeImage.CheckImageSizeExtension(imageFile.FileName, imageFile.Length);
                            
                            if (imageValidation != null)
                            {
                                return BadRequest(new BaseResponse
                                {
                                    Message = imageValidation,
                                    MessageCode = StatusCodes.Status406NotAcceptable,
                                    Sucess = false
                                });
                            }

                            var imageResize = reSizeImage.ResizeImage(image, 700, 700);
                            imagePath = await UploadImageToBlobAsync(imageResize, "Offers/Totals");
                            if (string.IsNullOrWhiteSpace(imagePath))
                            {
                                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                                {
                                    Message = "Failed to upload image to Azure Blob Storage",
                                    MessageCode = StatusCodes.Status500InternalServerError,
                                    Sucess = false
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                        {
                            Message = "Error processing image: " + ex.Message,
                            MessageCode = 500
                        });
                    }
                }

                dto.Image = imagePath;
                var response = await _offersBLL.CreateActiveOffers_Totals(dto);
                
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
                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                {
                    Message = ex.Message,
                    MessageCode = 500
                });
            }
        }

        [Route("UpdateActiveOffers_Totals")]
        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdateActiveOffers_Totals([FromForm] UpdateActiveOffers_TotalsDto dto, IFormFile imageFile)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                string imagePath = null;

                if (imageFile != null)
                {
                    try
                    {
                        using (var image = Image.Load(imageFile.OpenReadStream()))
                        {
                            var reSizeImage = new Helper.ReSizeImage();
                            var imageValidation = reSizeImage.CheckImageSizeExtension(imageFile.FileName, imageFile.Length);
                            
                            if (imageValidation != null)
                            {
                                return BadRequest(new BaseResponse
                                {
                                    Message = imageValidation,
                                    MessageCode = StatusCodes.Status406NotAcceptable,
                                    Sucess = false
                                });
                            }

                            var imageResize = reSizeImage.ResizeImage(image, 700, 700);
                            imagePath = await UploadImageToBlobAsync(imageResize, "Offers/Totals");
                            if (string.IsNullOrWhiteSpace(imagePath))
                            {
                                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                                {
                                    Message = "Failed to upload image to Azure Blob Storage",
                                    MessageCode = StatusCodes.Status500InternalServerError,
                                    Sucess = false
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                        {
                            Message = "Error processing image: " + ex.Message,
                            MessageCode = 500
                        });
                    }

                    dto.Image = imagePath;
                }

                var response = await _offersBLL.UpdateActiveOffers_Totals(dto);
                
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
                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                {
                    Message = ex.Message,
                    MessageCode = 500
                });
            }
        }

        [Route("GetActiveOffers_TotalsById/{id}")]
        [HttpGet]
        public async Task<IActionResult> GetActiveOffers_TotalsById(int id)
        {
            try
            {
                var response = await _offersBLL.GetActiveOffers_TotalsById(id);
                
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return NotFound(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                {
                    Message = ex.Message,
                    MessageCode = 500
                });
            }
        }

        [Route("GetAllActiveOffers_Totals")]
        [HttpGet]
        public async Task<IActionResult> GetAllActiveOffers_Totals()
        {
            try
            {
                var response = await _offersBLL.GetAllActiveOffers_Totals();
                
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
                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                {
                    Message = ex.Message,
                    MessageCode = 500
                });
            }
        }

        [Route("DeleteActiveOffers_Totals/{id}")]
        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> DeleteActiveOffers_Totals(int id)
        {
            try
            {
                var response = await _offersBLL.DeleteActiveOffers_Totals(id);
                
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
                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                {
                    Message = ex.Message,
                    MessageCode = 500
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
