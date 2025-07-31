
using Helper;
using Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DoctorCSController : BaseController
    {
        public readonly IDoctorBLL _doctorBLL;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="doctorBLL"></param>
        public DoctorCSController(IDoctorBLL doctorBLL)
        {

            _doctorBLL = doctorBLL;
   
             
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


                    //   var folderName = Path.Combine("Images", "Doctor\\Profile");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Profile");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(profileImage.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/Images/Doctor/Profile/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        //.CopyTo(stream);
                        //createProfileDto.Image = dbPath;
                    }

                    var response = await _doctorBLL.CreateProfile(profileByCSDto, profileByCSDto.UserId, dbPath,true);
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


                    //    var folderName = Path.Combine("Images", "Doctor\\Profile");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Profile");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(profileImage.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    dbPath = Path.Combine("/Images/Doctor/Profile/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        //profileImage.CopyTo(stream);
                        //createProfileDto.Image = dbPath;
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

                    //  var folderName = Path.Combine("Images", "Doctor\\Certificate");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Certificate");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(certificateImage.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/Images/Doctor/Certificate/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        //certificateImage.CopyTo(stream);
                        //createDoctorCertificateDto.DocumentUrl = dbPath;
                    }


                    var response = await _doctorBLL.CreateDoctorCertificateCS(createDoctorCertificateByCSDto,  dbPath, createDoctorCertificateByCSDto.DoctorID);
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

                               Message = ErrorMessage.UplaodCertificateImage,
                               MessageCode = StatusCodes.Status406NotAcceptable,
                               Sucess = false
                           }); ; ;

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
                    //    var folderName = Path.Combine("Images", "Doctor\\Document");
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


                    var response = await _doctorBLL.CreateDoctorDocument(createDoctorDocumentByCSDto, createDoctorDocumentByCSDto.UserId, dbPath,true);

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
    }
}
