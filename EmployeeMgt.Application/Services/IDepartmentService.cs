using EmployeeMgt.Application.DTO;
using EmployeeMgt.Application.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMgt.Application.Services
{
    public interface IDepartmentService
    {
        Task<ResponseDto> CreateDepartmentAsync(DepartmentDto dto);
        Task<ResponseDto> UpdateDepartmentAsync(DepartmentDto dto);
        Task<ResponseDto> DeleteDepartmentAsync(int id);
        Task<ResponseDto> GetDepartmentAsync(int id);
        Task<ResponseDto> GetAllDepartmentsAsync();

    }
}
