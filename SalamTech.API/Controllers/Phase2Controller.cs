using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.DoctorSearchOutput;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class Phase2Controller : Controller
    {
        private readonly IPhase2 _phase2;

        public Phase2Controller(IPhase2 phase2)
        {
            _phase2 = phase2;
        }

        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetSpecialistDto>>> GetSpecialist()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _phase2.GetSpecialist(lang);
            return BuildResponse(response);
        }

        [Route("[action]")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResultDto<DoctorSearchOutputDto>>> DoctorSearched([FromBody] DoctorSearchInputDtoPhase2 input)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _phase2.DoctorSearched(input, lang);
            return BuildResponse(response);
        }

        [Route("[action]")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResultDto<DoctorSearchOutputDto>>> PhysicalTherapy([FromBody] DoctorSearchInputDtoDocotorSpecialist input)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _phase2.physicalTherapy(input, lang);
            return BuildResponse(response);
        }

        [Route("[action]")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResultDto<DoctorSearchOutputDto>>> Psychotherapy([FromBody] DoctorSearchInputDtoDocotorSpecialist input)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _phase2.Psychotherapy(input, lang);
            return BuildResponse(response);
        }

        [Route("[action]")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResultDto<DoctorSearchOutputDto>>> TherapeuticNutrition([FromBody] DoctorSearchInputDtoDocotorSpecialist input)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _phase2.therapeuticNutrition(input, lang);
            return BuildResponse(response);
        }

        [Route("[action]")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResultDto<DoctorSearchOutputDto>>> LifeCoach([FromBody] DoctorSearchInputDtoDocotorSpecialist input)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _phase2.lifeCoach(input, lang);
            return BuildResponse(response);
        }

        private ActionResult BuildResponse<T>(IResponse<T> response)
        {
            if (response != null)
            {
                if (response.Success)
                    return Ok(response);

                return BadRequest(response);
            }

            return Unauthorized(new BaseResponse
            {
                MessageCode = StatusCodes.Status404NotFound
            });
        }
    }
}