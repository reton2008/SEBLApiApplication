using System.Data;

namespace RBSManagement.Repository.IRepository
{

    public interface IReportExecutor
    {
        Task<IEnumerable<dynamic>> ExecuteAsync(
            IDbConnection connection,
            string query,
            Dictionary<string, object> parameters);
    }
}
