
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

    public class Insurance_CompaniesController : BaseController
    {

        public readonly IInsurance_CompaniesBLL _CompaniesBLL;

        public Insurance_CompaniesController(IInsurance_CompaniesBLL CompaniesBLL)
        {

            _CompaniesBLL = CompaniesBLL;

        }



        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<Insurance_CompaniesDto>> CreateInsurance_Company([FromBody] CreateInsurance_CompaniesDto insurance_CompaniesDto)
        {


            var Insurance_Company = await _CompaniesBLL.CreateInsurance_Company(insurance_CompaniesDto);
            if (Insurance_Company != null)
            {
                if (Insurance_Company.Success)
                {
                    return Ok(Insurance_Company);
                }
                else
                {
                    return BadRequest(Insurance_Company);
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
        [AllowAnonymous]
        public async Task<ActionResult<Insurance_CompaniesDto>> GetAllInsurance_Companies()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _CompaniesBLL.GetAllInsurance_CompaniesDto(lang);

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
        public async Task<ActionResult<Insurance_CompaniesDto>> GetById([FromQuery] getInsurance_CompaniesDto insurance_CompaniesDto)
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _CompaniesBLL.GetInsurance_CompaniesById(insurance_CompaniesDto.ID, lang);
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
        public async Task<ActionResult<OperationStatues>> AddInsuranceToHealthEntity([FromBody] InsuranceCompaniesListForInsert healthEntity_InsuranceCompanies)
        {


            var area = await _CompaniesBLL.AddInsuranceToHealthEntity(healthEntity_InsuranceCompanies.InsuranceCompaniesList);
            if (area != null)
            {
                if (area.Success)
                {
                    return Ok(area);
                }
                else
                {
                    return BadRequest(area);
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
        public async Task<ActionResult<getPatient_InsuranceDTO>> CreatePatient_Insurance([FromForm] CreatePatient_InsuranceDTO createPatient_InsuranceDTO, IFormFile document)
        {
            var userId = GetUserIdFromToken();
            if (document != null)
            {
               
                ReSizeImage reSizeImage = new Helper.ReSizeImage();
                var imageValidation = reSizeImage.CheckImageSizeExtension(document.FileName, document.Length);
                if (imageValidation == null)
                {

                    var imageResize = reSizeImage.ResizeImage(Image.Load(document.OpenReadStream()), 700, 700);


                    //   var folderName = Path.Combine("Images", "Patient\\InsuranceCards");
                    var folderName = Path.Combine("wwwroot", "Images\\Patient\\InsuranceCards");
                    var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                    var fileName = ContentDispositionHeaderValue.Parse(document.ContentDisposition).FileName.Trim('"');
                    fileName = Guid.NewGuid() + Path.GetExtension(fileName);
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine("/Images/Patient/InsuranceCards/", fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        imageResize.SaveAsJpeg(stream);
                        //document.CopyTo(stream);
                        //doctorDocumentDto.DocumentUrl = dbPath;
                    }


                    var response = await _CompaniesBLL.CreatePatient_Insurance(createPatient_InsuranceDTO, int.Parse(userId), dbPath);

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
        public async Task<ActionResult<List<getPatient_InsuranceDTO>>> GetPatient_Insurance()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var response = await _CompaniesBLL.GetPatient_Insurance_ByUserID(int.Parse(userId));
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
