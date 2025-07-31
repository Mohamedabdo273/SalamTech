using Helper;
using Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.Enums;
using SalamTech.DTO;
using SalamTech.DTO.HealthEntityDto;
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
    public class DoctorClinicCSController : BaseController
    {
        public readonly IDoctorBLL _doctorBLL;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="doctorBLL"></param>
        public DoctorClinicCSController(IDoctorBLL doctorBLL)
        {

            _doctorBLL = doctorBLL;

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
                    // var folderName = Path.Combine("Images", "Doctor\\Clinic");
                    var folderName = Path.Combine("wwwroot", "Images\\Doctor\\Clinic");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(clinicLogo.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/Images/Doctor/Clinic/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        //clinicLogo.CopyTo(stream);
                    }

                    var response = await _doctorBLL.CreateDoctorHealthEntity(createHealthEntityDoctorDto, userId, dbPath, healthEntityTypeEnum,true);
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

    }
}
