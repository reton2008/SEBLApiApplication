using AdminManagement.Models;
using CommonLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Repository.IRepository
{
    public interface IDepartmentRepository
    {
        List<cp_department_info> getDepartmentByName(string name);

        List<cp_department_info> getDepartmentByID(string id);

        List<cp_department_info> getDepartmentList();

        QueryResult createUpdateDepartment(cp_department_info departmentInfo);

        QueryResult deleteDepartById(string id);

        QueryResult deleteDepartByName(string name);
    }
}
