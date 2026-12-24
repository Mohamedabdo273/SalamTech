using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.Queue;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class QueueController : BaseController
    {
        private readonly IQueueBLL _queueBLL;
        private readonly IMapper _mapper;

        public QueueController(IQueueBLL queueBLL, IMapper mapper)
        {
            _queueBLL = queueBLL;
            _mapper = mapper;
        }

        [Authorize]
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetQueueTicketDto>> CreateTicketFromAppointment(int patientAppointmentId)
        {
            var response = await _queueBLL.CreateTicketFromAppointmentAsync(patientAppointmentId);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        //[Authorize]
        //[Route("[action]")]
        //[HttpPost]
        //public async Task<ActionResult<GetQueueTicketDto>> CreateWalkInTicket([FromBody] CreateWalkInQueueTicketDto dto)
        //{
        //    var userId = GetUserIdFromToken();
        //    if (userId == null)
        //    {
        //        return Unauthorized(new BaseResponse() { MessageCode = StatusCodes.Status404NotFound });
        //    }

        //    var response = await _queueBLL.CreateWalkInTicketAsync(dto, int.Parse(userId));
        //    return response.Success ? Ok(response) : BadRequest(response);
        //}

        [Authorize]
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetQueueBoardDto>> GetQueueBoard([FromQuery] GetQueueBoardRequestDto request)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _queueBLL.GetQueueBoardAsync(request, lang);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Authorize]
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetPatientQueueStatusDto>> GetMyQueueStatus(int patientAppointmentId)
        {
            var response = await _queueBLL.GetPatientQueueStatusAsync(patientAppointmentId);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Authorize]
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> Complete([FromBody] QueueTicketActionDto dto)
        {
            var response = await _queueBLL.CompleteAsync(dto);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Authorize]
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> Cancel([FromBody] CancelQueueTicketDto dto)
        {
            var response = await _queueBLL.CancelAsync(dto);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Authorize]
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> UpdateQueueSettings([FromBody] UpdateQueueSettingsDto dto)
        {
            var response = await _queueBLL.UpdateQueueSettingsAsync(dto);
            return response.Success ? Ok(response) : BadRequest(response);
        }
    }
}
