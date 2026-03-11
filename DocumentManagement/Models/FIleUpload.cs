using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagement.Models
{
    public class FIleUpload
    {
        #region Fields
        private IFormFile _formFile;
        #endregion

        #region properties
        public IFormFile FormFile
        {
            get { return _formFile; }
            set { _formFile = value; }
        }
        #endregion
    }
}
