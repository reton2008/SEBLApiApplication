using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary.Repository.IRepository
{
    public interface IApiSecurityRepository
    {
        string addingSaltString(string strings);
    }
}
