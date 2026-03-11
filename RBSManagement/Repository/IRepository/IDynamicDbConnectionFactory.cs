using RBSManagement.Models;
using System.Data;

namespace RBSManagement.Repository.IRepository
{

    public interface IDynamicDbConnectionFactory
    {
        IDbConnection CreateConnection(DbConnectionConfig config);
    }
}
