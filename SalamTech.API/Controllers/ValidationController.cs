using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    /// <summary>
    /// Set culture ar Or en 
    /// </summary>
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class ValidationController : BaseController
    {
        public readonly IValidationBLL _validationBLL;


        public ValidationController(IValidationBLL validationBLL)
        {
            _validationBLL = validationBLL;
        }
        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<ValidationImageDto>> GetImageValidation()
        {


            var response = await _validationBLL.GetImageValidation();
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
