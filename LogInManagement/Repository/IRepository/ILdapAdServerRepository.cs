using LogInManagement.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogInManagement.Repository.IRepository
{
    public interface ILdapAdServerRepository
    {
        Task<ADUsers?> Login(string userName, string password);

        Task<ADUsers?> searchUserFromAd(string userName);
    }
}
