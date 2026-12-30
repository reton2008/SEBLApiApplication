using LoanDashboard.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanDashboard.Repository.IRepository
{
    public interface ILoanDashBoard
    {
        //Task<List<LoanDashBoardDto>> GetLoanDashboardChartData(string branchId, string transDate);
        Task<LoanDashboardResponseDto> GetLoanDashboardChartData(string branchId,string transDate);
        Task<IEnumerable<TopOverdueClientModel>> GetTopOverdueClientsAsync(string? branchId, string transDate, string topNo);
        Task<IEnumerable<TopBranchWithHighestOverdueModel>> GetTopBranchWithHighestOverdueAsync( string transDate, string topNo);
        Task<IEnumerable<ClientListHavingOverdueModel>> GetBranchWiseClientListHavingOverdue(string transDate, string branchId);
        Task<IEnumerable<RescheduledClientListHavingOverdueModel>> GetBranchWiseRescheduledClientListHavingOverdue(string transDate, string branchId, int overdueFlag, int unclassifiedFlag);
        Task<IEnumerable<RecoveryPositionModel>> GetBranchWiseRecoveryPosition(string transDate, string branchId, int? optionFlag);
        Task<IEnumerable<BranchWiseSuspensePositionModel>> GetBranchWiseSuspensePosition(string transDate,string branchId, int? optionFlag);

        Task<IEnumerable<LoanDisbursementPositionModel>> GetLoanDisbursementPosition(string transDate, string branchId);
    }
}
