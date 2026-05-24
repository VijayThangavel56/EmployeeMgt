using EmployeeMgt.Application.DTO;
using EmployeeMgt.Application.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMgt.Application.Services
{
    public interface IEmployeeService
    {
        Task<EmployeeDto> GetEmployeeByIdAsync(int id);
        Task<ResponseDto> CreateEmployeeAsync(EmployeeDto createEmployeeDto);
        Task<ResponseDto> UpdateEmployeeAsync(EmployeeDto updateEmployeeDto);
        Task<ResponseDto> DeleteEmployeeAsync(int id);
        Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync();

    }
}
