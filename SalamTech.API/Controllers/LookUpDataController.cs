using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Helper;
using Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using Org.BouncyCastle.Ocsp;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.DTO;
using SalamTech.DTO.AppVersion;
using SalamTech.DTO.Blog;
using SalamTech.DTO.Day;
using SalamTech.DTO.DoctorExcel;
using SalamTech.DTO.DurationMedicalExamination;
using SalamTech.DTO.Fawry;
using SalamTech.DTO.ImportHealthEntity;
using SalamTech.DTO.LegalDocumentType;
using SalamTech.DTO.MailRequest;
using SalamTech.DTO.MedicalExaminationType;
using SalamTech.DTO.Occupation;
using SalamTech.DTO.Offers;
using SalamTech.DTO.QandA;
using SalamTech.DTO.SalamtakGate;
using SalamTech.DTO.Status;
using SalamTech.DTO.V_test;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [AllowAnonymous]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class LookUpController : BaseController
    {
        public readonly ILookUpBLL _lookUpBLL;
        public readonly IDoctorBLL _doctorBLL;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public LookUpController(ILookUpBLL lookUpBLL, IDoctorBLL doctorBLL, IWebHostEnvironment env, IConfiguration configuration)
        {
            _lookUpBLL = lookUpBLL;
            _doctorBLL = doctorBLL;
            _env = env;
            _configuration = configuration;
        }

      

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetDaysDto>> GetDays()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _lookUpBLL.GetDays(lang);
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
        public async Task<ActionResult<FawrySettingsDTO>> GetDoctor_Fawry_Setting()
        {
            //var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _lookUpBLL.GetDoctor_Fawry_Setting();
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
        public async Task<ActionResult<FawrySettingsDTO>> GetPatient_Fawry_Setting()
        {
            //var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _lookUpBLL.GetPatient_Fawry_Setting();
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
        public async Task<ActionResult<GetCountryDto>> GetCountries()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _lookUpBLL.GetCountries(lang);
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

        /// </summary>
        //[Route("[action]")]
        //[HttpGet]
        //public async Task<ActionResult<ServiceEmailDto>> StartMeeting(int AppointmentID)
        //{
        //    var response = await _lookUpBLL.StartMeeting(AppointmentID);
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
        //        return BadRequest(
        //          new BaseResponse()
        //          {

        //              MessageCode = StatusCodes.Status204NoContent,
        //          });
        //    }

        //}


        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<Object>> StartAudioMeeting(int AppointmentID)
        {
            var response = await _lookUpBLL.StartAudioMeeting(AppointmentID);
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
        /// <summary>
        /// UpdateServiceEmailById
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>

        //[Route("[action]")]
        //[HttpPost]
        //public async Task<ActionResult<ServiceEmailDto>> GetMeetingInfo(int AppointmentID)
        //{


        //    var response = await _lookUpBLL.GetMeetingInfo(AppointmentID);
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

        //[Route("[action]")]
        //[HttpPost]
        //public async Task<ActionResult<ServiceEmailDto>> UpdateMeeting(int AppointmentID)
        //{


        //    var response = await _lookUpBLL.UpdateMeeting(AppointmentID);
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
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetLegalDocumentTypeDto>> GetLegalDocument()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _lookUpBLL.GetLegalDocument(lang);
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

        /// <summary>
        /// Get Medical Examination Duration 
        /// </summary>
        [Route("[action]")]

        [HttpGet]
        public async Task<ActionResult<GetDurationMedicalExaminationDto>> GetDurationMedicalExamination()
        {

            var response = await _lookUpBLL.GetDurationMedicalExamination();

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
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        /// 
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetOccupationDto>> GetOccupation()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var occupationListDto = await _lookUpBLL.GetOccupation(lang);
            if (occupationListDto != null)
            {

                return Ok(occupationListDto);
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
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        /// 
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetStatusDto>> GetStatus()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var StatusListDto = await _lookUpBLL.GetStatus(lang);
            if (StatusListDto != null)
            {

                return Ok(StatusListDto);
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
        public async Task<ActionResult<GetAppVersion>> GetAppVersion()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var appversion = await _lookUpBLL.GetAppversion(lang);
            if (appversion != null)
            {

                return Ok(appversion);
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
        public async Task<ActionResult<string>> GetAgoraAppID()
        {
            //var lang = Request.Path.ToUriComponent().Split('/')[2];

            var appversion = await _lookUpBLL.GetAgoraAppID();
            if (appversion != null)
            {

                return Ok(appversion);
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
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        /// 
        [Route("[action]")]
        [HttpGet]

        public async Task<ActionResult<GetMedicalExaminationTypeDto>> GetMedicalExaminationType()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var MedicalExminationTypes = await _lookUpBLL.GetMedicalExaminationType(lang);
            if (MedicalExminationTypes != null)
            {

                return Ok(MedicalExminationTypes);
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
        public async Task<ActionResult<GetSurveyDto>> CreateSurvey([FromBody] CreateSurvey createSurvey)
        {


            var survey = await _lookUpBLL.CreateSurvey(createSurvey);
            if (survey != null)
            {
                if (survey.Success)
                {
                    return Ok(survey);
                }
                else
                {
                    return BadRequest(survey);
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
        public async Task<ActionResult<GetHighlightDto>> CreateDoctorSpotLight([FromForm] CreateHighlightDto createHighlightDto, IFormFile image)
        {

            if (image != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(image.FileName, image.Length);
                if (imageValidation == null)
                {
                    var imageResize = reSizeImage.ResizeImage(Image.Load(image.OpenReadStream()), 700, 700);
                    var dbPath = await UploadImageToBlobAsync(imageResize, "Images/Highlights");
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

                    var response = await _lookUpBLL.CreateDoctorHeiglight(createHighlightDto, dbPath);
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

        public async Task<ActionResult<GetHighlightDto>> GetDoctorSpotLight()
        {
            var response = await _lookUpBLL.GetDoctorSpotLight();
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

        //[Route("[action]")]
        //[HttpGet]
        //public async Task<ActionResult<Offer_CategoriesDTO>> GetOfferByParentID(int? getOffer_Categories)
        //{

        //    var response = await _lookUpBLL.GetOfferByParentID(getOffer_Categories??0);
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
        //        return BadRequest(
        //          new BaseResponse()
        //          {

        //              MessageCode = StatusCodes.Status204NoContent,
        //          });
        //    }

        //}


        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<Offer_CategoriesMainDTO>> GetOfferMainCategory()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = Convert.ToInt32(GetUserIdFromToken());
            var response = await _lookUpBLL.GetOfferMainCategory(lang);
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
        public async Task<ActionResult<Offer_CategoriesSubDTO>> GetOfferSubCategoryL1(int ParentID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _lookUpBLL.GetOfferSubCategory(ParentID, lang);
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
        public async Task<ActionResult<Offer_CategoriesSubDTO>> GetOfferSubCategoryL2(int ParentID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _lookUpBLL.GetOfferSubCategory(ParentID, lang);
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
        public async Task<ActionResult<Offer_CategoriesSubDTO>> GetOfferSubCategoryL3(int ParentID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _lookUpBLL.GetOfferSubCategory(ParentID, lang);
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
        [Authorize]
        public async Task<ActionResult<Offer_CategoriesMainDTO>> GetMainOfferByUserSpecID()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = Convert.ToInt32(GetUserIdFromToken());
            var response = await _lookUpBLL.GetMainOfferByUserSpecID(userId, lang);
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

        public async Task<ActionResult<Offer_CategoriesMainDTO>> GetMainOfferBySpecID(int SpecID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = Convert.ToInt32(GetUserIdFromToken());
            var response = await _lookUpBLL.GetMainOfferByUserSpecID(userId, lang);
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

        public async Task<ActionResult<GetHighlightDto>> GetDoctorHealthTopics()
        {
            var response = await _lookUpBLL.GetDoctorHealthTopics();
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

        public async Task<ActionResult<GetHighlightDto>> GetSpotLightAndHealthTopics()
        {
            var response = await _lookUpBLL.GetAllSpotLightAndHealthTopics();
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
        [NonAction]
        public void FawryPostJson(string uri, fawrypay_request postParameters)
        {
            string postData = JsonConvert.SerializeObject(postParameters);
            byte[] bytes = Encoding.UTF8.GetBytes(postData);
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
            httpWebRequest.Method = "GET";
            httpWebRequest.ContentLength = bytes.Length;
            httpWebRequest.ContentType = "text/json";
            using (WebResponse response = httpWebRequest.GetResponse())
            {
                using (Stream stream = response.GetResponseStream())
                {
                    stream.Write(bytes, 0, bytes.Count());
                }
            }
            //using (Stream requestStream = httpWebRequest.GetRequestStream())
            //{
            //    requestStream.Write(bytes, 0, bytes.Count());
            //}
            var httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            if (httpWebResponse.StatusCode != HttpStatusCode.OK)
            {
                string message = String.Format("GET failed. Received HTTP {0}", httpWebResponse.StatusCode);
                throw new ApplicationException(message);
            }



        }
        [NonAction]
        public string ComputeSha256Hash(string rawData)
        {
            // Create a SHA256   
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array  
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert byte array to a string   
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
        [Route("[action]")]
        [HttpPost]

        public async Task<ActionResult<GetDaysDto>> FawryTest()
        {
            var refNo = "1701868711683";

            var rowdata = "770000017793" + refNo + "39d89b6c-5599-4a88-9854-2148179bc23d";
            var signature = ComputeSha256Hash(rowdata);

            var f = new fawrypay_request
            {
                merchantCode = "770000017793",
                merchantRefNumber = refNo,

                signature = signature,

            };
            FawryPostJson("https://atfawry.fawrystaging.com/ECommerceWeb/Fawry/payments/status/v2", f);
            return null;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetHighlightDto>> UpdateSpotlight([FromForm] UpdateHighlightDto updateHighlightDto, IFormFile image)
        {


            var dbPath = string.Empty;
            if (image != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(image.FileName, image.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(image.OpenReadStream()), 700, 700);

                    dbPath = await UploadImageToBlobAsync(imageResize, "Images/Highlights");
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

            var response = await _lookUpBLL.UpdateHighlight(updateHighlightDto, dbPath);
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
        public async Task<ActionResult<ContactUsDto>> CreateContactUs([FromForm] CreateContactDto createContactDto)
        {


            var survey = await _lookUpBLL.CreateContact(createContactDto);
            if (survey != null)
            {
                if (survey.Success)
                {
                    return Ok(survey);
                }
                else
                {
                    return BadRequest(survey);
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
        public async Task<ActionResult<GetQandADto>> GetAllQandA()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _lookUpBLL.GetAllQandA(null, lang);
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


        [Authorize]
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetQandADto>> GetAllQandABySpecID()
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _lookUpBLL.GetAllQandABySpecID(Convert.ToInt32(userId), lang);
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
        public async Task<ActionResult<GetSalamtakGateDto>> GetSalamtakGate()
        {

            var response = await _lookUpBLL.GetSalamtakGate();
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
        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]

        [HttpGet]
        public async Task<ActionResult<V_testDto>> GetV_Test()
        {

            var response = await _lookUpBLL.GetV_Test();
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
        public async Task<ActionResult<GetDate>> GetDates()
        {
            var ClientDate = Request.Headers["Date"].ToString();
            var Date = DateTime.Now;
            var dates = new GetDate();
            dates.dateNow = Date.ToString();
            dates.ClientDate = ClientDate;

            var response = dates;
            return response;


        }


        [HttpGet("GetIdByTableAndName")]
        public async Task<IActionResult> GetIdByTableAndName(int tableType, string name)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            if (string.IsNullOrEmpty(name))
            {
                return BadRequest("Name is required.");
            }

            try
            {
                var tableEnum = (TableEnum)tableType;
                var id = await _lookUpBLL.GetIdByTableAndNameAsync(tableEnum, name, lang);

                if (id != 0)
                {
                    return Ok(id);
                }
                else
                {
                    return NotFound($"No record found in {tableEnum} with the name '{name}'.");
                }
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        [HttpGet("GetNameInOtherLanguage")]
        public async Task<ActionResult<GetNameDto>> GetNameInOtherLanguage(TableEnum tableType, string name)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _lookUpBLL.GetNameInOtherLanguageAsync(tableType, name, lang);
            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return NotFound("No matching record found.");
            }
        }

        [Route("[action]")]

        [HttpGet]
        public async Task<ActionResult<List<GetHomeServiceDto>>> GetHomeService()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _lookUpBLL.GetHomeService(lang);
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
        public async Task<ActionResult<GetBlogDto>> GetBlogs(SalamtakGateEnum salamtakGateEnum)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _lookUpBLL.GetBlogs(salamtakGateEnum, lang);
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
        /// <summary>
        /// Get blog by ID
        /// </summary>
        [HttpGet("blogs/{blogId}")]
        public async Task<ActionResult<GetBlogDto>> GetBlogById(int blogId)
        {
            var response = await _lookUpBLL.GetBlogById(blogId);

            if (response.Success)
            {
                if (response.Data != null)
                    return Ok(response);
                return NotFound(response);
            }

            return BadRequest(response);
        }


        [HttpPost("CreateSalamtakGateBlog")]
        public async Task<ActionResult<GetBlogDto>> CreateSalamtakGateBlog([FromForm] CreateBlog createBlog, IFormFile imageFile)
        {

            if (imageFile != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(imageFile.FileName, imageFile.Length);
                if (imageValidation == null)
                {
                    try
                    {
                        using var readStream = imageFile.OpenReadStream();
                        using var loadedImage = Image.Load(readStream);
                        var imageResize = reSizeImage.ResizeImage(loadedImage, 700, 700);

                        var dbPath = await UploadImageToBlobAsync(imageResize, "Images/Highlights");
                        if (string.IsNullOrWhiteSpace(dbPath))
                        {
                            return StatusCode(StatusCodes.Status500InternalServerError,
                                new BaseResponse()
                                {
                                    Message = "Failed to upload image to Azure Blob Storage",
                                    MessageCode = StatusCodes.Status500InternalServerError,
                                    Sucess = false
                                });
                        }

                        var response = await _lookUpBLL.CreateBlog(createBlog, dbPath);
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
                    catch (SixLabors.ImageSharp.ImageFormatException)
                    {
                        return BadRequest(
                             new BaseResponse()
                             {
                                 Message = "Invalid or corrupted image. Please upload a valid JPG/PNG/JPEG image.",
                                 MessageCode = StatusCodes.Status406NotAcceptable,
                                 Sucess = false
                             });
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new BaseResponse()
                            {
                                Message = "Error processing image: " + ex.Message,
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
            else
            {
                return BadRequest(
                 new BaseResponse()
                 {
                     Message = "image required",
                     MessageCode = StatusCodes.Status406NotAcceptable,
                     Sucess = false
                 });
            }

        }


        /// <summary>
        /// Update an existing blog
        /// </summary>
        [HttpPut("blogs/{id}")]
        public async Task<ActionResult<GetBlogDto>> UpdateBlog(int id, [FromForm] UpdateBlogDto updateBlog, IFormFile imageFile)
        {
            string imagePath = null;

            // Get the current blog to check for existing image
            var currentBlogResponse = await _lookUpBLL.GetBlogById(id);
            if (!currentBlogResponse.Success || currentBlogResponse.Data == null)
            {
                return NotFound(new BaseResponse()
                {
                    Message = "Blog not found",
                    MessageCode = StatusCodes.Status404NotFound,
                    Sucess = false
                });
            }

            var currentImagePath = currentBlogResponse.Data.image;

            if (imageFile != null)
            {
                ReSizeImage reSizeImage = new ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(imageFile.FileName, imageFile.Length);

                if (imageValidation != null)
                {
                    return BadRequest(new BaseResponse()
                    {
                        Message = imageValidation,
                        MessageCode = StatusCodes.Status406NotAcceptable,
                        Sucess = false
                    });
                }

                try
                {
                    var imageResize = reSizeImage.ResizeImage(Image.Load(imageFile.OpenReadStream()), 700, 700);
                    imagePath = await UploadImageToBlobAsync(imageResize, "Images/Highlights");
                    if (string.IsNullOrWhiteSpace(imagePath))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse()
                        {
                            Message = "Failed to upload image to Azure Blob Storage",
                            MessageCode = StatusCodes.Status500InternalServerError,
                            Sucess = false
                        });
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse()
                    {
                        Message = "Error processing image: " + ex.Message,
                        MessageCode = StatusCodes.Status500InternalServerError,
                        Sucess = false
                    });
                }
            }

            var response = await _lookUpBLL.UpdateBlog(id, updateBlog, imagePath);

            if (response.Success)
                return Ok(response);

            return BadRequest(response);
        }

        /// <summary>
        /// Delete a blog
        /// </summary>
        [HttpDelete("blogs/{blogId}")]
        public async Task<IActionResult> DeleteBlog(int blogId)
        {
            // Get the blog first to get the image path
            var blogResponse = await _lookUpBLL.GetBlogById(blogId);
            if (!blogResponse.Success || blogResponse.Data == null)
            {
                return NotFound(new BaseResponse()
                {
                    Message = "Blog not found",
                    MessageCode = StatusCodes.Status404NotFound,
                    Sucess = false
                });
            }

            var imagePath = blogResponse.Data.image;

            // Delete the blog
            var response = await _lookUpBLL.DeleteBlog(blogId);

            if (response.Success)
            {
                // If blog was deleted successfully, delete the associated image
                if (!string.IsNullOrEmpty(imagePath))
                {
                    var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imagePath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        try
                        {
                            System.IO.File.Delete(fullPath);
                        }
                        catch (Exception ex)
                        {
                            // Log the error but don't fail the operation
                            Console.WriteLine($"Error deleting blog image: {ex.Message}");
                        }
                    }
                }
                return NoContent();
            }

            return BadRequest(response);
        }

        /// <summary>
        /// Get section by ID
        /// </summary>
        [HttpGet("sections/{sectionId}")]
        public async Task<ActionResult<PostSectionDto>> GetPostSectionsById(int sectionId)
        {
            var response = await _lookUpBLL.GetPostSectionById(sectionId);

            if (response.Success)
            {
                if (response.Data != null)
                    return Ok(response);
                return NotFound(response);
            }

            return BadRequest(response);
        }

        /// <summary>
        /// Get all sections for a post
        /// </summary>
        [HttpGet("posts/{postId}/sections")]
        public async Task<ActionResult<List<PostSectionDto>>> GetPostSectionsByBlogId(int BlogId)
        {
            var response = await _lookUpBLL.GetPostSectionsByBlogId(BlogId);

            if (response.Success)
                return Ok(response);

            return BadRequest(response);
        }

        /// <summary>
        /// Create a new section
        /// </summary>
        [HttpPost("sections")]
        public async Task<ActionResult<PostSectionDto>> CreatePostSection(
       [FromForm] CreatePostSectionDto createPostSection,
       IFormFile imageFile)
        {
            string imagePath = null;

            if (imageFile != null)
            {
                var reSizeImage = new ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(imageFile.FileName, imageFile.Length);

                if (imageValidation != null)
                {
                    return BadRequest(new BaseResponse()
                    {
                        Message = imageValidation,
                        MessageCode = StatusCodes.Status406NotAcceptable,
                        Sucess = false
                    });
                }

                try
                {
                    var imageResize = reSizeImage.ResizeImage(Image.Load(imageFile.OpenReadStream()), 700, 700);
                    imagePath = await UploadImageToBlobAsync(imageResize, "Images/PostSections");
                    if (string.IsNullOrWhiteSpace(imagePath))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse()
                        {
                            Message = "Failed to upload image to Azure Blob Storage",
                            MessageCode = StatusCodes.Status500InternalServerError,
                            Sucess = false
                        });
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse()
                    {
                        Message = "Error processing image: " + ex.Message,
                        MessageCode = StatusCodes.Status500InternalServerError,
                        Sucess = false
                    });
                }
            }

            var response = await _lookUpBLL.CreatePostSection(createPostSection, imagePath);

            if (response.Success)
                return CreatedAtAction(nameof(GetPostSectionsById), new { culture = Request.RouteValues["culture"], sectionId = response.Data.Id }, response);

            return BadRequest(response);
        }

        [HttpPut("sections/{sectionId}")]
        public async Task<ActionResult<PostSectionDto>> UpdatePostSection(
            int sectionId,
               [FromForm] UpdatePostSectionDto updatePostSection,
                    IFormFile imageFile)
        {
                    string imagePath = null;
                    string oldImagePath = null;

            // Get current section to check for existing image
            var currentSectionResponse = await _lookUpBLL.GetPostSectionById(sectionId);
            if (currentSectionResponse.Success && currentSectionResponse.Data != null)
            {
                oldImagePath = currentSectionResponse.Data.ImageUrl;
            }

            if (imageFile != null)
            {
                var reSizeImage = new ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(imageFile.FileName, imageFile.Length);

                if (imageValidation != null)
                {
                    return BadRequest(new BaseResponse()
                    {
                        Message = imageValidation,
                        MessageCode = StatusCodes.Status406NotAcceptable,
                        Sucess = false
                    });
                }

                try
                {
                    var imageResize = reSizeImage.ResizeImage(Image.Load(imageFile.OpenReadStream()), 700, 700);
                    imagePath = await UploadImageToBlobAsync(imageResize, "Images/PostSections");
                    if (string.IsNullOrWhiteSpace(imagePath))
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse()
                        {
                            Message = "Failed to upload image to Azure Blob Storage",
                            MessageCode = StatusCodes.Status500InternalServerError,
                            Sucess = false
                        });
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse()
                    {
                        Message = "Error processing image: " + ex.Message,
                        MessageCode = StatusCodes.Status500InternalServerError,
                        Sucess = false
                    });
                }
            }

            var response = await _lookUpBLL.UpdatePostSection(sectionId, updatePostSection, imagePath);

            if (response.Success)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpDelete("sections/{sectionId}")]
        public async Task<IActionResult> DeletePostSection(int sectionId)
        {
            // Get the section first to get the image path
            var sectionResponse = await _lookUpBLL.GetPostSectionById(sectionId);
            if (!sectionResponse.Success || sectionResponse.Data == null)
            {
                return NotFound(new BaseResponse()
                {
                    Message = "Section not found",
                    MessageCode = StatusCodes.Status404NotFound,
                    Sucess = false
                });
            }

            var imagePath = sectionResponse.Data.ImageUrl;

            // Delete the section
            var response = await _lookUpBLL.DeletePostSection(sectionId);

            if (response.Success)
            {
                // If section was deleted successfully, delete the associated image
                if (!string.IsNullOrEmpty(imagePath))
                {
                    var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imagePath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        try
                        {
                            System.IO.File.Delete(fullPath);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error deleting section image: {ex.Message}");
                        }
                    }
                }
                return NoContent();
            }

            return BadRequest(response);
        }

        [HttpPut("UpdateQandAIsNoShowByUser")]
        public async Task<IActionResult> UpdateQandAIsNoShowByUser()
        {
            var userId = GetUserIdFromToken();
            if (string.IsNullOrWhiteSpace(userId) || !int.TryParse(userId, out var userIdValue))
            {
                return Unauthorized(new BaseResponse
                {
                    MessageCode = StatusCodes.Status401Unauthorized,
                    Sucess = false
                });
            }

            var response = await _lookUpBLL.UpdateQandAIsNoShowByUser(userIdValue);
            if (!response.Success)
            {
                return StatusCode(response.MessageCode > 0 ? response.MessageCode : 500, new { response.Message });
            }
            return Ok(response);
        }



        [Route("[action]")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<ImportCountriesResultDto>>> ImportCountriesFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new BaseResponse()
                {
                    Message = "Please provide a valid Excel file",
                    MessageCode = StatusCodes.Status400BadRequest,
                });
            }

            // Validate file extension
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (fileExtension != ".xlsx" && fileExtension != ".xls")
            {
                return BadRequest(new BaseResponse()
                {
                    Message = "Please provide an Excel file (.xlsx or .xls)",
                    MessageCode = StatusCodes.Status400BadRequest,
                });
            }

            try
            {
                using (var stream = file.OpenReadStream())
                {
                    var response = await _lookUpBLL.ImportCountriesFromExcelAsync(stream);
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
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse()
                {
                    Message = $"Error processing file: {ex.Message}",
                    MessageCode = StatusCodes.Status500InternalServerError,
                });
            }
        }

        /// <summary>
        /// Import health entity doctors data from Excel sheet
        /// Excel should contain columns: NationalId, HealthEntityNameAr, CityName, AreaName, Address, BlockNo, FloorNo, ApartmentNo, Street, 
        /// Mobile Phone (1), Mobile Phone (2), Mobile Phone (3), Mobile Phone (4), Mobile Phone (5), Day, StartTime, EndTime, In-clinic bookigFee
        /// </summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<ImportHealthEntityResultDto>> ImportHealthEntityDoctorsFromExcel(IFormFile file)
        {
            var result = new ImportHealthEntityResultDto();

            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new BaseResponse
                    {
                        Sucess = false,
                        Message = "No file uploaded",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                // Set EPPlus license context
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        var rowCount = worksheet.Dimension?.Rows ?? 0;

                        if (rowCount <= 1)
                        {
                            return BadRequest(new BaseResponse
                            {
                                Sucess = false,
                                Message = "Excel file is empty or has no data rows",
                                MessageCode = StatusCodes.Status400BadRequest
                            });
                        }

                        result.TotalRecords = rowCount - 1;

                        for (int row = 2; row <= rowCount; row++)
                        {
                            try
                            {
                                var nationalId = worksheet.Cells[row, 1].Value?.ToString()?.Trim();
                                var healthEntityNameAr = worksheet.Cells[row, 2].Value?.ToString()?.Trim();

                                var blockNo = worksheet.Cells[row, 3].Value?.ToString()?.Trim();
                                var street = worksheet.Cells[row, 4].Value?.ToString()?.Trim();
                                var floorNo = worksheet.Cells[row, 5].Value?.ToString()?.Trim();
                                var apartmentNo = worksheet.Cells[row, 6].Value?.ToString()?.Trim();
                                
                                var areaName = worksheet.Cells[row, 7].Value?.ToString()?.Trim();
                                var cityName = worksheet.Cells[row, 8].Value?.ToString()?.Trim();
                                var address = worksheet.Cells[row, 9].Value?.ToString()?.Trim();
                                var mobilePhone1 = worksheet.Cells[row, 10].Value?.ToString()?.Trim();
                                var mobilePhone2 = worksheet.Cells[row, 11].Value?.ToString()?.Trim();
                                var mobilePhone3 = worksheet.Cells[row, 12].Value?.ToString()?.Trim();
                                var mobilePhone4 = worksheet.Cells[row, 13].Value?.ToString()?.Trim();
                                var mobilePhone5 = worksheet.Cells[row, 14].Value?.ToString()?.Trim();
                                var days = worksheet.Cells[row, 15].Value?.ToString()?.Trim();
                                var startTimes = worksheet.Cells[row, 16].Value?.ToString()?.Trim();
                                var endTimes = worksheet.Cells[row, 17].Value?.ToString()?.Trim();
                                var bookingFees = worksheet.Cells[row, 18].Value?.ToString()?.Trim();

                                // Validate required fields
                                if (string.IsNullOrWhiteSpace(nationalId) || string.IsNullOrWhiteSpace(healthEntityNameAr))
                                {
                                    result.ErrorMessages.Add($"Row {row}: Missing NationalId or HealthEntityNameAr");
                                    result.ErrorCount++;
                                    continue;
                                }

                                // Process the row using the BLL
                                var response = await _lookUpBLL.ImportHealthEntityDoctorData(
                                    nationalId,
                                    healthEntityNameAr,
                                    cityName,
                                    areaName,
                                    address,
                                    blockNo,
                                    floorNo,
                                    apartmentNo,
                                    street,
                                    new List<string> { mobilePhone1, mobilePhone2, mobilePhone3, mobilePhone4, mobilePhone5 }
                                        .Where(p => !string.IsNullOrWhiteSpace(p)).ToList(),
                                    days,
                                    startTimes,
                                    endTimes,
                                    bookingFees
                                );

                                if (response.Success)
                                {
                                    result.SuccessCount++;
                                }
                                else
                                {
                                    result.ErrorMessages.Add($"Row {row}: {response.Message}");
                                    result.ErrorCount++;
                                }
                            }
                            catch (Exception ex)
                            {
                                result.ErrorMessages.Add($"Row {row}: {ex.Message}");
                                result.ErrorCount++;
                            }
                        }
                    }
                }

                return Ok(new BaseResponse
                {
                    Sucess = true,
                    Data = result,
                    Message = $"Import completed. Success: {result.SuccessCount}, Errors: {result.ErrorCount}",
                    MessageCode = StatusCodes.Status200OK
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                {
                    Sucess = false,
                    Message = $"Error processing Excel file: {ex.Message}",
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Read doctor Excel sheet rows using predefined Arabic column headers.
        /// </summary>
        [Route("[action]")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<DoctorExcelReadResultDto>>> ReadDoctorSheetColumns(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new Response<DoctorExcelReadResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status400BadRequest,
                    Message = "Please provide a valid Excel file"
                });
            }

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (fileExtension != ".xlsx" && fileExtension != ".xls")
            {
                return BadRequest(new Response<DoctorExcelReadResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status400BadRequest,
                    Message = "Please provide an Excel file (.xlsx or .xls)"
                });
            }

            var expectedHeaders = new List<string>
            {
                "Id",
                "FullName",
                "FullNameAr",
                "UserId",
                "StatusId",
                "CertificateId",
                "CertificateUrl",
                "CertificateCount",
           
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

                        if (worksheet == null || rowCount <= 0)
                        {
                            return BadRequest(new Response<DoctorExcelReadResultDto>
                            {
                                Success = false,
                                MessageCode = StatusCodes.Status400BadRequest,
                                Message = "Excel file is empty or invalid"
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
                            return BadRequest(new Response<DoctorExcelReadResultDto>
                            {
                                Success = false,
                                MessageCode = StatusCodes.Status400BadRequest,
                                Message = "Excel headers do not match the required doctor template",
                                Data = new DoctorExcelReadResultDto
                                {
                                    ExpectedHeaders = expectedHeaders,
                                    FoundHeaders = foundHeaders,
                                    Errors = mismatchedColumns
                                }
                            });
                        }

                        var result = new DoctorExcelReadResultDto
                        {
                            ExpectedHeaders = expectedHeaders,
                            FoundHeaders = foundHeaders,
                            TotalRows = Math.Max(0, rowCount - 1),
                            Rows = new List<DoctorExcelRowDto>(),
                            Errors = new List<string>()
                        };

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var rowData = new Dictionary<string, string>();
                            var isEmptyRow = true;

                            for (int col = 1; col <= expectedHeaders.Count; col++)
                            {
                                var cellValue = worksheet.Cells[row, col].Text?.Trim() ?? string.Empty;
                                if (!string.IsNullOrWhiteSpace(cellValue))
                                {
                                    isEmptyRow = false;
                                }

                                rowData[expectedHeaders[col - 1]] = cellValue;
                            }

                            if (isEmptyRow)
                            {
                                continue;
                            }

                            var rowResult = new DoctorExcelRowDto
                            {
                                RowNumber = row,
                                Columns = rowData,
                                IsDoctorMatched = false,
                                MatchMessage = string.Empty
                            };

                        
                            // var syndicateId = rowData.GetValueOrDefault("رقم المحمول")?.Trim();
                            var titleStr = rowData.GetValueOrDefault("CertificateId")?.Trim();
                            var description = rowData.GetValueOrDefault("CertificateUrl")?.Trim();

                            // محاولة تحويل النص إلى رقم، وإذا فشل التحويل (أو كانت الخانة فارغة) سيأخذ القيمة الافتراضية 0
                            int.TryParse(titleStr, out int titleId);

                            var updateResponse = await _lookUpBLL.UpdateDoctorByNationalId(new UpdateDoctorByNationalIdDto
                            {
                                NationalId = description,
                                Title = titleId // الآن أصبح int ومتوافق تماماً مع الـ DTO
                            });
                            if (updateResponse.Success)
                            {
                                rowResult.IsDoctorMatched = true;
                                rowResult.MatchMessage = "Doctor updated successfully";
                            }
                            else
                            {
                                rowResult.MatchMessage = updateResponse.Message ?? "Doctor update failed";
                                result.Errors.Add($"Row {row} - NationalId: {titleStr} - {rowResult.MatchMessage}");
                            }

                            result.Rows.Add(rowResult);
                        }

                        result.ReadRows = result.Rows.Count;

                        return Ok(new Response<DoctorExcelReadResultDto>
                        {
                            Success = !result.Errors.Any(),
                            MessageCode = StatusCodes.Status200OK,
                            Message = result.Errors.Any()
                                ? "Excel read completed with validation/update errors"
                                : "Excel sheet read and doctors updated successfully",
                            Data = result
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<DoctorExcelReadResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error processing Excel file: {ex.Message}"
                });
            }
        }
        [Route("[action]")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<DoctorExcelReadResultDto>>> DoctorBio(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new Response<DoctorExcelReadResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status400BadRequest,
                    Message = "Please provide a valid Excel file"
                });
            }

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (fileExtension != ".xlsx" && fileExtension != ".xls")
            {
                return BadRequest(new Response<DoctorExcelReadResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status400BadRequest,
                    Message = "Please provide an Excel file (.xlsx or .xls)"
                });
            }

            var expectedHeaders = new List<string>
            {
                "NationalId",
                "Bio"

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

                        if (worksheet == null || rowCount <= 0)
                        {
                            return BadRequest(new Response<DoctorExcelReadResultDto>
                            {
                                Success = false,
                                MessageCode = StatusCodes.Status400BadRequest,
                                Message = "Excel file is empty or invalid"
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
                            return BadRequest(new Response<DoctorExcelReadResultDto>
                            {
                                Success = false,
                                MessageCode = StatusCodes.Status400BadRequest,
                                Message = "Excel headers do not match the required doctor template",
                                Data = new DoctorExcelReadResultDto
                                {
                                    ExpectedHeaders = expectedHeaders,
                                    FoundHeaders = foundHeaders,
                                    Errors = mismatchedColumns
                                }
                            });
                        }

                        var result = new DoctorExcelReadResultDto
                        {
                            ExpectedHeaders = expectedHeaders,
                            FoundHeaders = foundHeaders,
                            TotalRows = Math.Max(0, rowCount - 1),
                            Rows = new List<DoctorExcelRowDto>(),
                            Errors = new List<string>()
                        };

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var rowData = new Dictionary<string, string>();
                            var isEmptyRow = true;

                            for (int col = 1; col <= expectedHeaders.Count; col++)
                            {
                                var cellValue = worksheet.Cells[row, col].Text?.Trim() ?? string.Empty;
                                if (!string.IsNullOrWhiteSpace(cellValue))
                                {
                                    isEmptyRow = false;
                                }

                                rowData[expectedHeaders[col - 1]] = cellValue;
                            }

                            if (isEmptyRow)
                            {
                                continue;
                            }

                            var rowResult = new DoctorExcelRowDto
                            {
                                RowNumber = row,
                                Columns = rowData,
                                IsDoctorMatched = false,
                                MatchMessage = string.Empty
                            };

                            var nationalId = rowData.GetValueOrDefault("NationalId")?.Trim();
                            if (string.IsNullOrWhiteSpace(nationalId))
                            {
                                rowResult.MatchMessage = "Missing NationalId (National Id #)";
                                result.Errors.Add($"Row {row}: {rowResult.MatchMessage}");
                                result.Rows.Add(rowResult);
                                continue;
                            }

                          

                         

                            var updateResponse = await _lookUpBLL.UpdateDoctorByNationalId2(new UpdateDoctorByNationalIdDto
                            {
                                NationalId = nationalId,
                                DoctorInfoAr = rowData.GetValueOrDefault("Bio")?.Trim(),
                            });
                            if (updateResponse.Success)
                            {
                                rowResult.IsDoctorMatched = true;
                                rowResult.MatchMessage = "Doctor updated successfully";
                            }
                            else
                            {
                                rowResult.MatchMessage = updateResponse.Message ?? "Doctor update failed";
                                result.Errors.Add($"Row {row} - NationalId: {nationalId} - {rowResult.MatchMessage}");
                            }

                            result.Rows.Add(rowResult);
                        }

                        result.ReadRows = result.Rows.Count;

                        return Ok(new Response<DoctorExcelReadResultDto>
                        {
                            Success = !result.Errors.Any(),
                            MessageCode = StatusCodes.Status200OK,
                            Message = result.Errors.Any()
                                ? "Excel read completed with validation/update errors"
                                : "Excel sheet read and doctors updated successfully",
                            Data = result
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<DoctorExcelReadResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error processing Excel file: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Update health entity names from Excel sheet by doctor phone.
        /// Required headers: DoctorPhone, HealthEntityName_EN, HealthEntityName_AR.
        /// Doctors with more than one health entity are skipped; their phones are returned in SkippedPhones.
        /// </summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<IResponse<UpdateHealthEntityNamesFromExcelResultDto>>> UpdateHealthEntityNamesFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new Response<UpdateHealthEntityNamesFromExcelResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status400BadRequest,
                    Message = "Please provide a valid Excel file"
                });
            }

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (fileExtension != ".xlsx" && fileExtension != ".xls")
            {
                return BadRequest(new Response<UpdateHealthEntityNamesFromExcelResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status400BadRequest,
                    Message = "Please provide an Excel file (.xlsx or .xls)"
                });
            }

            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    stream.Position = 0;
                    var response = await _lookUpBLL.UpdateHealthEntityNamesFromExcelAsync(stream);

                    if (response.Success)
                    {
                        return Ok(response);
                    }

                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<UpdateHealthEntityNamesFromExcelResultDto>
                {
                    Success = false,
                    MessageCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error processing Excel file: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Import areas from Excel. Required columns: AreaAr, CityAr, AreaEn, CityEn.
        /// Matches City by CityEn (English name) and creates new Area with AreaEn=Name, AreaAr=NameAr.
        /// </summary>
        [HttpPost("import-areas-from-excel")]
        public async Task<ActionResult<IResponse<ImportAreasFromExcelResultDto>>> ImportAreasFromExcel(IFormFile file, [FromQuery] int countryId = 1)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new Response<ImportAreasFromExcelResultDto>
                {
                    Success = false, MessageCode = 400, Message = "Please provide a valid Excel file"
                });

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext != ".xlsx" && ext != ".xls")
                return BadRequest(new Response<ImportAreasFromExcelResultDto>
                {
                    Success = false, MessageCode = 400, Message = "File must be .xlsx or .xls"
                });

            try
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0;
                var response = await _lookUpBLL.ImportAreasFromExcelAsync(stream, countryId);
                return response.Success ? Ok(response) : BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Response<ImportAreasFromExcelResultDto>
                {
                    Success = false, MessageCode = 500, Message = ex.Message
                });
            }
        }

        [HttpPost("update-specialist-names-from-excel")]
        public async Task<ActionResult<IResponse<UpdateSpecialistNamesFromExcelResultDto>>> UpdateSpecialistNamesFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new Response<UpdateSpecialistNamesFromExcelResultDto>
                {
                    Success = false, MessageCode = 400, Message = "Please provide a valid Excel file"
                });

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext != ".xlsx" && ext != ".xls")
                return BadRequest(new Response<UpdateSpecialistNamesFromExcelResultDto>
                {
                    Success = false, MessageCode = 400, Message = "File must be .xlsx or .xls"
                });

            try
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0;
                var response = await _lookUpBLL.UpdateSpecialistNamesFromExcelAsync(stream);
                return response.Success ? Ok(response) : BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Response<UpdateSpecialistNamesFromExcelResultDto>
                {
                    Success = false, MessageCode = 500, Message = ex.Message
                });
            }
        }

        private static string NormalizeExcelHeader(string header)
        {
            if (string.IsNullOrWhiteSpace(header))
            {
                return string.Empty;
            }

            return System.Text.RegularExpressions.Regex.Replace(header.Trim(), @"\s+", " ");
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

        public class fawrypay_request
        {
            public string merchantCode { get; set; }
            public string merchantRefNumber { get; set; }
            public string signature { get; set; }
        }
    }
}


