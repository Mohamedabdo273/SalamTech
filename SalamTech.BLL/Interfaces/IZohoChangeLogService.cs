using SalamTech.DTO.ZohoCRM;
using System.Threading.Tasks;

namespace SalamTech.BLL.Interfaces
{
    public interface IZohoChangeLogService
    {
        /// <summary>Push all ChangeLog records for a specific doctor to Zoho.</summary>
        Task<ZohoChangeLogPushResultDto> PushChangeLogByDoctorIdAsync(int doctorId, int statusId = 0);

        /// <summary>Push a single ChangeLog record to Zoho by its local ID.</summary>
        Task<bool> PushChangeLogByIdAsync(int changeLogId);

        /// <summary>Push all pending (Status=0) ChangeLog records to Zoho in batch.</summary>
        Task<ZohoChangeLogPushResultDto> PushPendingChangeLogsAsync(int skip = 0, int take = 50);

        /// <summary>Push ALL ChangeLog records to Zoho regardless of status.</summary>
        Task<ZohoChangeLogPushResultDto> PushAllChangeLogsAsync(int skip = 0, int take = 50);

        Task<string> RefreshAccessTokenAsync();

        /// <summary>Update ChangeLog_Details status from Zoho webhook (Approve/Reject actions).</summary>
        Task<UpdateChangeLogActionsResultDto> UpdateActionsFromZohoAsync(UpdateChangeLogActionsDto dto);

        /// <summary>Fetch Notification record from Zoho by ZohoId and update local ChangeLog_Details actions.</summary>
        Task<UpdateChangeLogActionsResultDto> UpdateActionsFromZohoByZohoIdAsync(string zohoId);
    }
}
