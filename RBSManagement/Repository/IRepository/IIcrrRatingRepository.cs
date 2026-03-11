using CommonLibrary.Models;
using RBSManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Repository.IRepository
{
    public interface IIcrrRatingRepository
    {
        List<icrr_npl_status_info> getNplStatusInfoList();
        List<get_icrr_rating_info> getIcrrRatingInfo();
        QueryResult createIcrrRating(icrr_rating_info icrrRatingInfo);
        QueryResult UpdateIcrrRating(icrr_rating_info model);
        QueryResult DeleteIcrrRating(decimal id);

    }
}
