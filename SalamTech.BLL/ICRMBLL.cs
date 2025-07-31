using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;
using SalamTech.DTO.CRM;

namespace SalamTech.BLL
{


    public interface ICRMBLL
    {
        Task<IResponse<List<GetInquryDTO>>> GetMainInqueries();
        Task<IResponse<List<GetInquryDTO>>> GetSubInqueries(int ParentID);
        Task<IResponse<OperationStatues>> CreateActivity(CreateActivitiesDTO createActivitiesDTO,int UserID);
        Task<IResponse<List<GetActivitiesDTO>>> GetActivitiesByUserID(int UserID,string lang);
        Task<IResponse<List<GetActivitiesDTO>>> GetAllActivities();
        Task<IResponse<OperationStatues>> CreateTicket(CreateTicketsDTO createTicketsDTO,int UserID);
        Task<IResponse<OperationStatues>> UpdateTicket(UpdateTicketsDTO updateTicketsDTO);
        Task<IResponse<List<GetTicketsDTO>>> GetTicketsByUserID(int UserID,string lang);
        Task<IResponse<List<GetTicketsDTO>>> GetTicketsByDoctorUserID(int UserID,string lang);
        Task<IResponse<GetTicketsDTO>> GetTicketsByID(int ID,string lang);
        Task<IResponse<List<GetTicketsDTO>>> GetAllTickets();
        Task<IResponse<GetActivitiesDTO>> GetActivitiesByID(int ID, string lang);
        Task<IResponse<List<GetTicketsDTO>>> GetTicketsByCreateUserID(int UserID, string lang);




    }
}
