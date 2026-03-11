using RBSManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RBSManagement.Repository.IRepository
{
    public interface IMultiDbReportExecutor
    {
        Task<ReportDataResponse> ExecuteExternalReportAsync(
            int menuId,
            string parametersJson,
            string userId,
            int pageNumber,
            int pageSize,
            string sortColumn,
            string sortDirection);
    }
}
