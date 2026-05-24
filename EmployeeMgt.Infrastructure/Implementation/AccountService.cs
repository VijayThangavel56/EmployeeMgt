using EmployeeMgt.Application.DTO;
using EmployeeMgt.Application.Helper;
using EmployeeMgt.Application.Services;
using EmployeeMgt.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeMgt.Infrastructure.Implementation
{
    public class AccountService : IAccountService
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountService(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<ResponseDto> LoginAsync(LoginDto model)
        {
            if (model == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Success = false,
                    Messages = "Invalid login request."
                };
            }

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.Unauthorized,
                    Success = false,
                    Messages = "User not found."
                };
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.Unauthorized,
                    Success = false,
                    Messages = "Invalid username or password."
                };
            }

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Success = true,
                Messages = "Login successful."
            };
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<ResponseDto> RegisterAsync(RegisterDto model)
        {
            if (model == null)
            {
                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Success = false,
                    Messages = "Invalid registration request."
                };
            }

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FullName = model.FullName
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Employee");
                await _signInManager.SignInAsync(user, isPersistent: false);

                return new ResponseDto
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Success = true,
                    Messages = "Registration successful."
                };
            }

            return new ResponseDto
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest,
                Success = false,
                Messages = string.Join(", ", result.Errors.Select(e => e.Description))
            };
        }
    }
}
