using EmployeeMgt.Application.DTO;
using EmployeeMgt.Application.Services;
using EmployeeMgt.Infrastructure.Implementation;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMgt.Web.Controllers
{
    public class CompanyController : Controller
    {
        private readonly ICompanyService _companyService;
        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }
        public async Task<IActionResult> Index()
        {
            var companies = await _companyService.GetAllCompaniesAsync(); 
            return View(companies.Result);
        }

        public async Task<IActionResult> Details(int id)
        {
            var company = await _companyService.GetCompaniesAsync(id);
            if (company == null)
                return NotFound();

            return View(company);
        }

    
        public async Task<IActionResult> Create()
        {
            return View();
        }

         [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CompanyDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _companyService.AddCompanyAsyn(model);
            if (result.Success)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, result.Messages ?? "Failed to create company.");
            return View(model);
        }

         public async Task<IActionResult> Edit(int id)
        {
            var company = await _companyService.GetCompaniesAsync(id);
            if (company == null)
                return NotFound();

            return View(company);
        }

         [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CompanyDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _companyService.UpdateCompanyAsync(model);
            if (result.Success)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, result.Messages ?? "Failed to update company.");
            return View(model);
        }

         public async Task<IActionResult> Delete(int id)
        {
            var employee = await _companyService.GetCompaniesAsync(id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

         [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _companyService.DeleteCompanyAsync(id);
            if (result.Success)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, result.Messages ?? "Failed to delete delete.");
            return View();
        }

    }
}
