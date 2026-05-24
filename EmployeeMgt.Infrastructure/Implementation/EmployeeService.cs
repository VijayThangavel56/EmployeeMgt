using EmployeeMgt.Application.DTO;
using EmployeeMgt.Application.Helper;
using EmployeeMgt.Application.Services;
using EmployeeMgt.Domain.Entites;
using EmployeeMgt.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeMgt.Infrastructure.Implementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWorks _unitOfWorks;

        public EmployeeService(IUnitOfWorks unitOfWorks)
        {
            _unitOfWorks = unitOfWorks;
        }

        public async Task<ResponseDto> CreateEmployeeAsync(EmployeeDto model)
        {
            if (model == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Success = false,
                    Messages = "Invalid employee data."
                };
            }

            var empCount = await _unitOfWorks.Employees.CountAsync();

            var employee = new Employee
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Phone = model.Phone,
                DepartmentId = model.DepartmentId,
                CompanyId = model.CompanyId,
                Salary = model.Salary,
                HireDate = model.HireDate == default ? DateTime.UtcNow : model.HireDate,
                IsActive = model.IsActive,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow,
                EmployeeId = "EMP" + (empCount + 1).ToString("D4") // e.g., EMP0001
            };

            await _unitOfWorks.Employees.AddAsync(employee);
            await _unitOfWorks.SaveChangesAsync();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Messages = "Employee created successfully."
            };
        }

        public async Task<ResponseDto> UpdateEmployeeAsync(EmployeeDto emp)
        {
            var employee = await _unitOfWorks.Employees.GetByIdAsync(emp.Id);
            if (employee == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Success = false,
                    Messages = "Employee not found."
                };
            }

            employee.FirstName = emp.FirstName;
            employee.LastName = emp.LastName;
            employee.Email = emp.Email;
            employee.Phone = emp.Phone;
            employee.DepartmentId = emp.DepartmentId;
            employee.Salary = emp.Salary;
            employee.HireDate = emp.HireDate;
            employee.IsActive = emp.IsActive;

            _unitOfWorks.Employees.Update(employee);
            await _unitOfWorks.SaveChangesAsync();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Messages = "Employee updated successfully."
            };
        }

        public async Task<ResponseDto> DeleteEmployeeAsync(int id)
        {
            var employee = await _unitOfWorks.Employees.GetByIdAsync(id);
            if (employee == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Success = false,
                    Messages = "Employee not found."
                };
            }

            _unitOfWorks.Employees.Delete(employee);
            await _unitOfWorks.SaveChangesAsync();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Messages = "Employee deleted successfully."
            };
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
        {
            var employees = await _unitOfWorks.Employees.GetAllAsync();
            return employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                EmployeeId = e.EmployeeId,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                DepartmentId = e.DepartmentId,
                Salary = e.Salary,
                HireDate = e.HireDate,
                IsActive = e.IsActive
            });
        }

        public async Task<EmployeeDto> GetEmployeeByIdAsync(int id)
        {
            var employee = await _unitOfWorks.Employees.GetByIdAsync(id);
            if (employee == null) return null;

            return new EmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Phone = employee.Phone,
                DepartmentId = employee.DepartmentId,
                CompanyId = employee.CompanyId,
                Salary = employee.Salary,
                HireDate = employee.HireDate,
                IsActive = employee.IsActive
            };
        }
    }
}
