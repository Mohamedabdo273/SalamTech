using SalamTech.DTO.ZohoCRM;
using System.Threading.Tasks;

namespace SalamTech.BLL.Interfaces
{
    public interface IZohoQandAService
    {
        /// <summary>Push (insert or update) a QandA record to Zoho CustomModule15 by local QandA id.</summary>
        Task<ZohoQandAPushResultDto> PushQandAByIdAsync(int qandAId);

        /// <summary>
        /// Search Zoho CustomModule15 for a record by local QandA_ID,
        /// then update Doctor_Answer and Has_Doctor_Response on that record.
        /// </summary>
        Task<ZohoQandAPushResultDto> UpdateDoctorAnswerInZohoAsync(int qandAId);
    }
}
