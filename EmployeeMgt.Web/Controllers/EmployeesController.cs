using EmployeeMgt.Application.DTO;
using EmployeeMgt.Application.Services;
using EmployeeMgt.Domain.Entites;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EmployeeMgt.Web.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly IEmployeeService _employeeService;
    private readonly IDropDownService _dropDownService;

        public EmployeesController(IEmployeeService employeeService,IDropDownService dropDownService)
        {
            _employeeService = employeeService;
            _dropDownService = dropDownService;
            
        }

        // GET: EmployeeController
        public async Task<IActionResult> Index()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();

            return View("Index",employees);
        }

        // GET: EmployeeController/Create
        public async Task<IActionResult> Create()
        {
            var model = new EmployeeDto
            {
                Companies = await _dropDownService.GetCompanies(),
               Departments = await _dropDownService.GetDepartments()
            };
             return View(model);
        }

        // POST: EmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if(model.Id>0)
            {
                return await Update(model);
            }

            var result = await _employeeService.CreateEmployeeAsync(model);
            if (result.Success)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, result.Messages ?? "Failed to create employee.");
            return View(model);
        }

        // GET: EmployeeController/Edit/5
        public async Task<IActionResult> GetEmployee(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null)
                return NotFound();
            employee.Companies = await _dropDownService.GetCompanies();
            employee.Departments = await _dropDownService.GetDepartments();
            return View("Create", employee);
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(EmployeeDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _employeeService.UpdateEmployeeAsync(model);
            if (result.Success)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, result.Messages ?? "Failed to update employee.");
            return View(model);
        }

        // POST: EmployeeController/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var result = await _employeeService.DeleteEmployeeAsync(id);
            if (result.Success)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, result.Messages ?? "Failed to delete employee.");
            return View();
        }
    }
}
