using EmployeeMgt.Application.DTO;
using EmployeeMgt.Application.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMgt.Application.Services
{
    public interface ICompanyService
    {
        Task<ResponseDto> GetAllCompaniesAsync();
        Task<ResponseDto> GetCompaniesAsync(int companyId);
        Task<ResponseDto> AddCompanyAsyn(CompanyDto companyDto);
        Task<ResponseDto> UpdateCompanyAsync(CompanyDto companyDto);
        Task<ResponseDto> DeleteCompanyAsync(int companyId);
        Task<ResponseDto> EnableDisableCompany(int companyId, bool isActive);
    }
}
