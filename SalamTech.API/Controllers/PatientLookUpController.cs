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
using SalamTech.DTO.MedicineAllergy;
using SalamTech.DTO.FoodAllergy;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class PatientLookUpController : Controller
    {
        private readonly IPatientLookUpBLL  _patientLookUpBLL;
        public PatientLookUpController(IPatientLookUpBLL patientLookUpBLL)
        {

            _patientLookUpBLL = patientLookUpBLL;

        }
        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]

        [HttpGet]
        public async Task<ActionResult<GetBloodTypeDto>> GetBloodTypes()
        {
            var response = await _patientLookUpBLL.BloodTypes();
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
        public async Task<ActionResult<GetMedicineAllergy>> GetMedicineAllergy()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _patientLookUpBLL.GetMedicineAllergy(lang);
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
        public async Task<ActionResult<GetFoodAllergyDto>> GetFoodAllergy()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _patientLookUpBLL.GetFoodAllergy(lang);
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
}
