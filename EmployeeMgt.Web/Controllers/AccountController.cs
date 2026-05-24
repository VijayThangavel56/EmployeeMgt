using EmployeeMgt.Application.DTO;
using EmployeeMgt.Application.Services;
using EmployeeMgt.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMgt.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var loginDto = new LoginDto
            {
                UserName = model.UserName,
                Password = model.Password,
                RememberMe = model.RememberMe
            };

            var result = await _accountService.LoginAsync(loginDto);
            if (result.Success)
                return RedirectToAction("Index", "Home");

            ModelState.AddModelError(string.Empty, result.Messages ?? "Invalid login attempt.");
            return View("Index", model);
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var registerDto = new RegisterDto
            {
                Email = model.Email,
                FullName = model.FullName,
                Password = model.Password,
                Phone = model.Phone,
                UserName = model.UserName
            };

            var result = await _accountService.RegisterAsync(registerDto);
            if (result.Success)
                return RedirectToAction("Index", "Home");

            ModelState.AddModelError(string.Empty, result.Messages ?? "Registration failed.");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
