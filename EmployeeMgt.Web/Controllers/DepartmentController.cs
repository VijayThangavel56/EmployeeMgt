using EmployeeMgt.Application.DTO;
using EmployeeMgt.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMgt.Web.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        public async Task<IActionResult> Index()
        {
            var result = await _departmentService.GetAllDepartmentsAsync();
            return View(result.Result);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        public async Task<IActionResult> Create(DepartmentDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
           var result= await _departmentService.CreateDepartmentAsync(model);
            if (result.Success)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, result.Messages ?? "Failed to create Department.");
            return View(model);

         }

    }
}
