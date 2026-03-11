using CommonLibrary.Models;
using DocumentManagement.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentManagement.Repository.IRepository
{
    public interface IUploadRepository
    {
        QueryResult profile_image_upload(IFormFile files,string module_id);

        QueryResult single_document_upload(IFormFile files,string module_id);

        QueryResult multiple_document_upload(List<IFormFile>  files, string module_id);

        byte[] get_profile_by_queue_id(string _queue_id, string _user_id);

        //Task<(byte[], string, string)> get_document_by_queue_id(string _queue_id, string _queue_id);

        QueryResult get_document_by_queue_id(string _queue_id, string sl_no, string _module_id);

        QueryResult delete_user_directory(string _module_id);

        List<cp_document_core_queue_reg> get_document_inofmations_by_id(string _queue_id, string sl_no);

    }
}
