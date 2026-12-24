using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.Accounting;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IAccountingBLL
    {
        Task<IResponse<OperationStatues>> CreateExpenseAsync(CreateExpenseDto dto, int userId, string lang = "ar");
        Task<IResponse<List<GetExpenseDto>>> GetExpensesAsync(int healthEntityId, string lang = "ar");
        Task<IResponse<GetCashReceiptDto>> CreateCashReceiptAsync(CreateCashReceiptDto dto, int userId, string lang);
        Task<IResponse<List<GetCashReceiptDto>>> GetCashReceiptsAsync(GetCashReceiptsRequestDto request, int userId, string lang);
        Task<IResponse<OperationStatues>> DeleteCashReceiptAsync(int id, int userId, string lang);
        Task<IResponse<GetFinancialSummaryDto>> GetFinancialSummaryAsync(GetFinancialSummaryRequestDto request);
        Task<List<GetFinancialSummaryDto>> CalculateFinancialSummariesAsync(IList<int> healthEntityIds, int month, int year);
    }
}
