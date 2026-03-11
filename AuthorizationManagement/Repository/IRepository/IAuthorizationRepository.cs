using AuthorizationManagement.Models;
using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthorizationManagement.Repository.IRepository
{
    public interface IAuthorizationRepository
    {
        QueryResult CreateAuthorizationLog(object obj, QueryResult queryResult);

        QueryResult CreateAuthorizationLog(string _module_id, Guid _queue_id, string _menu_id, string _table_name, string _table_rowid,
            string _column_name, string _data_type, string _old_value, string _new_value, string _remarks, string _action_status,
            int _primary_table_flag, string _log_status, string _reason_decline, QueryResult queryResult);

        QueryResult get_rowid_by_table_name_column(string _table_name, string _column_name,string _column_value);

        QueryResult get_rowid_by_table_name_multi_column(string _table_name, string _column_name1, string _column_value1, string _column_name2, string _column_value2);

        List<cp_authorization_table_attribute> get_table_data_by_table_name_column(string _table_name, string _column_name, string _column_value);

        string get_single_column_by_table_name_column(string _table_name, string _column_name, string _column_value, string _returned_column_name);
        //cp_authorization_table_attribute get_table_data_by_queue_id(string _table_name, string _column_name, string _column_value);

        List<object> get_unauthorized_menu_list(string _module_id, string _user_id);

        List<object> get_unauthorized_data_list(string _module_id, string _menu_id);

        object get_unauthorized_data(string _queue_id);

        QueryResult authorization_decline_by_queue_id(cp_authorization_log _athorization_log);
    }
}
