using AdminManagement.Models;
using AdminManagement.Repository.IRepository;
using CommonLibrary.Constants;
using CommonLibrary.Models;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using DocumentManagement.Models;
using DocumentManagement.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Myrmec;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Net;
using CommonLibrary.Repository.IRepository;
using System.Drawing.Imaging;
using System.Drawing;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.IO;

namespace DocumentManagement.Repository
{
    public class UploadRepository : IUploadRepository
    {
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly IModuleRepository _moduleRepository;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;
        private readonly AppSettings _appSettings;
        private readonly IConfiguration _configuration;
        QueryResult queryResults = new();
        List<cp_document_upload_config> cp_Document_Upload_Config = new ();
        List<cp_document_core_queue_reg> _document_core_queue_reg_list = new();

        public UploadRepository(IConfiguration configuration, DatabaseContextReadOnly dbConnection, IOptions<AppSettings> appSettings,
            IModuleRepository moduleRepository, IGetLogedInUserInfo getLogedInUserInfo)
        {
            _dbConnection = dbConnection;
            _moduleRepository = moduleRepository;
            _getLogedInUserInfo = getLogedInUserInfo;
            _appSettings = appSettings.Value;
            _configuration = configuration;
        }


        /********************************************************************************************************************/
        public QueryResult profile_image_upload(IFormFile files, string module_id)
        {
            cp_document_core_queue_reg _document_core_queue_reg = new();

            if (files.Length > 0)
            {

                try
                {
                    string _queue_id = get_document_last_queue_id();
                    cp_Document_Upload_Config = _moduleRepository.getDocumentUploadConfigureList(module_id);
                    string _upload_document_name = string.Empty; string _document_url = string.Empty;
                    string local_upload_path = CreateDirectory(cp_Document_Upload_Config, "profile");
                    if (validateUploadedDocumnets(files))
                    {
                        if (!string.IsNullOrEmpty(files.FileName))
                        {
                            _upload_document_name = renameUploadedFileName(files);
                        }
                        else
                        {
                            _upload_document_name = "error" + Path.GetExtension(files.FileName);
                        }
                        using (FileStream filestream = System.IO.File.Create(local_upload_path + _upload_document_name))
                        {
                            files.CopyTo(filestream);
                            filestream.Flush();
                            _document_url = local_upload_path + _upload_document_name;
                        }

                        if (File.Exists(_document_url)) 
                        {
                            _document_core_queue_reg.module_id = module_id;
                            _document_core_queue_reg.queue_id = _queue_id;
                            _document_core_queue_reg.sl_no = 1;
                            _document_core_queue_reg.ftp_flag = "0";
                            _document_core_queue_reg.file_navigate_url = _document_url;
                            _document_core_queue_reg.remarks = string.Empty;
                            _document_core_queue_reg.file_nm = files.FileName;
                            _document_core_queue_reg.make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name;
                            queryResults = createUpdateDocumnetInformatin(_document_core_queue_reg);
                        }
                    }
                    else 
                    {
                        queryResults.error_msg = "Invalid document type. Please upload an image.";
                    }                    
                }
                catch (Exception ex)
                {
                    queryResults.error_msg = ex.ToString();
                }
                return queryResults;

            }
            else
            {
                queryResults.error_msg = "No image or document found to upload.";
            }

            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult multiple_document_upload(List<IFormFile> files, string module_id)
        {
            cp_document_core_queue_reg _document_core_queue_reg = new();
            if (files.Count > 0)
            {
                bool _direcoty_exist = false;
                int sl_no = 1;
                string _queue_id = get_document_last_queue_id();
                foreach (var _files in files) 
                {
                    cp_Document_Upload_Config = _moduleRepository.getDocumentUploadConfigureList(module_id);

                    if (cp_Document_Upload_Config[0].ftp_flag == "0")
                    {
                        queryResults = local_upload(_files, cp_Document_Upload_Config);
                        _direcoty_exist = File.Exists(queryResults.result_url);
                    }
                    else
                    {
                        queryResults = ftp_upload(_files, cp_Document_Upload_Config);
                        _direcoty_exist = DoesFtpDirectoryExist(queryResults.result_url, cp_Document_Upload_Config[0].ftp_user_nm, cp_Document_Upload_Config[0].ftp_password);
                    }

                    if (_direcoty_exist)
                    {
                        _document_core_queue_reg.module_id = module_id;
                        _document_core_queue_reg.queue_id = _queue_id;
                        _document_core_queue_reg.sl_no = sl_no;
                        _document_core_queue_reg.file_navigate_url = queryResults.result_url;
                        _document_core_queue_reg.remarks = string.Empty;
                        _document_core_queue_reg.file_nm = _files.FileName;
                        _document_core_queue_reg.ftp_flag = cp_Document_Upload_Config[0].ftp_flag;
                        _document_core_queue_reg.file_guid = queryResults.result_guid;
                        _document_core_queue_reg.make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name;
                        queryResults = createUpdateDocumnetInformatin(_document_core_queue_reg);
                        sl_no++;
                    }
                }               

            }
            else
            {
                queryResults.error_msg = "No image or document found to upload.";
            }
            return  queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult single_document_upload(IFormFile files, string module_id)
        {
            cp_document_core_queue_reg _document_core_queue_reg = new();

            if (files.Length > 0)
            {
                bool _direcoty_exist = false;
                string _queue_id = get_document_last_queue_id();
                cp_Document_Upload_Config =  _moduleRepository.getDocumentUploadConfigureList(module_id);

                if (cp_Document_Upload_Config[0].ftp_flag == "0")
                {
                    queryResults = local_upload(files, cp_Document_Upload_Config);
                    _direcoty_exist = File.Exists(queryResults.result_url);
                }
                else 
                {
                    queryResults = ftp_upload(files, cp_Document_Upload_Config);
                    _direcoty_exist = DoesFtpDirectoryExist(queryResults.result_url, cp_Document_Upload_Config[0].ftp_user_nm, cp_Document_Upload_Config[0].ftp_password);
                }

                if (_direcoty_exist)
                {
                    _document_core_queue_reg.module_id = module_id;
                    _document_core_queue_reg.queue_id = _queue_id;
                    _document_core_queue_reg.sl_no = 1;
                    _document_core_queue_reg.file_navigate_url = queryResults.result_url;
                    _document_core_queue_reg.remarks = string.Empty;
                    _document_core_queue_reg.file_nm = files.FileName;
                    _document_core_queue_reg.ftp_flag = cp_Document_Upload_Config[0].ftp_flag;
                    _document_core_queue_reg.file_guid = queryResults.result_guid;
                    _document_core_queue_reg.encrypt_flag = cp_Document_Upload_Config[0].encrypt_flag;
                    _document_core_queue_reg.make_by = _getLogedInUserInfo.getLogedInUserInfo()._user_name;
                    queryResults = createUpdateDocumnetInformatin(_document_core_queue_reg);
                }

            }
            else
            {
                queryResults.error_msg = "No image or document found to upload.";
            }

            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult local_upload(IFormFile files, List<cp_document_upload_config> document_configuration) 
        {

            try
            {
                if (validateUploadedDocumnets(files))
                {
                    string _upload_document_name = string.Empty;
                    string local_upload_path = string.Empty;
                    if (document_configuration[0].encrypt_flag == "0")
                        local_upload_path = CreateDirectory(document_configuration, string.Empty);
                    else
                        local_upload_path = CreateDownloadPathInLocal(document_configuration);

                    if (!string.IsNullOrEmpty(files.FileName))
                    {
                        _upload_document_name = renameUploadedFileName(files);
                    }
                    else
                    {
                        _upload_document_name = "error" + Path.GetExtension(files.FileName);
                    }

                    using (FileStream filestream = System.IO.File.Create(local_upload_path + _upload_document_name))
                    {
                        files.CopyTo(filestream);
                        filestream.Flush();
                        queryResults.result_url = local_upload_path + _upload_document_name;
                    }
                    if (document_configuration[0].encrypt_flag == "1")
                    {
                        string gui_id = Guid.NewGuid().ToString();
                        string _encryption_key = gui_id + files.FileName;
                        string _uploaded_file_path = queryResults.result_url;
                        string _encrypted_file_path = local_upload_path + _upload_document_name.Split('.')[0] + ".czb";
                        Encrypt(_uploaded_file_path, _encrypted_file_path, _encryption_key);
                        // Delete the file
                        File.Delete(_uploaded_file_path);
                        queryResults.result_guid = gui_id;
                        queryResults.result_url = _encrypted_file_path;
                    }

                }
                else
                {
                    queryResults.error_msg = "Invalid document type. Please upload an Image or Document files.";
                }                   
            }
            catch (Exception ex)
            {
                queryResults.error_msg = ex.ToString();
            }
            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult ftp_upload(IFormFile files, List<cp_document_upload_config> document_configuration)
        {
            
            string ftp_user_name = document_configuration[0].ftp_user_nm;
            string ftp_user_pass = document_configuration[0].ftp_password;

            try
            {
                if (validateUploadedDocumnets(files))
                {
                    Stream stream = null;
                    // Check & Create FTP Directory
                    string _upload_document_name = string.Empty;
                    string _upload_path = string.Empty;
                    string _guid = string.Empty;
                    string ftp_url = CreateDirectory(document_configuration, string.Empty);

                    // Rename documents
                    if (!string.IsNullOrEmpty(files.FileName))
                    {
                        _upload_document_name = renameUploadedFileName(files);
                    }
                    else
                    {
                        _upload_document_name = "error" + Path.GetExtension(files.FileName);
                    }

                    //Encryption
                    if (document_configuration[0].encrypt_flag == "1")
                    {
                        queryResults = local_upload(files, document_configuration);
                        string _file_name = queryResults.result_url.Split("/").Last();
                        _upload_path = ftp_url + _file_name;
                        stream = FileToStram(queryResults.result_url);
                    }
                    else 
                    {
                        _upload_path = ftp_url + _upload_document_name;
                        stream = files.OpenReadStream();
                    }
                    //Create an FtpWebRequest
                    var request = (FtpWebRequest)WebRequest.Create(_upload_path);

                    //Set the method to UploadFile
                    request.Method = WebRequestMethods.Ftp.UploadFile;

                    //Set the NetworkCredentials
                    request.Credentials = new NetworkCredential(ftp_user_name, ftp_user_pass);

                    //Set buffer length to any value you find appropriate for your use case
                    byte[] buffer = new byte[10024];
                    byte[] fileContents;

                    //Copy everything to the 'fileContents' byte array
                    using (var ms = new MemoryStream())
                    {
                        int read;
                        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            ms.Write(buffer, 0, read);
                        }
                        fileContents = ms.ToArray();
                    }

                    //Upload the 'fileContents' byte array 
                    using (Stream requestStream = request.GetRequestStream())
                    {
                        requestStream.Write(fileContents, 0, fileContents.Length);
                    }

                    //Get the response
                    // Some proper handling is needed
                    var response = (FtpWebResponse)request.GetResponse();
                    queryResults.result_url = _upload_path;
                }
                else 
                {
                    queryResults.error_msg = "Invalid document type. Please upload an Image or Document files.";
                }
                    
            }
            catch (Exception ex)
            {
                queryResults.error_msg = ex.ToString();
            }
            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public byte[] get_profile_by_queue_id(string _queue_id, string _user_id)
        {
            _document_core_queue_reg_list = get_document_list_by_queue_id(_queue_id, string.Empty, _user_id);
            foreach (var queue_reg_list in _document_core_queue_reg_list)
            {
                string filePath = queue_reg_list.file_navigate_url;
                using (FileStream fileStream = new FileStream(filePath, FileMode.Open))
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        fileStream.CopyTo(memoryStream);
                        Bitmap image = new Bitmap(1, 1);
                        image.Save(memoryStream, ImageFormat.Jpeg);

                        byte[] byteImage = memoryStream.ToArray();                        
                        return byteImage;
                    }
                }
            }
            return null;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public List<cp_document_core_queue_reg> get_document_inofmations_by_id(string _document_queue_id,string sl_no) 
        {
            cp_document_core_queue_reg _document_core_queue_reg = new();
            List<cp_document_core_queue_reg> _document_core_queue_reg_list2 = new();

            _document_core_queue_reg_list = get_document_list_by_queue_id(_document_queue_id, sl_no, string.Empty);
            foreach (var result in _document_core_queue_reg_list) 
            {
                _document_core_queue_reg.module_id = result.module_id;
                _document_core_queue_reg.queue_id = result.queue_id;
                _document_core_queue_reg.sl_no = result.sl_no;
                _document_core_queue_reg.remarks = result.remarks;
                _document_core_queue_reg.file_nm = result.file_nm;
                _document_core_queue_reg_list2.Add(_document_core_queue_reg);
            }

            return _document_core_queue_reg_list2;
        }
        /********************************************************************************************************************/
       
        
        //public async Task<(byte[], string, string)> get_document_by_queue_id(string _queue_id)
        //{
        //    _document_core_queue_reg_list = get_document_list_by_queue_id(_queue_id);
        //    foreach (var queue_reg_list in _document_core_queue_reg_list)
        //    {
        //        try
        //        {
        //            var _GetFilePath = queue_reg_list.file_navigate_url;
        //            var _document_name = queue_reg_list.file_nm;
        //            var provider = new FileExtensionContentTypeProvider();
        //            if (!provider.TryGetContentType(_GetFilePath, out var _ContentType))
        //            {
        //                _ContentType = "application/octet-stream";
        //            }
        //            var _ReadAllBytesAsync = await File.ReadAllBytesAsync(_GetFilePath);
        //            return (_ReadAllBytesAsync, _ContentType, _document_name);
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }
        //    }
        //    return (null, null, null);
        //}


        /********************************************************************************************************************/
        public QueryResult get_document_by_queue_id(string _queue_id,string sl_no, string _module_id)
        {
            _document_core_queue_reg_list = get_document_list_by_queue_id(_queue_id, sl_no, string.Empty);
            cp_Document_Upload_Config = _moduleRepository.getDocumentUploadConfigureList(_module_id);

            if (_document_core_queue_reg_list[0].ftp_flag == "0")
            {
                queryResults = dowload_documents_from_local(_queue_id, sl_no, cp_Document_Upload_Config);
            }
            else
            {
                queryResults = dowload_documents_from_ftp(_queue_id, sl_no, cp_Document_Upload_Config);
            }

            return queryResults;
        }
        /********************************************************************************************************************/


        /********************************************************************************************************************/
        public QueryResult dowload_documents_from_local(string _queue_id, string sl_no, List<cp_document_upload_config> cp_Document_Upload_Config) 
        {
            try
            {
                /* Ftp Configuration Loading & local directory creation */
                string local_upload_path = CreateDownloadPathInLocal(cp_Document_Upload_Config);

                /* Uploaded document information loading */
                _document_core_queue_reg_list = get_document_list_by_queue_id(_queue_id, sl_no, string.Empty);
                string _doc_url = _document_core_queue_reg_list[0].file_navigate_url;
                string _file_name = _document_core_queue_reg_list[0].file_nm;
                string _dwnld_url = local_upload_path + _file_name;
                if(cp_Document_Upload_Config[0].encrypt_flag == "1")
                {
                    string encryption_key = _document_core_queue_reg_list[0].file_guid + _document_core_queue_reg_list[0].file_nm;
                    Decrypt(_doc_url, _dwnld_url, encryption_key);
                }
                else 
                {
                    FileWebRequest request = (FileWebRequest)WebRequest.Create(_doc_url);
                    request.Method = WebRequestMethods.Ftp.DownloadFile;
                    using (Stream ftpStream = request.GetResponse().GetResponseStream())
                    using (Stream fileStream = File.Create(_dwnld_url))
                    {
                        byte[] buffer = new byte[10240];
                        int read;
                        while ((read = ftpStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fileStream.Write(buffer, 0, read);
                        }
                    }
                }
                
                queryResults.result_url = _dwnld_url;
            }
            catch (Exception ex)
            {
                queryResults.error_msg = ex.Message;
            }

            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult dowload_documents_from_ftp(string _queue_id, string sl_no, List<cp_document_upload_config> cp_Document_Upload_Config)
        {
            try
            {
                string _dwnld_url = string.Empty;
                /* Ftp Configuration Loading & local directory creation */
                string user_name = cp_Document_Upload_Config[0].ftp_user_nm;
                string pass_word = cp_Document_Upload_Config[0].ftp_password;
                string local_upload_path = CreateDownloadPathInLocal(cp_Document_Upload_Config);

                /* Uploaded document information loading */
                _document_core_queue_reg_list = get_document_list_by_queue_id(_queue_id, sl_no, string.Empty);
                string _doc_url = _document_core_queue_reg_list[0].file_navigate_url;
                string _file_name = _document_core_queue_reg_list[0].file_nm;
                if (cp_Document_Upload_Config[0].encrypt_flag == "1")
                {
                    string _encrypted_file_name = _doc_url.Split('/').Last();
                    _dwnld_url = local_upload_path + _encrypted_file_name;
                }
                else 
                {
                   _dwnld_url = local_upload_path + _file_name;
                }

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(_doc_url);
                request.Credentials = new NetworkCredential(user_name, pass_word);
                request.Method = WebRequestMethods.Ftp.DownloadFile;

                using (Stream ftpStream = request.GetResponse().GetResponseStream())
                using (Stream fileStream = File.Create(_dwnld_url))
                {
                    byte[] buffer = new byte[10240];
                    int read;
                    while ((read = ftpStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        fileStream.Write(buffer, 0, read);
                    }
                }
                if (cp_Document_Upload_Config[0].encrypt_flag == "1")
                {
                    _doc_url = _dwnld_url;
                    _dwnld_url = local_upload_path + _file_name;
                    string encryption_key = _document_core_queue_reg_list[0].file_guid + _document_core_queue_reg_list[0].file_nm;
                    Decrypt(_doc_url, _dwnld_url, encryption_key);
                }
                    queryResults.result_url = _dwnld_url;
            }
            catch(Exception ex) 
            {
                queryResults.error_msg = ex.Message;
            }
            return queryResults;
        }
        /********************************************************************************************************************/



        //******************************************************************************************************************
        ///                                  Save Uploaded Document Infomration                                           //
        //******************************************************************************************************************



        /********************************************************************************************************************/
        public QueryResult createUpdateDocumnetInformatin(cp_document_core_queue_reg  _documnet_info)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pmodule_id", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.module_id);
                param.Add("pqueue_id", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.queue_id);
                param.Add("psl_no", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.sl_no);
                param.Add("premarks", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.remarks);
                param.Add("pfile_navigate_url", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.file_navigate_url);
                param.Add("pfile_nm", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.file_nm);
                param.Add("pfolder_location", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.folder_location);
                param.Add("pstatus_id", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.status_id);
                param.Add("pfile_guid", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.file_guid);
                param.Add("pftp_flag", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.ftp_flag);
                param.Add("pencrypt_flag", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.encrypt_flag);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, GlobalConstants.c_auth_status_unauthorized);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.make_by);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.make_dt);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.auth_1st_dt); //Convert.ToDateTime(branchInfo.auth_1st_dt.ToString(), CultureInfo.InvariantCulture)); 
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, _documnet_info.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.create_update_documnet_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                queryResults.error_msg = param.Get<string>("perrmsg");
                queryResults.status_code = param.Get<string>("pstatuscode");
                queryResults.result_id = param.Get<string>("presult");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public string get_document_last_queue_id() 
        {
            string result_id = string.Empty;
            var param = new OracleDynamicParameters();
            param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
            string query = _appSettings.DbPrefix + "CP_Admin.get_document_last_queue_id";
            var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();
            result_id = param.Get<string>("presult");
            return result_id;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public List<cp_document_core_queue_reg> get_document_list_by_queue_id(string _document_queue_id, string sl_no, string _user_id) 
        {
            List<cp_document_core_queue_reg> _document_core_queue_reg_List2 = new List<cp_document_core_queue_reg>();

            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pqueue_id", OracleDbType.Varchar2, ParameterDirection.Input, _document_queue_id);
                param.Add("psl_no", OracleDbType.Varchar2, ParameterDirection.Input, sl_no);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, _user_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_document_list_by_queue_id";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                foreach (var result in Resultset)
                {
                    cp_document_core_queue_reg _doc_info = new cp_document_core_queue_reg();
                    _doc_info.module_id = result.MODULE_ID;
                    _doc_info.queue_id = result.QUEUE_ID;
                    _doc_info.sl_no = Convert.ToInt32(result.SL_NO);
                    _doc_info.remarks = result.REMARKS;
                    _doc_info.file_navigate_url = result.FILE_NAVIGATE_URL;
                    _doc_info.file_nm = result.FILE_NM;
                    _doc_info.folder_location = result.FOLDER_LOCATION;
                    _doc_info.status_id = result.STATUS_ID;
                    _doc_info.file_guid = result.FILE_GUID;
                    _doc_info.ftp_flag = result.FTP_FLAG;
                    _doc_info.encrypt_flag = result.ENCRYPT_FLAG;
                    _doc_info.auth_status_id = result.AUTH_STATUS_ID;
                    _doc_info.make_by = result.MAKE_BY;
                    _doc_info.make_dt =result.MAKE_DT;
                    _doc_info.auth_1st_by = result.AUTH_1ST_BY;
                    _doc_info.auth_1st_dt = result.AUTH_1ST_DT;
                    _doc_info.auth_2nd_by = result.AUTH_2ND_BY;
                    _doc_info.auth_2nd_dt = result.AUTH_2ND_DT;
                    _document_core_queue_reg_List2.Add(_doc_info);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _document_core_queue_reg_List2;
        }

        /********************************************************************************************************************/



        //******************************************************************************************************************
        ///                      Document Uplaod Configuration, validation , Encryption & Decryption                      //
        //******************************************************************************************************************
        
        
        #region Document Uplaod Configuration Start


        /********************************************************************************************************************/
        public bool DoesFtpDirectoryExist(string ftpUrl, string ftp_user_name, string ftp_user_pass)
        {
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                request.Credentials = new NetworkCredential(ftp_user_name, ftp_user_pass);
                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                return true;
            }
            catch (WebException ex)
            {
                return false;
            }
        }
        /********************************************************************************************************************/

        

        /********************************************************************************************************************/
        public void CreateCheckFtpDirectoryExist(string ftp_url, string ftp_user_name, string ftp_user_pass)
        {
            bool isExist = DoesFtpDirectoryExist(ftp_url, ftp_user_name, ftp_user_pass);
            if (!isExist)
            {
                WebRequest ftpRequest = WebRequest.Create(ftp_url);
                ftpRequest.Method = WebRequestMethods.Ftp.MakeDirectory;
                ftpRequest.Credentials = new NetworkCredential(ftp_user_name, ftp_user_pass);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                WebResponse response = ftpRequest.GetResponse();
            }
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult delete_user_directory(string _module_id)
        {
            cp_Document_Upload_Config = _moduleRepository.getDocumentUploadConfigureList(_module_id);
            string user_name = _getLogedInUserInfo.getLogedInUserInfo()._user_name;
            string local_dowanlod_path = cp_Document_Upload_Config[0].local_decrypt_filepath;
            string folder_name = cp_Document_Upload_Config[0].ftp_folder_nm;
            string _local_url = local_dowanlod_path + @"/" + folder_name + @"/" + user_name + @"/";            

            //foreach (DirectoryInfo dir in di.GetDirectories())
            //{
            //    dir.Delete(true);
            //}
            if (Directory.Exists(_local_url))
            {
                System.IO.DirectoryInfo di = new DirectoryInfo(_local_url);
                if (di.GetFiles().Count() > 0)
                {
                    foreach (FileInfo file in di.GetFiles())
                    {
                        file.Delete();
                    }
                }
                Directory.Delete(_local_url);
                queryResults.status_code = "1";
            }
            else
            {
                queryResults.result_url = "Directory not exits";
            }
            return queryResults;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public string CreateDownloadPathInLocal(List<cp_document_upload_config> cp_Document_Upload_Config) 
        {
            string user_name = _getLogedInUserInfo.getLogedInUserInfo()._user_name;
            string local_dowanlod_path = cp_Document_Upload_Config[0].local_decrypt_filepath;
            string folder_name = cp_Document_Upload_Config[0].ftp_folder_nm;
            string _local_url = local_dowanlod_path + @"/" + folder_name + @"/" + user_name + @"/";
            if (!Directory.Exists(_local_url))
            {
                Directory.CreateDirectory(_local_url);
            }
            return _local_url;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public string CreateDirectory(List<cp_document_upload_config> document_configuration, string menual_path)
        {
            string ftp_url = document_configuration[0].ftp_location.ToString();
            string upload_path = document_configuration[0].save_filepath.ToString();
            string upload_folder_name = document_configuration[0].ftp_folder_nm.ToString();
            string date_to_string = DateTime.Now.ToString("ddMMyyyy");
            if (string.IsNullOrEmpty(menual_path))
            {
                if (cp_Document_Upload_Config[0].ftp_flag == "1")
                {
                    string upload_path_simplefy = upload_path.Split(@"\").Last();
                    string[] pathList = upload_path_simplefy.Split("/");
                    foreach (string pathLists in pathList)
                    {
                        if (!string.IsNullOrEmpty(pathLists))
                        {
                            ftp_url = ftp_url + @"/" + pathLists;
                            CreateCheckFtpDirectoryExist(ftp_url, document_configuration[0].ftp_user_nm, document_configuration[0].ftp_password);
                        }
                    }
                    if (!string.IsNullOrEmpty(upload_path))
                    {
                        ftp_url = ftp_url + @"/" + upload_folder_name;
                        CreateCheckFtpDirectoryExist(ftp_url, document_configuration[0].ftp_user_nm, document_configuration[0].ftp_password);
                    }
                    ftp_url = ftp_url + @"/" + date_to_string + @"/";
                    CreateCheckFtpDirectoryExist(ftp_url, document_configuration[0].ftp_user_nm, document_configuration[0].ftp_password);
                }
                else
                {
                    upload_path = upload_path + upload_folder_name + @"/" + date_to_string + @"/";
                    if (!Directory.Exists(upload_path))
                    {
                        Directory.CreateDirectory(upload_path);
                    }
                    return upload_path;
                }
            }
            else 
            {
                upload_path = upload_path + upload_folder_name + @"/" + menual_path + @"/" + date_to_string + @"/";
                if (!Directory.Exists(upload_path))
                {
                    Directory.CreateDirectory(upload_path);
                }
                return upload_path;
            }         
            

            return ftp_url;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public string renameUploadedFileName(IFormFile files)
        {
            
           // string _doc_extension = Path.GetExtension(files.FileName);
            string _file_name = Path.GetFileName(files.FileName);
            string _date_to_string = DateTime.Now.ToString("ddMMyyyyhhmmss");
            string _document_name = _date_to_string + "_" +_file_name;
            return _document_name; 
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public bool validateUploadedDocumnets(IFormFile files)
        {
            var sniffer = new Sniffer();
            var supportedFiles = new List<Record>
                {
                    new Record("doc,xls,ppt", "D0 CF 11 E0 A1 B1 1A E1"),
                    new Record("docx,xlsx,pptx", "50 4B 03 04"),
                    new Record("jpg,jpeg", "ff,d8,ff,db"),
                    new Record("jpg,jpeg","FF D8 FF E0 ?? ?? 4A 46 49 46 00 01"),
                    new Record("jpg,jpeg","FF D8 FF E1 ?? ?? 45 78 69 66 00 00"),
                    new Record("png", "89 50 4E 47 0D 0A 1A 0A"),
                    new Record("pdf", "25 50 44 46"),
                    new Record("gif", "47 49 46 38 39 61")
                };
            sniffer.Populate(supportedFiles);

            byte[] fileHead = ReadFileHead(files);
            var results = sniffer.Match(fileHead);
            string _doc_extension = Path.GetExtension(files.FileName).Substring(1).ToLower();
            bool _validate_extension = results.Contains(_doc_extension);

            return _validate_extension;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        private static byte[] ReadFileHead(IFormFile file)
        {
            using var fs = new BinaryReader(file.OpenReadStream());
            var bytes = new byte[20];
            fs.Read(bytes, 0, 20);
            return bytes;
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public static void Encrypt(string inputFilePath, string outputfilePath, string EncryptionKey)
        {
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (FileStream fs = new FileStream(outputfilePath, FileMode.Create))
                {
                    using (CryptoStream cs = new CryptoStream(fs, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        FileStream fsIn = new FileStream(inputFilePath, FileMode.Open);
                        int data;
                        while ((data = fsIn.ReadByte()) != -1)
                        {
                            cs.WriteByte((byte)data);
                        }
                        fsIn.Close();
                    }

                }
            }
        }
        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public void Decrypt(string inputFilePath, string outputfilePath, string EncryptionKey)
        {
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (FileStream fs = new FileStream(inputFilePath, FileMode.Open))
                {
                    using (CryptoStream cs = new CryptoStream(fs, encryptor.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        using (FileStream fsOut = new FileStream(outputfilePath, FileMode.Create))
                        {
                            int data;
                            while ((data = cs.ReadByte()) != -1)
                            {
                                fsOut.WriteByte((byte)data);
                            }
                        }
                    }
                }
            }

        }
        /********************************************************************************************************************/
       
        
        /********************************************************************************************************************/
        public static Stream FileToStram(string TargetFile)
        {
            WebClient MyWebClient = new WebClient();
            byte[] BytesFile = MyWebClient.DownloadData(TargetFile);

            MemoryStream iStream = new MemoryStream(BytesFile);

            return iStream;
        }
        /********************************************************************************************************************/

        #endregion Document Uplaod Configuration ends
    }
}
