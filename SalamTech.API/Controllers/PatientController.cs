using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.Patient;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Helper;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using SixLabors.ImageSharp;
using Localization;
using SalamTech.DTO.Appointment;
using SalamTech.DTO.PatientAccount;
using SalamTech.DTO.QandA;
using System.Net.Http;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class PatientController : BaseController
    {
        public readonly IPatientBLL _patientBLL;
        public readonly ILookUpBLL _lookUpBLL;
        private readonly IConfiguration _configuration;
        public PatientController(IPatientBLL patientBLL, ILookUpBLL lookUpBLL, IConfiguration configuration)
        {

            _patientBLL = patientBLL;
            _lookUpBLL = lookUpBLL;
            _configuration = configuration;


        }




        /// <summary>
        /// Gender 1 for Male 2 Female 
        /// </summary>
        /// <param name="createPatientProfileDto"></param>
        /// <param name="profileImage"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]

        public async Task<ActionResult<PatientProfileStatusDto>> CreatePatientProfileFirstStep([FromForm] CreatePatientProfileDto createPatientProfileDto, IFormFile profileImage)
        {
            var userId = GetUserIdFromToken();

            if (profileImage != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);


                    var dbPath = await UploadImageToBlobAsync(imageResize, "Patient/Profile");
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

                    var response = await _patientBLL.CreatePatientProfileFirstStep(createPatientProfileDto, int.Parse(userId), dbPath);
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
                var response = await _patientBLL.CreatePatientProfileFirstStep(createPatientProfileDto, int.Parse(userId), null);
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
        /// </summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<PatientProfileStatusDto>> CreateAndUpdatePatientProfileSecondStep(CreateExtraInfoInPatientProfileDto createExtraInfo)
        {
            var userId = GetUserIdFromToken();
            var response = await _patientBLL.CreatePatientProfileSecondStep(createExtraInfo, int.Parse(userId));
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
        /// <param name="createPatientEmrDocumentDto"></param>
        /// <param name="document"></param>
        /// <returns></returns>
        /// 
        [AllowAnonymous]
        [Route("[action]")]
        [HttpPost]
        //public async Task<ActionResult<OperationStatues>> CreatePatientEmrAll([FromForm] CreatePatientEmrAllDTO createPatientEmrDocumentDto, List<IFormFile> files)
        //{
        //    //  return null;
        //    if(files==null || files.Count==0)
        //    {
        //        return BadRequest(
        //                        new BaseResponse()
        //                        {
        //                            Message = "No files Recieved",
        //                            MessageCode = StatusCodes.Status406NotAcceptable,
        //                            Sucess = false
        //                        });
        //    }
        //    ReSizeImage reSizeImage = new Helper.ReSizeImage();
        //    var folderName = Path.Combine("Images", "Patient\\Document");
        //    List<string> images = new List<string>();
        //    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);
        //    foreach (var document in files)
        //    {
        //        if (document != null)
        //        {


        //            var imageValidation = reSizeImage.CheckImageSizeExtension(document.FileName, document.Length);
        //            if (imageValidation == null)
        //            {

        //                var imageResize = reSizeImage.ResizeImage(Image.Load(document.OpenReadStream()), 700, 700);




        //                var fileName = ContentDispositionHeaderValue.Parse(document.ContentDisposition).FileName.Trim('"');
        //                fileName = Guid.NewGuid() + Path.GetExtension(fileName);
        //                var fullPath = Path.Combine(pathToSave, fileName);
        //                var dbPath = Path.Combine("/Images/Patient/Document/", fileName);
        //                using (var stream = new FileStream(fullPath, FileMode.Create))
        //                {
        //                    imageResize.SaveAsJpeg(stream);
        //                    //document.CopyTo(stream);
        //                    //doctorDocumentDto.DocumentUrl = dbPath;
        //                }

        //                images.Add(dbPath);



        //            }
        //            else
        //            {
        //                return BadRequest(
        //                         new BaseResponse()
        //                         {
        //                             Message = imageValidation,
        //                             MessageCode = StatusCodes.Status406NotAcceptable,
        //                             Sucess = false
        //                         });
        //            }
        //        }


        //        //var fileName = Guid.NewGuid() + ext;
        //        //var fullPath = Path.Combine(pathToSave, fileName);
        //        //var dbPath = Path.Combine("/Images/Patient/Document/", fileName);
        //        //images.Add(dbPath);
        //        //System.IO.File.WriteAllBytes(fullPath, Convert.FromBase64String(item.File64));


        //    }



        //    var response = await _patientBLL.CreatePatientEmrAllDTO(createPatientEmrDocumentDto, images);

        //    if (response.Success)
        //    {
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(response);
        //    }





        //}

        public async Task<ActionResult<OperationStatues>> CreatePatientEmrAll([FromForm] CreatePatientEmrAllDTO createPatientEmrDocumentDto, IFormFile[] files)
        {
            //  return null;
            //  if (files12 != null)
            //{
            //    //return BadRequest(
            //    //                new BaseResponse()
            //    //                {
            //    //                    Message = files12.GetType().FullName,
            //    //                    MessageCode = StatusCodes.Status406NotAcceptable,
            //    //                    Sucess = false
            //    //                });


            //    try
            //    {
            //        var files2 = files12 as ;
            //        return BadRequest(
            //                                  new BaseResponse()
            //                                  {
            //                                      Message = "Cast success",
            //                                      MessageCode = StatusCodes.Status406NotAcceptable,
            //                                      Sucess = false
            //                                  });
            //    }
            //    catch (Exception ex)
            //    {

            //        return BadRequest(
            //                    new BaseResponse()
            //                    {
            //                        Message = "ex" + ex.Message,
            //                        MessageCode = StatusCodes.Status406NotAcceptable,
            //                        Sucess = false
            //                    });
            //    }

            //}
            //  else
            //{
            //    return BadRequest(
            //                                   new BaseResponse()
            //                                   {
            //                                       Message = "Files is null",
            //                                       MessageCode = StatusCodes.Status406NotAcceptable,
            //                                       Sucess = false
            //                                   });
            //}
            // var files = createPatientEmrDocumentDto.files as IFormFile[];
            ReSizeImage reSizeImage = new Helper.ReSizeImage();
            List<string> images = new List<string>();
            string names = "";
            if (files != null)
            {
                foreach (var document in files)
                {
                    if (document != null)
                    {


                        var imageValidation = reSizeImage.CheckImageSizeExtension(document.FileName, document.Length);
                        if (imageValidation == null)
                        {

                            var imageResize = reSizeImage.ResizeImage(Image.Load(document.OpenReadStream()), 700, 700);




                            var dbPath = await UploadImageToBlobAsync(imageResize, "Patient/Document");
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

                            images.Add(dbPath);
                            names += dbPath;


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
                                         Message = "Document is null" + files.Length,
                                         MessageCode = StatusCodes.Status406NotAcceptable,
                                         Sucess = false
                                     });
                    }

                    //var fileName = Guid.NewGuid() + ext;
                    //var fullPath = Path.Combine(pathToSave, fileName);
                    //var dbPath = Path.Combine("/Images/Patient/Document/", fileName);
                    //images.Add(dbPath);
                    //System.IO.File.WriteAllBytes(fullPath, Convert.FromBase64String(item.File64));


                }

            }
            else
            {
                //return BadRequest(
                //                   new BaseResponse()
                //                   {
                //                       Message = "Documents is null",
                //                       MessageCode = StatusCodes.Status406NotAcceptable,
                //                       Sucess = false
                //                   });
            }

            //return BadRequest(
            //                     new BaseResponse()
            //                     {
            //                         Message = "Documents Count" + files.Length.ToString() + "-" + names

            //                         ,
            //                         MessageCode = StatusCodes.Status406NotAcceptable,
            //                         Sucess = false
            //                     });
            var response = await _patientBLL.CreatePatientEmrAllDTO(createPatientEmrDocumentDto, images);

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
        /// </summary>
        /// <param name="updatePatientProfileDto"></param>
        /// <returns></returns>

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetProfileDto>> UpdatePatientProfileFirstStep([FromForm] UpdatePatientProfileFirstStepDto updatePatientProfileDto, IFormFile profileImage)
        {
            var userId = GetUserIdFromToken();
            if (profileImage != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);


                    var dbPath = await UploadImageToBlobAsync(imageResize, "Patient/Profile");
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

                    var response = await _patientBLL.UpdatePatientProfileFirstStep(updatePatientProfileDto, int.Parse(userId), dbPath);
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
                var response = await _patientBLL.UpdatePatientProfileFirstStep(updatePatientProfileDto, int.Parse(userId), null);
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
        /// Gender 1 for Male 2 Female 
        /// </summary>
        /// <param name="createProfileDto"></param>
        /// <param name="profileImage"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<PatientProfileStatusDto>> CreateProfile([FromForm] CreateProfileDto createProfileDto, IFormFile profileImage)
        {
            var userId = GetUserIdFromToken();
            if (profileImage != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);


                    var dbPath = await UploadImageToBlobAsync(imageResize, "Patient/Profile");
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

                    var response = await _patientBLL.CreateProfile(createProfileDto, int.Parse(userId), dbPath);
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
                var response = await _patientBLL.CreateProfile(createProfileDto, int.Parse(userId), null);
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
        /// Get spcified patient profile data by doctor id (Admin panel API)
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetProfileDto>> GetPatientProfileByPateintId([FromQuery] PatientInputDto patientInputDto)
        {


            var response = await _patientBLL.GetPatientProfileByPatientId(patientInputDto.PatientId);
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
        /// </summary>
        /// <param name="patientMedicallInfoDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetPatientMedicalInfoDto>> CreatePatientMedicallInfo([FromBody] CreatePatientMedicallInfoDto patientMedicallInfoDto)
        {

            var PatientId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var patientInfo = await _patientBLL.CreatePatientMedicallInfo(patientMedicallInfoDto, int.Parse(PatientId), lang);
            if (patientInfo != null)
            {
                if (patientInfo.Success)
                {
                    return Ok(patientInfo);
                }
                else
                {
                    return BadRequest(patientInfo);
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
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetProfileDto>> GetPatient()
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _patientBLL.GetPatient(int.Parse(userId), lang);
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
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetDoctorId>> GetDoctorId(int userId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patient = await _patientBLL.GetDoctorId(userId, lang);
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

        /// <summary>
        /// </summary>
        /// <returns></returns>

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetPatientMedicalInfoDto>> GetPatientMedicalInfo(int? PatientID)
        {
            int userID = 0;
            bool IsPatientID = false;
            if (PatientID.HasValue)
            {
                userID = PatientID.Value;
                IsPatientID = true;
            }
            else
            {
                userID = int.Parse(GetUserIdFromToken());
            }

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patient = await _patientBLL.GetPatientMedicalInfo(userID, lang, IsPatientID);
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


        /// <summary>
        /// </summary>
        /// <param name="updatePatientProfileDto"></param>
        /// <returns></returns>

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetProfileDto>> UpdateProfile([FromBody] UpdatePatientProfileDto updatePatientProfileDto)
        {
            var userId = GetUserIdFromToken();
            var response = await _patientBLL.UpdatePatientProfile(updatePatientProfileDto, int.Parse(userId));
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
        /// <param name="updatePatientMedicalInfo"></param>
        /// <returns></returns>

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetPatientMedicalInfoDto>> UpdatePatientMedicalInfo([FromBody] UpdatePatientMedicalInfo updatePatientMedicalInfo)
        {
            var userId = GetUserIdFromToken();
            var response = await _patientBLL.UpdatePatientMedicalInfo(updatePatientMedicalInfo, userId);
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
        /// <param name="patientFavoirtDoctorDto"></param>
        /// <returns></returns>

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreatePatientFavoritDoctor([FromBody] CreatePatientFavoirtDoctorDto patientFavoirtDoctorDto)
        {

            var PatientId = GetUserIdFromToken();
            var patientFavoirtDoctor = await _patientBLL.CreatePatientFavoirtDoctor(patientFavoirtDoctorDto, int.Parse(PatientId));
            if (patientFavoirtDoctor != null)
            {
                if (patientFavoirtDoctor.Success)
                {
                    return Ok(patientFavoirtDoctor);
                }
                else
                {
                    return BadRequest(patientFavoirtDoctor);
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
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetPatientFavoirtDto>> GetPatientFavoritDoctor()
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patient = await _patientBLL.GetpatientFavoiritDoctor(int.Parse(userId), lang);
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

        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetPatientDetails>> GetPatientDetails(int appointmentId)
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patient = await _patientBLL.GetPatientDetails(appointmentId, lang);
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

        /// <summary>
        /// </summary>
        /// <param name="patientId"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetPatientEmrHistoryByDoctor>>> GetPatientEmrHistory(int patientId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var patient = await _patientBLL.GetPatientEmrHistoryByDoctor(int.Parse(userId), patientId, lang);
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
        [HttpPost]
        public async Task<ActionResult<GetPatientEmrDto>> CreatePatientEmr([FromBody] CreatePatientEmr createPatientEmr)
        {
            //if (createPatientEmr.createPatientEmrDocumentDtos != null)
            //{
            //    foreach (var EmrDocument in createPatientEmr.createPatientEmrDocumentDtos)
            //    {
            //        var document = EmrDocument.file;
            //        if (document != null)
            //        {
            //            ReSizeImage reSizeImage = new Helper.ReSizeImage();
            //            var imageValidation = reSizeImage.CheckImageSizeExtension(document.FileName, document.Length);
            //            if (imageValidation == null)
            //            {

            //                var imageResize = reSizeImage.ResizeImage(Image.Load(document.OpenReadStream()), 700, 700);
            //                var folderName = Path.Combine("Images", "Patient\\Document");
            //                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

            //                var fileName = ContentDispositionHeaderValue.Parse(document.ContentDisposition).FileName.Trim('"');
            //                fileName = Guid.NewGuid() + Path.GetExtension(fileName);
            //                var fullPath = Path.Combine(pathToSave, fileName);
            //                var dbPath = Path.Combine("/Images/Patient/Document/", fileName);
            //                using (var stream = new FileStream(fullPath, FileMode.Create))
            //                {
            //                    imageResize.SaveAsJpeg(stream);
            //                    // document.CopyTo(stream);
            //                }
            //                EmrDocument.DocumentUrl = dbPath; 




            //            }
            //            else
            //            {
            //                return BadRequest(
            //                         new BaseResponse()
            //                         {
            //                             Message = imageValidation,
            //                             MessageCode = StatusCodes.Status406NotAcceptable,
            //                             Sucess = false
            //                         });
            //            }
            //        }
            //    }

            //}
            var patientEmr = await _patientBLL.CreatePatientEmr(createPatientEmr);
            if (patientEmr != null)
            {
                if (patientEmr.Success)
                {
                    return Ok(patientEmr);
                }
                else
                {
                    return BadRequest(patientEmr);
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
        /// <param name="createPatientEmrDetailsDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetPatientEmrDetailDto>> CreatePatientEmrDetails([FromBody] CreatePatientEmrDetailsDto createPatientEmrDetailsDto)
        {


            var patientFavoirtDoctor = await _patientBLL.CreatePatientEmrDetails(createPatientEmrDetailsDto);
            if (patientFavoirtDoctor != null)
            {
                if (patientFavoirtDoctor.Success)
                {
                    return Ok(patientFavoirtDoctor);
                }
                else
                {
                    return BadRequest(patientFavoirtDoctor);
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
        /// <param name="createPatientEmrDocumentDto"></param>
        /// <param name="document"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetPatientMedicalInfoDto>> CreatePatientEmrDocument([FromForm] CreatePatientEmrDocumentDto createPatientEmrDocumentDto, IFormFile document)
        {

            if (document != null)
            {
                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(document.FileName, document.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(document.OpenReadStream()), 700, 700);
                    var dbPath = await UploadImageToBlobAsync(imageResize, "Patient/Document");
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


                    var response = await _patientBLL.CreatePatientEmrDocumentDto(createPatientEmrDocumentDto, dbPath);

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

                                Message = ErrorMessage.UploadImage,
                                MessageCode = StatusCodes.Status406NotAcceptable,
                                Sucess = false
                            });
            }


        }

        /// <summary>
        /// </summary>
        /// <param name="appointmentId"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetPatientEmrDetailsDto>> GetPatientEmrDetails(int appointmentId)
        {

            var patient = await _patientBLL.GetPatientEmrDetails(appointmentId);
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


        /// <summary>
        /// 
        /// </summary>
        /// <param name="patientDocumentInputDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<GetPatientEmrDocumentDto>> DeletePatientDocumentEmr([FromQuery] PatientDocumentInputDto patientDocumentInputDto)
        {


            var response = await _patientBLL.DeletePatientDocumentEmr(patientDocumentInputDto.DocumentId);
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
        /// <param name="patientEmrDetailsInputDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<GetPatientEmrDetailsDto>> DeletePatientEmrDetails([FromQuery] PatientEmrDetailsInputDto patientEmrDetailsInputDto)
        {


            var response = await _patientBLL.DeletePatientEmrDetails(patientEmrDetailsInputDto.PatientEmrDetailsId);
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
        public async Task<ActionResult<List<GetPatientEmrHistoryDetail>>> GetPatientEmrHistoryWithDetails(int patientId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var patient = await _patientBLL.GetPatientEmrHistoryWithDetails(int.Parse(userId), patientId, lang);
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


        /// <summary>
        /// </summary>
        /// <param name="createPatientAppointmentDto"></param>
        /// <returns></returns>

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetBookingInformationDetails>> CreatePatientAppointment([FromBody] CreatePatientAppointmentDto createPatientAppointmentDto)
        {

            var PatientId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patientAppointment = await _patientBLL.CreatePatientAppointment(createPatientAppointmentDto, int.Parse(PatientId), lang);
            if (patientAppointment != null)
            {
                if (patientAppointment.Success)
                {
                    return Ok(patientAppointment);
                }
                else
                {
                    return BadRequest(patientAppointment);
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
        /// <param name="patientId"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetPatientAccountDto>>> GetPatientAccount(int patientId)
        {
            var userId = GetUserIdFromToken();
            var patient = await _patientBLL.GetPatientAccount(patientId, int.Parse(userId));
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
        [HttpGet]
        public async Task<ActionResult<OperationStatues>> DeletePatientAccount([FromQuery] PatientAccountInputDto patientAccountInputDto)
        {
            var response = await _patientBLL.DeletePatientAccount(patientAccountInputDto.PatientAccountId);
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
        public async Task<ActionResult<GetPatientAccountDto>> EditPatientAccount([FromBody] UpdatePatientAccount updatePatientAccount)
        {

            var userId = GetUserIdFromToken();
            var acount = await _patientBLL.UpdatePatientAccount(updatePatientAccount, int.Parse(userId));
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
        [HttpPost]
        public async Task<ActionResult<GetPatientAccountDto>> CreatePatientAccount([FromBody] CreatePatientAccount patientAccount)
        {

            var userId = GetUserIdFromToken();
            var account = await _patientBLL.CreatePatientAccount(patientAccount, int.Parse(userId));
            if (account != null)
            {
                if (account.Success)
                {
                    return Ok(account);
                }
                else
                {
                    return BadRequest(account);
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
        ///Get city data by city Id For (Admin panel)
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetPatientAccountDto>> GetPatientAccountById([FromQuery] GetPatientAccountInputDto getPatientAccountInputDto)
        {


            var response = await _patientBLL.GetPatientAccountById(getPatientAccountInputDto.Id);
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
        ///Get city data by city Id For (Admin panel)
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<PatientAccountResponseDto>> GetAllPatientAccount([FromQuery] GetPatientAccountFilterDto filter)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var response = await _patientBLL.GetAllPatientAccount(int.Parse(userId), filter, lang);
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
        public async Task<ActionResult<GetPatientAccountDto>> RemovePatientFavoritDoctor([FromBody] CreatePatientFavoirtDoctorDto patientAccount)
        {

            var userId = GetUserIdFromToken();
            var account = await _patientBLL.RemovePatientFavoritDoctor(patientAccount, int.Parse(userId));
            if (account != null)
            {
                if (account.Success)
                {
                    return Ok(account);
                }
                else
                {
                    return BadRequest(account);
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
        public async Task<ActionResult<GetQandADto>> CreateQandAForPatient([FromForm] CreateQandADto createQandADto)
        {

            var userId = GetUserIdFromToken();
            if (string.IsNullOrWhiteSpace(userId) || !int.TryParse(userId, out var userIdValue))
            {
                return Unauthorized(
                    new BaseResponse()
                    {
                        MessageCode = StatusCodes.Status401Unauthorized,
                    });
            }

            var survey = await _lookUpBLL.CreateQandA(createQandADto, userIdValue);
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
        public async Task<ActionResult<GetQandADto>> CreateQandAForPatientForiOS(CreateQandADto createQandADto)
        {

            var userId = GetUserIdFromToken();
            if (string.IsNullOrWhiteSpace(userId) || !int.TryParse(userId, out var userIdValue))
            {
                return Unauthorized(
                    new BaseResponse()
                    {
                        MessageCode = StatusCodes.Status401Unauthorized,
                    });
            }

            var survey = await _lookUpBLL.CreateQandA(createQandADto, userIdValue);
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
        public async Task<ActionResult<List<GetQandADto>>> GetAllQandAByPatientId()
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            if (string.IsNullOrWhiteSpace(userId) || !int.TryParse(userId, out var userIdValue))
            {
                return Unauthorized(

                     new BaseResponse()
                     {

                         MessageCode = StatusCodes.Status404NotFound,
                     });
            }

            // Validate language parameter
     
            var patient = await _lookUpBLL.GetAllQandAByPatientId(userIdValue, lang);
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
        [HttpPost]
        public async Task<ActionResult<GetBookingInformationDetails>> CreatePatientAppointmentCS([FromBody] CreatePatientAppointmentCSDto createPatientAppointmentDto)
        {


            var PatientId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patientAppointment = await _patientBLL.CreatePatientAppointmentCS(createPatientAppointmentDto, int.Parse(PatientId), lang);
            if (patientAppointment != null)
            {
                if (patientAppointment.Success)
                {
                    return Ok(patientAppointment);
                }
                else
                {
                    return BadRequest(patientAppointment);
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
        public async Task<ActionResult<OperationStatues>> UpdateQandAIsNoShow()
        {
            var user = GetUserIdFromToken();
            if (string.IsNullOrWhiteSpace(user) || !int.TryParse(user, out var userId))
            {
                return Unauthorized(
                    new BaseResponse()
                    {
                        MessageCode = StatusCodes.Status404NotFound,
                    });
            }

            var response = await _lookUpBLL.UpdateQandAIsNoShowByUser(userId);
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
        public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceDto createInvoiceDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            if (createInvoiceDto == null)
            {
                return BadRequest("Invalid invoice data.");
            }

            var response = await _patientBLL.CreateInvoice(createInvoiceDto, lang);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode((int)response.MessageCode, response.Message);
            }
        }
        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> AddInvoiceItems([FromBody] AddInvoiceItemsDto addInvoiceItemsDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _patientBLL.AddInvoiceItems(addInvoiceItemsDto, lang);
            if (response.Success)
            {
                return Ok(response);
            }
            return StatusCode((int)response.MessageCode, response);
        }


        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetInvoicesByPatientId(int patientId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            try
            {
                var response = await _patientBLL.GetInvoicesByPatientId(patientId, lang);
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
                return StatusCode(500, new { Message = "Internal Server Error", Details = ex.Message });
            }
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<InvoiceDtoResponseDto>> GetAllInvoices([FromQuery] GetPatientAccountFilterDto filter)
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _patientBLL.GetAllInvoicesByDoctorId(int.Parse(userId), filter, lang);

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
        public async Task<ActionResult<GetPatientAccountDto>> GetAllInvoicesForPatient()
        {

            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _patientBLL.GetAllInvoicesForPatient(int.Parse(userId), lang);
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
        public async Task<IActionResult> EditInvoiceItem([FromBody] EditInvoiceItemDto editInvoiceItemDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var result = await _patientBLL.EditInvoiceItem(editInvoiceItemDto, lang);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="patientDocumentInputDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<GetPatientEmrDocumentDto>> DeleteInvoiceItem([FromQuery] InvoiceItemInputDto invoiceItemInputDto)
        {


            var response = await _patientBLL.DeleteInvoiceItem(invoiceItemInputDto.Id);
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
        public async Task<IActionResult> GetSymptomsBySpecialityId(int specialityId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var result = await _patientBLL.GetSymptomsBySpecialityId(specialityId, lang);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("CreatePatientSymptoms")]
        public async Task<IActionResult> CreatePatientSymptoms([FromBody] CreatePatientSymptomsDto createPatientSymptomsDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _patientBLL.CreatePatientSymptomsAsync(createPatientSymptomsDto, lang);
            if (response.Success)
            {
                return Ok(response);
            }

            return StatusCode(response.MessageCode, response);
        }
        [HttpGet("GetAllPatientSymptomsDetails")]
        public async Task<IActionResult> GetAllPatientSymptomsDetails()
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _patientBLL.GetPatientAppointmentDetailsAsync(int.Parse(userId), lang);
            if (!result.Success)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpGet("GetSymptomsByAppointmentId")]
        public async Task<IActionResult> GetSymptomsByAppointmentId(int appointmentId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _patientBLL.GetSymptomsByAppointmentIdAsync(appointmentId, lang);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }


        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CreateDoctorResponse([FromBody] CreateDoctorResponseDto createDoctorResponseDto)
        {

            var userId = GetUserIdFromToken();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _patientBLL.CreateDoctorResponseAsync(createDoctorResponseDto, int.Parse(userId));

            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetUnreadDoctorResponses()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var result = await _patientBLL.GetUnreadDoctorResponsesByUserIdAsync(int.Parse(userId), lang);

            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result.Message);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> MarkAllDoctorResponses()
        {
            var userId = GetUserIdFromToken();
            var result = await _patientBLL.MarkAllDoctorResponsesAsReadAsync(int.Parse(userId));

            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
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
