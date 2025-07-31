using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.AppVersion;
using SalamTech.DTO.Day;
using SalamTech.DTO.DurationMedicalExamination;
using SalamTech.DTO.LegalDocumentType;
using SalamTech.DTO.MedicalExaminationType;
using SalamTech.DTO.Occupation;
using SalamTech.DTO.Status;
using System;
using SixLabors.ImageSharp;
using Helper;
using Localization;
using System.IO;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using SalamTech.DTO.MailRequest;
using SalamTech.BLL.Enums;
using SalamTech.DTO.SalamtakGate;
using SalamTech.DTO.Offers;
using System.Security.Cryptography;
using System.Text;
using System.Net;
using Newtonsoft.Json;
using System.Linq;
using SalamTech.DTO.Fawry;
using SalamTech.DTO.QandA;
using SalamTech.DTO.V_test;

namespace SalamTech.API.Controllers
{
    [AllowAnonymous]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class LookUpController : BaseController
    {
        public readonly ILookUpBLL _lookUpBLL;
        public readonly IDoctorBLL _doctorBLL;

        public LookUpController(ILookUpBLL lookUpBLL, IDoctorBLL doctorBLL)
        {
            _lookUpBLL = lookUpBLL;
            _doctorBLL = doctorBLL;



        }
        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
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
        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>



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
        public async Task<ActionResult<GetHighlightDto>> CreateDoctorSpotLight([FromForm] CreateHighlightDto createHighlightDto, IFormFile? image)
        {

            if (image != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(image.FileName, image.Length);
                if (imageValidation == null)
                {
                    var imageResize = reSizeImage.ResizeImage(Image.Load(image.OpenReadStream()), 700, 700);
                    //   var folderName = Path.Combine("Images", "Highlights");
                    var folderName = Path.Combine("wwwroot", "Images\\Highlights");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(image.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/Images/Highlights/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);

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
        public async Task<ActionResult<GetHighlightDto>> UpdateSpotlight([FromForm] UpdateHighlightDto updateHighlightDto, IFormFile? image)
        {


            var dbPath = string.Empty;
            if (image != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(image.FileName, image.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(image.OpenReadStream()), 700, 700);


                    //  var folderName = Path.Combine("Images", "Highlights");
                    var folderName = Path.Combine("wwwroot", "Images\\Highlights");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(image.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    dbPath = Path.Combine("/Images/Highlights/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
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





        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetBlogDto>> CreateSalamtakGateBlog([FromForm] CreateBlog createBlog, IFormFile? imageFile)
        {

            if (imageFile != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(imageFile.FileName, imageFile.Length);
                if (imageValidation == null)
                {
                    var imageResize = reSizeImage.ResizeImage(Image.Load(imageFile.OpenReadStream()), 700, 700);
                    //    var folderName = Path.Combine("Images", "Highlights");
                    var folderName = Path.Combine("wwwroot", "Images\\Highlights");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(imageFile.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/Images/Highlights/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);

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



        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetQandADto>> GetAllQandA()
        {

            var response = await _lookUpBLL.GetAllQandA(null);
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
            var response = await _lookUpBLL.GetAllQandA(Convert.ToInt32(userId));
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
            catch (Exception ex)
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
        public async Task<ActionResult<GetDaysDto>> GetHomeService()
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

    }


    public class fawrypay_request
    {
        public string merchantCode { get; set; }
        public string merchantRefNumber { get; set; }
        public string signature { get; set; }
    }
}
