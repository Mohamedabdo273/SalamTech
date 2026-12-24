using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.Queue;
using System;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IQueueBLL
    {
        Task<IResponse<GetQueueTicketDto>> CreateTicketFromAppointmentAsync(int patientAppointmentId);
        Task<IResponse<GetQueueTicketDto>> CreateWalkInTicketAsync(CreateWalkInQueueTicketDto dto, int userId);
        Task<IResponse<GetQueueBoardDto>> GetQueueBoardAsync(GetQueueBoardRequestDto request, string lang);
        Task<IResponse<GetPatientQueueStatusDto>> GetPatientQueueStatusAsync(int patientAppointmentId);
        Task<IResponse<OperationStatues>> CompleteAsync(QueueTicketActionDto dto);
        Task<IResponse<OperationStatues>> CancelAsync(CancelQueueTicketDto dto);
        Task<IResponse<OperationStatues>> UpdateQueueSettingsAsync(UpdateQueueSettingsDto dto);
    }
}
