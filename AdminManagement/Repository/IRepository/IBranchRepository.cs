using AdminManagement.Models;
using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Repository.IRepository
{
    public interface IBranchRepository
    {
        List<cp_branch_info> getBranchByName(string name);

        List<cp_branch_info> getBranchByID(string id);

        List<cp_branch_info> getBranchList();

        QueryResult createUpdateBranch(cp_branch_info branchInfo);

        QueryResult deleteBranchById(string id, string makeBy);

        QueryResult deleteBranchByName(string name, string makeBy);
    }
}
