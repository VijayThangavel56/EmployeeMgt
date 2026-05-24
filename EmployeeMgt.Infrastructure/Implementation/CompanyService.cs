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
    public class CompanyService : ICompanyService
    {
        private readonly IUnitOfWorks _unitOfWorks;

        public CompanyService(IUnitOfWorks unitOfWorks)
        {
            _unitOfWorks = unitOfWorks;
        }

        public async Task<ResponseDto> AddCompanyAsyn(CompanyDto companyDto)
        {
            if (companyDto == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Success = false,
                    Messages = "Invalid company data."
                };
            }

            var company = new Company
            {
                Name = companyDto.Name,
                City = companyDto.City,
                State = companyDto.State,
                Country = companyDto.Country,
                ZipCode = companyDto.ZipCode,
                Description = companyDto.Description,
                IsActive = companyDto.IsActive,
                CreatedDate = System.DateTime.UtcNow,
                UpdatedDate = System.DateTime.UtcNow
            };

            await _unitOfWorks.Companies.AddAsync(company);
            await _unitOfWorks.SaveChangesAsync();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Messages = "Company created successfully."
            };
        }

        public async Task<ResponseDto> UpdateCompanyAsync(CompanyDto companyDto)
        {
            var company = await _unitOfWorks.Companies.GetByIdAsync(companyDto.Id);
            if (company == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Success = false,
                    Messages = "Company not found."
                };
            }

            company.Name = companyDto.Name;
            company.City = companyDto.City;
            company.State = companyDto.State;
            company.Country = companyDto.Country;
            company.ZipCode = companyDto.ZipCode;
            company.Description = companyDto.Description;
            company.IsActive = companyDto.IsActive;
            company.UpdatedDate = System.DateTime.UtcNow;

            _unitOfWorks.Companies.Update(company);
            await _unitOfWorks.SaveChangesAsync();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Messages = "Company updated successfully."
            };
        }

        public async Task<ResponseDto> DeleteCompanyAsync(int companyId)
        {
            var company = await _unitOfWorks.Companies.GetByIdAsync(companyId);
            if (company == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Success = false,
                    Messages = "Company not found."
                };
            }

            _unitOfWorks.Companies.Delete(company);
            await _unitOfWorks.SaveChangesAsync();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Messages = "Company deleted successfully."
            };
        }

        public async Task<ResponseDto> EnableDisableCompany(int companyId, bool isActive)
        {
            var company = await _unitOfWorks.Companies.GetByIdAsync(companyId);
            if (company == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Success = false,
                    Messages = "Company not found."
                };
            }

            company.IsActive = isActive;
            company.UpdatedDate = System.DateTime.UtcNow;

            _unitOfWorks.Companies.Update(company);
            await _unitOfWorks.SaveChangesAsync();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Messages = isActive ? "Company enabled successfully." : "Company disabled successfully."
            };
        }

        public async Task<ResponseDto> GetAllCompaniesAsync()
        {
            var companies = await _unitOfWorks.Companies.GetAllAsync();

            var companyDtos = companies.Select(c => new CompanyDto
            {
                Id = c.Id,
                Name = c.Name,
                City = c.City,
                State = c.State,
                Country = c.Country,
                ZipCode = c.ZipCode,
                Description = c.Description,
                IsActive = c.IsActive,
                CreatedDate = c.CreatedDate,
            }).ToList();

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Result = companyDtos,
                Messages = "Companies retrieved successfully."
            };
        }

        public async Task<ResponseDto> GetCompaniesAsync(int companyId)
        {
            var company = await _unitOfWorks.Companies.GetByIdAsync(companyId);
            if (company == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.NotFound,
                    Success = false,
                    Messages = "Company not found."
                };
            }

            var dto = new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                City = company.City,
                State = company.State,
                Country = company.Country,
                ZipCode = company.ZipCode,
                Description = company.Description,
                IsActive = company.IsActive,
                CreatedDate = company.CreatedDate,
            };

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Result = dto,
                Messages = "Company retrieved successfully."
            };
        }
    }
}
