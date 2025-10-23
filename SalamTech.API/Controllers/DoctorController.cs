using AutoMapper;
using Helper;
using Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.Enums;
using SalamTech.DTO;
using SalamTech.DTO.Day;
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
using System.Net.Http.Headers;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;


namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]

    public class DoctorController : BaseController
    {
        public readonly IDoctorBLL _doctorBLL;
        public readonly ILookUpBLL _lookUpBLL;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="doctorBLL"></param>
        public DoctorController(IDoctorBLL doctorBLL, ILookUpBLL lookUpBLL)
        {

            _doctorBLL = doctorBLL;
            _lookUpBLL = lookUpBLL;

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

                    //  var folderName = Path.Combine("Images", "Doctor\\Profile");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Profile");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(profileImage.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/wwwroot/Images/Doctor/Profile/", fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                    }

                    var response = await _doctorBLL.CreateProfile(createProfileDto, int.Parse(userId), dbPath,false);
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


                    // var folderName = Path.Combine("Images", "Doctor\\Profile");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Profile");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(profileImage.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    dbPath = Path.Combine("/wwwroot/Images/Doctor/Profile/", fileName);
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


                    // var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Profile");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Profile");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(profileImage.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    dbPath = Path.Combine("/wwwroot/Images/Doctor/Profile/", fileName);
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

                    //  var folderName = Path.Combine("Images", "Doctor\\Certificate");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Certificate");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(certificateImage.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/wwwroot/Images/Doctor/Certificate/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        // certificateImage.CopyTo(stream);
                        //createDoctorCertificateDto.DocumentUrl = dbPath;
                    }


                    var response = await _doctorBLL.CreateDoctorCertificate(createDoctorCertificateDto, int.Parse(userId), dbPath,false);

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

                    // var folderName = Path.Combine("Images", "Doctor\\Certificate");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Certificate");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(certificateImage.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/wwwroot/Images/Doctor/Certificate/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        // certificateImage.CopyTo(stream);
                        //createDoctorCertificateDto.DocumentUrl = dbPath;
                    }


                    var response = await _doctorBLL.CreateDoctorCertificatePolyclinic(createDoctorCertificateDto, dbPath);
                    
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

                    //  var folderName = Path.Combine("Images", "Doctor\\Certificate");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Certificate");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(certificateImage.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/wwwroot/Images/Doctor/Certificate/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        //certificateImage.CopyTo(stream);
                        //createDoctorCertificateDto.DocumentUrl = dbPath;
                    }


                    var response = await _doctorBLL.UpdateDoctorCertificate(updateDoctorCertificateDto,Convert.ToInt32( userId), dbPath);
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


                    // var folderName = Path.Combine("Images", "Doctor\\Document");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Document");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(document.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/wwwroot/Images/Doctor/Document/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        //document.CopyTo(stream);
                        //doctorDocumentDto.DocumentUrl = dbPath;
                    }


                    var response = await _doctorBLL.CreateDoctorDocument(doctorDocumentDto, int.Parse(userId), dbPath,false);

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


                    // var folderName = Path.Combine("Images", "Doctor\\Document");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Document");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(document.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/Images/Doctor/Document/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        //document.CopyTo(stream);
                        //doctorDocumentDto.DocumentUrl = dbPath;
                    }


                    var response = await _doctorBLL.CreateDoctorDocumentPolyClinic(doctorDocumentDto,  dbPath);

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

                    // var folderName = Path.Combine("Images", "Doctor\\Profile");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Profile");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(profileImage.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/wwwroot/Images/Doctor/Profile/", fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                    }

                    var response = await _doctorBLL.CreateDoctorToPolyClinic(createProfileDto, userId, dbPath, clinicId);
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

                    // var folderName = Path.Combine("Images", "Doctor\\Document");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Document");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(documentUrl.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/wwwroot/Images/Doctor/Document/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        //certificateImage.CopyTo(stream);
                        //createDoctorCertificateDto.DocumentUrl = dbPath;
                    }


                    var response = await _doctorBLL.UpdateDoctorDocument(updateDoctorDocumentDto, Convert.ToInt32(userId), dbPath);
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
            var patient = await _lookUpBLL.GetAllQandAByDoctorId(int.Parse(userId), DoctorID);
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





    }
}
