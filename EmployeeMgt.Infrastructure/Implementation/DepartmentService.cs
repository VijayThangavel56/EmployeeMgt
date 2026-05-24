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
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWorks _unitOfWorks;

        public DepartmentService(IUnitOfWorks unitOfWorks)
        {
            _unitOfWorks = unitOfWorks;
        }

        public async Task<ResponseDto> CreateDepartmentAsync(DepartmentDto dto)
        {
            if (dto == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Success = false,
                    Messages = "Invalid department data."
                };
            }

            var department = new Department
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = dto.IsActive
            };

            await _unitOfWorks.Departments.AddAsync(department);
            await _unitOfWorks.SaveChangesAsync();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Messages = "Department created successfully."
            };
        }

        public async Task<ResponseDto> UpdateDepartmentAsync(DepartmentDto dto)
        {
            var department = await _unitOfWorks.Departments.GetByIdAsync(dto.Id);
            if (department == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Success = false,
                    Messages = "Department not found."
                };
            }

            department.Name = dto.Name;
            department.Description = dto.Description;
            department.IsActive = dto.IsActive;

            _unitOfWorks.Departments.Update(department);
            await _unitOfWorks.SaveChangesAsync();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Messages = "Department updated successfully."
            };
        }

        public async Task<ResponseDto> DeleteDepartmentAsync(int id)
        {
            var department = await _unitOfWorks.Departments.GetByIdAsync(id);
            if (department == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Success = false,
                    Messages = "Department not found."
                };
            }

            _unitOfWorks.Departments.Delete(department);
            await _unitOfWorks.SaveChangesAsync();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Messages = "Department deleted successfully."
            };
        }

        public async Task<ResponseDto> GetAllDepartmentsAsync()
        {
            var departments = await _unitOfWorks.Departments.GetAllAsync();

            var departmentDtos = departments.Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                IsActive = d.IsActive??false
            }).ToList();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Result = departmentDtos,
                Messages = "Departments retrieved successfully."
            };
        }

        public async Task<ResponseDto> GetDepartmentAsync(int id)
        {
            var department = await _unitOfWorks.Departments.GetByIdAsync(id);
            if (department == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Success = false,
                    Messages = "Department not found."
                };
            }

            var dto = new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                IsActive = department.IsActive ?? false
            };

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Result = dto,
                Messages = "Department retrieved successfully."
            };
        }
    }
}
