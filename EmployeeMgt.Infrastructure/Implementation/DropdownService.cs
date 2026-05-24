using EmployeeMgt.Application.Services;
using EmployeeMgt.Domain.Entites;
using EmployeeMgt.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EmployeeMgt.Infrastructure.Implementation
{
    public class DropdownService : IDropDownService
    {
        private readonly IUnitOfWorks _unitOfWorks;

        public DropdownService(IUnitOfWorks unitOfWorks)
        {
            _unitOfWorks = unitOfWorks;
        }

        public async Task<Dictionary<int, string>> GetCompanies()
        {
            
            Expression<Func<Company, Company>> projection = c => new Company { Id = c.Id, Name = c.Name };

            var companies = await _unitOfWorks.Companies.GetAllAsync(selector: projection);

             return companies.ToDictionary(c => c.Id, c => c.Name);
        }

        public async Task<Dictionary<int, string>> GetDepartments()
        {
            Expression<Func<Department, Department>> projection = d => new Department { Id = d.Id, Name = d.Name };

            var departments = await _unitOfWorks.Departments.GetAllAsync(selector: projection);

            return departments.ToDictionary(d => d.Id, d => d.Name);
        }
    }
}
