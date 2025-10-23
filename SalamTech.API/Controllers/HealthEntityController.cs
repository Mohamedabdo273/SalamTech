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
    public class HealthEntityController : BaseController
    {
        public readonly IHealthEntityBLL _healthEntityBLL;
        public readonly IDoctorBLL _doctorBLL;



        /// <summary>
        /// 
        /// </summary>
        /// <param name="healthEntityBLL"></param>
        public HealthEntityController(IHealthEntityBLL healthEntityBLL, IDoctorBLL doctorBLL)
        {

            _healthEntityBLL = healthEntityBLL;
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
        public async Task<ActionResult<GetDoctorClinicIdDto>> CreateHealthEntity([FromForm] CreateHealthEntityDoctorDto createHealthEntityDoctorDto, HealthEntityTypeEnum healthEntityTypeEnum, IFormFile clinicLogo)
        {
            try
            {
                var userId = GetUserIdFromToken();
                if (clinicLogo != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(clinicLogo.FileName, clinicLogo.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(clinicLogo.OpenReadStream()), 700, 700);


                        //     var folderName = Path.Combine("Images", "HealthEntity\\Logo");
                        var folderName = Path.Combine("wwwroot", "Images\\HealthEntity\\Logo");
                        var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                        var fileName = ContentDispositionHeaderValue.Parse(clinicLogo.ContentDisposition).FileName.Trim('"');
                        fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        var fullPath = Path.Combine(pathToSave, fileName);
                        var dbPath = Path.Combine("/wwwroot/Images/HealthEntity/Logo/", fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            imageResize.SaveAsJpeg(stream);
                            //clinicLogo.CopyTo(stream);
                        }

                        var response = await _healthEntityBLL.CreateDoctorHealthEntity(createHealthEntityDoctorDto, healthEntityTypeEnum, dbPath, Convert.ToInt32(userId));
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
                                     }); ;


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

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }





        /// <summary>
        /// 
        /// </summary>
        /// <param name="GetHealthEntity"></param>
        /// <param name="healthEntityTypeEnum"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetDoctorClinicIdDto>> GetHealthEntity(HealthEntitySearchDto healthEntityTypeEnum)
        {

            var response = await _healthEntityBLL.GetHealthEntity(healthEntityTypeEnum);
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

                                Message = ErrorMessage.UploadClinicLogo,
                                MessageCode = StatusCodes.Status406NotAcceptable,
                                Sucess = false
                            }); ; ;
            }

        }


        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> ChangeStatusPolyClinic(int PolyInfoID, int StatusID)
        {

            var response = await _healthEntityBLL.ChangeStatusPolyClinic(PolyInfoID, StatusID);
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

                                Message = ErrorMessage.UploadClinicLogo,
                                MessageCode = StatusCodes.Status406NotAcceptable,
                                Sucess = false
                            }); ; ;
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<OwnerDTO>> GetpolyOwnerByID(int ownerID)
        {

            var response = await _healthEntityBLL.GetPolyClinicOwner(ownerID);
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

                                Message = ErrorMessage.InternalServerError,
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            }); ; ;
            }

        }


        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetDoctorClinicIdDto>> GetPolyClinicInfoByID(int InfoID)
        {

            var response = await _healthEntityBLL.GetPolyClinicInfo(InfoID);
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

                                Message = ErrorMessage.InternalServerError,
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            }); ; ;
            }

        }


        /// <summary>
        /// GetHealthEntityPagedList
        /// </summary>
        /// <param name="clinicRatePagedList"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetDoctorClinicIdDto>> GetHealthEntityPagedList([FromQuery] HealthEntityRatePagedList clinicRatePagedList, string searchByName = "", string searchedByAddress = "")
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetAllHealthEntity(clinicRatePagedList, lang, searchByName, searchedByAddress);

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
        [HttpPost]
        public async Task<ActionResult<List<GetHealthEntityDoctorDto>>> GetFilteredHealthEntity(HealthEntitySearchedResult pagedResultRequestDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetNewHealthEntity(pagedResultRequestDto, lang);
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
        [AllowAnonymous]
        public async Task<ActionResult<List<GetDoctorClinicDto>>> GetFilteredPolyClinics(PolyClinicSearchDTO pagedResultRequestDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetFilteredPolyClinics(pagedResultRequestDto, lang);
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
        [AllowAnonymous]
        public async Task<ActionResult<PolyClinicResponse>> GetNewFilteredPolyClinics(PolyClinicSearchDTO pagedResultRequestDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetNewFilteredPolyClinics(pagedResultRequestDto, lang);

            if (response?.Success == true)
            {
                Response.Headers.Add("X-PolyClinics-Count", response.Data.Count.ToString());
                return Ok(response);
            }
            return BadRequest(response);
        }


        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetDoctorClinicDto>>> GetFilteredPolyClinics2([FromQuery] PolyClinicSearchDTO pagedResultRequestDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetFilteredPolyClinics(pagedResultRequestDto, lang);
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
        public async Task<ActionResult<OwnerDTO>> UpdatePolyClinicOwner([FromForm] OwnerDTO ownerDTO, IFormFile ID_Front)
        {
            try
            {
                var dbPath = "";
                if (ID_Front != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(ID_Front.FileName, ID_Front.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(ID_Front.OpenReadStream()), 700, 700);


                        //  var folderName = Path.Combine("Images", "HealthEntity\\Poly_Owner");
                        var folderName = Path.Combine("wwwroot", "Images\\HealthEntity\\Poly_Owner");
                        var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                        var fileName = ContentDispositionHeaderValue.Parse(ID_Front.ContentDisposition).FileName.Trim('"');
                        fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        var fullPath = Path.Combine(pathToSave, fileName);
                        dbPath = Path.Combine("/wwwroot/Images/HealthEntity/Poly_Owner/", fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            imageResize.SaveAsJpeg(stream);
                            //clinicLogo.CopyTo(stream);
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
                                     }); ;


                    }
                }
                var response = await _healthEntityBLL.UpdatePolyClinicOwner(ownerDTO, dbPath);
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

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }
        /// <summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<InfoDto>> UpdatePolyClinicInfo([FromForm] InfoDto info, IFormFile TaxCertificateImage)
        {
            try
            {
                var dbPath = "";
                if (TaxCertificateImage != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(TaxCertificateImage.FileName, TaxCertificateImage.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(TaxCertificateImage.OpenReadStream()), 700, 700);


                        //  var folderName = Path.Combine("Images", "HealthEntity\\Poly_Info");
                        var folderName = Path.Combine("wwwroot", "Images\\HealthEntity\\Poly_Info");
                        var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                        var fileName = ContentDispositionHeaderValue.Parse(TaxCertificateImage.ContentDisposition).FileName.Trim('"');
                        fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        var fullPath = Path.Combine(pathToSave, fileName);
                        dbPath = Path.Combine("/wwwroot/Images/HealthEntity/Poly_Info/", fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            imageResize.SaveAsJpeg(stream);
                            //clinicLogo.CopyTo(stream);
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
                                     }); ;


                    }
                }
                var response = await _healthEntityBLL.UpdatePolyClinicInfo(info, dbPath);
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

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }
        /// <summary>
        /// UpdateServiceEmailByEmail
        /// </summary>
        /// <param name="Email"></param>
        /// <returns></returns>


        ///// <summary>
        ///// 
        ///// </summary>
        ///// <returns></returns>
        //[Route("[action]")]
        //[HttpGet]
        //public async Task<ActionResult<OperationStatues>> DeleteHealthEntity(int ClinicId)
        //{
        //    var response = await _doctorBLL.DeleteClinic(ClinicId);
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



        ///Poly Clinic
        ///
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OwnerIdDto>> CreatePolyClinicOwner([FromForm] OwnerDTO ownerDTO, IFormFile ID_Front)
        {
            try
            {
                var dbPath = "";
                if (ID_Front != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(ID_Front.FileName, ID_Front.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(ID_Front.OpenReadStream()), 700, 700);


                        //    var folderName = Path.Combine("Images", "HealthEntity\\Poly_Owner");
                        var folderName = Path.Combine("wwwroot", "Images\\HealthEntity\\Poly_Owner");
                        var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                        var fileName = ContentDispositionHeaderValue.Parse(ID_Front.ContentDisposition).FileName.Trim('"');
                        fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        var fullPath = Path.Combine(pathToSave, fileName);
                        dbPath = Path.Combine("/Images/HealthEntity/Poly_Owner/", fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            imageResize.SaveAsJpeg(stream);
                            //clinicLogo.CopyTo(stream);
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
                                     }); ;


                    }
                }
                var response = await _healthEntityBLL.CreatePolyClinicOwner(ownerDTO, dbPath);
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

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }



        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OwnerIdDto>> CreatePolyClinicOwnerBackImg([FromForm] OwnerIdDto ownerDTO, IFormFile ID_Back)
        {
            try
            {
                if (ID_Back != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(ID_Back.FileName, ID_Back.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(ID_Back.OpenReadStream()), 700, 700);


                        //    var folderName = Path.Combine("Images", "HealthEntity\\Poly_Owner");
                        var folderName = Path.Combine("wwwroot", "Images\\HealthEntity\\Poly_Owner");
                        var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                        var fileName = ContentDispositionHeaderValue.Parse(ID_Back.ContentDisposition).FileName.Trim('"');
                        fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        var fullPath = Path.Combine(pathToSave, fileName);
                        var dbPath = Path.Combine("/Images/HealthEntity/Poly_Owner/", fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            imageResize.SaveAsJpeg(stream);
                            //clinicLogo.CopyTo(stream);
                        }

                        var response = await _healthEntityBLL.CreatePolyClinicOwnerBackImg(ownerDTO, dbPath);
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
                                     }); ;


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

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }



        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<InfoIDDto>> CreatePolyClinicInfo([FromForm] InfoDto info, IFormFile TaxCertificateImage)
        {
            try
            {
                var dbPath = "";
                if (TaxCertificateImage != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(TaxCertificateImage.FileName, TaxCertificateImage.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(TaxCertificateImage.OpenReadStream()), 700, 700);


                        //    var folderName = Path.Combine("Images", "HealthEntity\\Poly_Info");
                        var folderName = Path.Combine("wwwroot", "Images\\HealthEntity\\Poly_Info");
                        var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                        var fileName = ContentDispositionHeaderValue.Parse(TaxCertificateImage.ContentDisposition).FileName.Trim('"');
                        fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        var fullPath = Path.Combine(pathToSave, fileName);
                        dbPath = Path.Combine("/Images/HealthEntity/Poly_Info/", fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            imageResize.SaveAsJpeg(stream);
                            //clinicLogo.CopyTo(stream);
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
                                     }); ;


                    }
                }
                var response = await _healthEntityBLL.CreatePolyClinicInfo(info, dbPath);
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

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }



        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<List<InfoIDDto>>> CreatePolyClinicInfoImg2([FromForm] InfoIDDto info, IFormFile TaxCertificateImage2)
        {
            try
            {
                if (TaxCertificateImage2 != null)
                {
                    ReSizeImage reSizeImage = new Helper.ReSizeImage();
                    var imageValidation = reSizeImage.CheckImageSizeExtension(TaxCertificateImage2.FileName, TaxCertificateImage2.Length);
                    if (imageValidation == null)
                    {

                        var imageResize = reSizeImage.ResizeImage(Image.Load(TaxCertificateImage2.OpenReadStream()), 700, 700);


                        //    var folderName = Path.Combine("Images", "HealthEntity\\Poly_Info");
                        var folderName = Path.Combine("wwwroot", "Images\\HealthEntity\\Poly_Info");
                        var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                        var fileName = ContentDispositionHeaderValue.Parse(TaxCertificateImage2.ContentDisposition).FileName.Trim('"');
                        fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        var fullPath = Path.Combine(pathToSave, fileName);
                        var dbPath = Path.Combine("/wwwroot/Images/HealthEntity/Poly_Info/", fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            imageResize.SaveAsJpeg(stream);
                            //clinicLogo.CopyTo(stream);
                        }

                        var response = await _healthEntityBLL.CreatePolyClinicInfoImg2(info, dbPath);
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
                                     }); ;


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

            catch (Exception ex)
            {
                return BadRequest(

                               new BaseResponse()
                               {

                                   Message = ex.Message,
                                   MessageCode = 400,
                                   Sucess = false
                               });
            }

        }


        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<InfoDto>> GetPolyInfoList()
        {

            var response = await _healthEntityBLL.GetPolyInfoList();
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

                                Message = ErrorMessage.InternalServerError,
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            }); ; ;
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetHealthEntityDoctorDto>> GetPolyClinicList(int infoID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetPolyClinicList(infoID, lang);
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

                                Message = ErrorMessage.InternalServerError,
                                MessageCode = StatusCodes.Status500InternalServerError,
                                Sucess = false
                            }); ; ;
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetServiceTestsDto>>> GetServicesByType([FromQuery] int typeId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var services = await _healthEntityBLL.GetServicesByType(typeId, lang);

            if (services != null && services.Data.Any())
            {
                return Ok(services);
            }
            else
            {
                return NotFound(new BaseResponse { MessageCode = StatusCodes.Status404NotFound });
            }
        }


        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<LabDto>>> GetLabsByTypeId([FromQuery] int typeId, string labName = null)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var labs = await _healthEntityBLL.GetLabsByTypeId(typeId, lang, labName);

            if (labs != null && labs.Data.Any())
            {
                return Ok(labs);
            }
            else
            {
                return NotFound(new BaseResponse { MessageCode = StatusCodes.Status404NotFound, Message = "No labs found" });
            }
        }



        //[Route("[action]")]
        //[HttpPost]
        //public async Task<ActionResult<List<GetLabDto>>> GetLabsByServices([FromBody] LabServiceInputDto inputDto)
        //{
        //    var lang = Request.Path.ToUriComponent().Split('/')[2];  
        //    var serviceIds = inputDto.ServiceIds ?? new List<int>();  

        //    var labs = await _healthEntityBLL.GetLabsByServices(serviceIds, inputDto.TypeId, lang);

        //    if (labs != null && labs.Data.Any())
        //    {
        //        return Ok(labs);
        //    }
        //    else
        //    {
        //        return NotFound(new BaseResponse { MessageCode = StatusCodes.Status404NotFound });
        //    }
        //}


        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> GetLabsByFilters([FromBody] LabsRequestDto request)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            if (request.ServiceIds == null || !request.ServiceIds.Any())
            {
                return BadRequest(new { message = "Service IDs are required." });
            }

            if (request.TypeId <= 0)
            {
                return BadRequest(new { message = "Type ID is required." });
            }

            var result = await _healthEntityBLL.GetLabsByServicesAndLocation(request.ServiceIds, request.TypeId, lang, request.CityId, request.AreaId,request.LabName);

            if (result.Success)
            {
                return Ok(result);
            }

            return NotFound(new BaseResponse { MessageCode = StatusCodes.Status404NotFound });
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> GetLabBranches([FromBody] LabBranchesRequestDto request)
        {
            try
            {
                var lang = Request.Path.ToUriComponent().Split('/')[2];

                var response = await _healthEntityBLL.GetLabBranchesByServicesAndLocation(
                    request.LabId,
                    request.ServiceIds,
                    request.CityId,
                    request.AreaId,
                    request.TypeId,
                    lang
                );

                if (response.Data == null || !response.Data.Any())
                {
                    return NotFound(new { Message = "No branches found" });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing your request.", Details = ex.Message });
            }
        }


        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetLabAvailabilityByLabId(int labId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var result = await _healthEntityBLL.GetLabAvailabilityByLabId(labId, lang);

            if (result == null || result.Data == null || !result.Data.Any())
            {
                return NotFound(

               new BaseResponse()
               {

                   Message = "No availability found for the given LabId.",
                   MessageCode = 404,
                   Sucess = false
               });

               
            }

            return Ok(result);
        }


        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CreateLaboratoryReservation([FromBody] CreateAppointmentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetUserIdFromToken();

                var result = await _healthEntityBLL.CreateAppointmentAsync(int.Parse(userId), request.LabAvailabilityId, request.BranchId, request.ServiceIds, request.AppointmentDate);

                if (!result.Success)
                {
                    return BadRequest(new { message = result.Message });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal Server Error: {ex.Message}" });
            }
        }

        //[Route("[action]")]
        //[HttpGet]
        //[ProducesResponseType(typeof(ProblemDetails), (int)System.Net.HttpStatusCode.Unauthorized)]
        //public async Task<ActionResult<GetLabDashboardDto>> GetLabDashboard(DateTime? dateFrom = null, DateTime? dateTo = null)
        //{
        //    var userId = GetUserIdFromToken();  
        //    var lang = Request.Path.ToUriComponent().Split('/')[2];

        //    if (dateTo == null)
        //        dateTo = DateTime.Now.Date;

        //    if (dateFrom == null)
        //        dateFrom = DateTime.Now.Date;

        //    var response = await _healthEntityBLL.GetLabDashboard(int.Parse(userId), lang, dateFrom.Value, dateTo.Value);

        //    if (response.Success)
        //    {
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return Unauthorized(new { message = "Unauthorized", messageCode = 401, success = false, Data = "" });
        //    }
        //}



        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetPatientAppointments()
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _healthEntityBLL.GetAppointmentsByPatientIdAsync(int.Parse(userId), lang);

            if (response.Success)
            {
                return Ok(response);
            }
            return NotFound(response.Message);
        }




    }
}
