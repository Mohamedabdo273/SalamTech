 
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.Patient;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Helper;
using SixLabors.ImageSharp;
using Localization;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class PatientCSController : BaseController
    {
        public readonly IPatientBLL _patientBLL;
        public PatientCSController(IPatientBLL patientBLL)
        {

            _patientBLL = patientBLL;

        }

        /// <summary>
        /// Set All Patient data For (Admin panel)
        ///  /// <param name="pagedResultRequestDto"></param>
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<List<GetPatientProfileDto>>> GetAllPatients(PatienttSearch pagedResultRequestDto)
        {
            var response = _patientBLL.GetALLPatient(pagedResultRequestDto);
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
        /// Create Patient Profile By CS Gender 1 for Male 2 Female , upload image with maximum size 5MB with extensions(jpg,png,jpeg)
        /// </summary>
        /// <param name="createPatientProfileByCSDto"></param>
        /// <param name="profileImage"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<PatientProfileStatusDto>> CreateProfile([FromForm] createPatientProfileByCSDto createPatientProfileByCSDto, IFormFile profileImage)
        {

            if (profileImage != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);


                    //   var folderName = Path.Combine("Images", "Patient\\Profile");
                    var folderName = Path.Combine("wwwroot", "Images\\Patient\\Profile");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(profileImage.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/Images/Patient/Profile/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        //.CopyTo(stream);
                        //createProfileDto.Image = dbPath;
                    }

                    var response = await _patientBLL.CreateProfile(createPatientProfileByCSDto, createPatientProfileByCSDto.UserId, dbPath);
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
                var response = await _patientBLL.CreateProfile(createPatientProfileByCSDto, createPatientProfileByCSDto.UserId, null);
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







        /// <param name="updatePatientProfileDto"></param>.
        /// <param name="profileImage"></param>.
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<DoctorProfileStatusDto>> UpdatePatientProfileByCS([FromForm] UpdatePatientProfileDto updatePatientProfileDto, IFormFile profileImage)
        {
            var dbPath = string.Empty;
            if (profileImage != null)
            {

                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(profileImage.FileName, profileImage.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(profileImage.OpenReadStream()), 700, 700);

                    var folderName = Path.Combine("wwwroot", "Images\\Patient\\Profile");
                   // var folderName = Path.Combine("Images", "Doctor\\Profile");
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

            var response = await _patientBLL.UpdatePatientProfileByCS(updatePatientProfileDto, dbPath);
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
        /// <param name="createPatientMedicallInfoDtoByCS"></param>
        /// <param name="certificateImage"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetPatientMedicalInfoDto>> CreatePatientMedicalInfo([FromForm] CreatePatientMedicallInfoDtoByCS createPatientMedicallInfoDtoByCS)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];


            var patientInfo = await _patientBLL.CreatePatientMedicallInfo(createPatientMedicallInfoDtoByCS, createPatientMedicallInfoDtoByCS.UserId,lang);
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

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetPatientMedicalInfoDto>>> GetPatientMedicalInfo(int userId)
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _patientBLL.GetPatientMedicalInfo(userId,lang);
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
}
