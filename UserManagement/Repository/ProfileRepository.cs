
using AdminManagement.Models;
using CommonLibrary.Models;
using CommonLibrary.Repository.IRepository;
using Dapper;
using DbConnection;
using DbConnection.ContextHelper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Models;
using UserManagement.Repository.IRepository;

namespace UserManagement.Repository
{
    public  class ProfileRepository : IProfileRepository
    {
        private readonly AppSettings _appSettings;
        private readonly DatabaseContextReadOnly _dbConnection;
        private readonly IUsersRepository _usersRepository;
        private readonly IGetLogedInUserInfo _getLogedInUserInfo;
        private readonly IConfiguration _configuration;
        QueryResult queryResults = new();

        public ProfileRepository(IConfiguration configuration, DatabaseContextReadOnly dbConnection, IOptions<AppSettings> appSettings,
            IUsersRepository usersRepository, IGetLogedInUserInfo getLogedInUserInfo)
        {
            _dbConnection = dbConnection;
            _usersRepository = usersRepository;
            _getLogedInUserInfo = getLogedInUserInfo;
            _configuration = configuration;
            _appSettings = appSettings.Value;

        }


        /********************************************************************************************************************/
        public cp_users_profile get_users_profile(string User_id)
        {
            cp_users_profile usersProfile = new();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, User_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_users_profile_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                if (Resultset != null) 
                {
                    usersProfile.user_id = Resultset[0].USER_ID;
                    usersProfile.user_name = Resultset[0].USER_NAME;
                    usersProfile.first_name = Resultset[0].FIRST_NAME;
                    usersProfile.last_name = Resultset[0].LAST_NAME;
                    usersProfile.full_name = Resultset[0].FULL_NAME;
                    usersProfile.permanent_address = Resultset[0].PERMANENT_ADDRESS;
                    usersProfile.present_address = Resultset[0].PRESENT_ADDRESS;
                    usersProfile.phone_number = Resultset[0].PHONE_NUMBER;
                    usersProfile.fathers_name = Resultset[0].FATHERS_NAME;
                    usersProfile.mothers_name = Resultset[0].MOTHERS_NAME;
                    usersProfile.spouse_name = Resultset[0].SPOUSE_NAME;
                    usersProfile.emergency_contact_number = Resultset[0].EMERGENCY_CONTACT_NUMBER;
                    usersProfile.nid = Resultset[0].NID;
                    usersProfile.email = Resultset[0].EMAIL;
                    usersProfile.employee_id = Resultset[0].EMPLOYEE_ID;
                    usersProfile.lock_ends = Resultset[0].LOCKOUTEND;
                    usersProfile.locked = Resultset[0].LOCKOUT;
                    usersProfile.auth_status_id = Resultset[0].AUTH_STATUS_ID;
                    usersProfile.auth_1st_dt = Resultset[0].AUTH_1ST_DT;
                    usersProfile.auth_2nd_by = Resultset[0].AUTH_2ND_BY;
                    usersProfile.auth_2nd_dt = Resultset[0].AUTH_2ND_DT;
                    usersProfile.blood_group = Resultset[0].BLOOD_GROUP;
                    usersProfile.make_by = Resultset[0].MAKE_BY;
                    usersProfile.make_dt = Resultset[0].MAKE_DT;
                    if (!string.IsNullOrEmpty(usersProfile.user_name))
                    {
                        usersProfile.department_onfo = _usersRepository.get_user_department(usersProfile.user_id);
                        usersProfile.employee_designation = _usersRepository.get_user_designation(usersProfile.user_id);
                    }
                    
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return usersProfile;
        }

        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult createUpdateProfile(cp_users_profile usersProfile)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.user_id);
                param.Add("ppresent_address", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.present_address);
                param.Add("ppermanent_address", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.permanent_address);
                param.Add("pphone_number", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.phone_number);
                param.Add("pfathers_name", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.fathers_name);
                param.Add("pmothers_name", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.mothers_name);
                param.Add("pspouse_name", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.spouse_name);
                param.Add("pemergency_contact_number", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.emergency_contact_number);
                param.Add("pblood_group", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.blood_group);
                param.Add("pnid", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.nid);
                param.Add("pemployee_id", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.employee_id);
                param.Add("pauth_status_id", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.auth_status_id);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.make_by);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("pauth_1st_by", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.auth_1st_by);
                param.Add("pauth_1st_dt", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.auth_1st_dt);
                param.Add("pauth_2nd_by", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.auth_2nd_by);
                param.Add("pauth_2nd_dt", OracleDbType.Varchar2, ParameterDirection.Input, usersProfile.auth_2nd_dt);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.create_update_profile_info";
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
        public List<cp_users_profile> get_all_users_list(string User_id)
        {
            List<cp_users_profile> usersProfile = new();
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, User_id);
                param.Add("presult_set_cur", OracleDbType.RefCursor, ParameterDirection.Output);
                string query = _appSettings.DbPrefix + "CP_Admin.get_users_profile_info";
                var Resultset = _dbConnection.Db.Query(query, param, commandType: CommandType.StoredProcedure).ToList();

                if (Resultset != null)
                {
                    foreach (var item in Resultset)
                    {
                        cp_users_profile usersProfileResult = new();
                        usersProfileResult.user_id = item.USER_ID;
                        usersProfileResult.user_name = item.USER_NAME;
                        usersProfileResult.first_name = item.FIRST_NAME;
                        usersProfileResult.last_name = item.LAST_NAME;
                        usersProfileResult.full_name = item.FULL_NAME;
                        usersProfileResult.permanent_address = item.PERMANENT_ADDRESS;
                        usersProfileResult.present_address = item.PRESENT_ADDRESS;
                        usersProfileResult.phone_number = item.PHONE_NUMBER;
                        usersProfileResult.fathers_name = item.FATHERS_NAME;
                        usersProfileResult.mothers_name = item.MOTHERS_NAME;
                        usersProfileResult.spouse_name = item.SPOUSE_NAME;
                        usersProfileResult.emergency_contact_number = item.EMERGENCY_CONTACT_NUMBER;
                        usersProfileResult.nid = item.NID;
                        usersProfileResult.email = item.EMAIL;
                        usersProfileResult.employee_id = item.EMPLOYEE_ID;
                        usersProfileResult.lock_ends = item.LOCKOUTEND;
                        if (!string.IsNullOrEmpty(item.LOCKOUTEND) && item.LOCKOUT == 1)
                            usersProfileResult.locked = 1;
                        else if (!string.IsNullOrEmpty(item.LOCKOUTEND) && item.LOCKOUT == 0)
                            usersProfileResult.locked = 1;
                        else
                            usersProfileResult.locked = Convert.ToInt16(item.LOCKOUT);
                        usersProfileResult.auth_status_id = item.AUTH_STATUS_ID;
                        usersProfileResult.auth_1st_dt = item.AUTH_1ST_DT;
                        usersProfileResult.auth_2nd_by = item.AUTH_2ND_BY;
                        usersProfileResult.auth_2nd_dt = item.AUTH_2ND_DT;
                        usersProfileResult.blood_group = item.BLOOD_GROUP;
                        usersProfileResult.make_by = item.MAKE_BY;
                        usersProfileResult.make_dt = item.MAKE_DT;

                        usersProfile.Add(usersProfileResult);
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return usersProfile;
        }

        /********************************************************************************************************************/



        /********************************************************************************************************************/
        public QueryResult update_profile_image(string _image_queue_id, string _user_id)
        {
            try
            {
                var param = new OracleDynamicParameters();
                param.Add("pimage_queue_id", OracleDbType.Varchar2, ParameterDirection.Input, _image_queue_id);
                param.Add("puser_id", OracleDbType.Varchar2, ParameterDirection.Input, _user_id);
                param.Add("pmake_by", OracleDbType.Varchar2, ParameterDirection.Input, _getLogedInUserInfo.getLogedInUserInfo()._user_name);
                param.Add("pmake_dt", OracleDbType.Varchar2, ParameterDirection.Input, string.Empty);
                param.Add("perrmsg", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("pstatuscode", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                param.Add("presult", OracleDbType.Varchar2, ParameterDirection.Output, size: 32000);
                string query = _appSettings.DbPrefix + "CP_Admin.update_profile_image";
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


    }
}
