
using AdminManagement.Models;
using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Models;

namespace UserManagement.Repository.IRepository
{
    public interface IProfileRepository
    {
        // get users profile
        cp_users_profile get_users_profile(string user_id);

        List<cp_users_profile> get_all_users_list(string user_id);

        // create and update profile information
        QueryResult createUpdateProfile(cp_users_profile usersProfile);

        QueryResult update_profile_image(string _image_queue_id,string _user_id);

    }
}
