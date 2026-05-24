using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMgt.Application.Services
{
    public interface IDropDownService
    {
            Task<Dictionary<int,string>> GetDepartments();
            Task<Dictionary<int,string>> GetCompanies();
    }
}
