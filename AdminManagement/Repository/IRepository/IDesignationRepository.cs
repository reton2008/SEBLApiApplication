using AdminManagement.Models;
using CommonLibrary.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminManagement.Repository.IRepository
{
    public interface IDesignationRepository
    {
        List<cp_employee_designation> getDesignationByName(string name);

        List<cp_employee_designation> getDesignationByID(string id);

        List<cp_employee_designation> getDesignationList();

        QueryResult createUpdateDesignation(cp_employee_designation designationInfo);

        QueryResult deleteDesignationById(string id, string make_by);

        QueryResult deleteDesignationByName(string name, string make_by);
    }
}
