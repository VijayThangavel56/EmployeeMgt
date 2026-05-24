using EmployeeMgt.Application.DTO;
using EmployeeMgt.Application.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMgt.Application.Services
{
    public interface IAccountService
    {
        Task<ResponseDto> LoginAsync(LoginDto model);
        Task<ResponseDto> RegisterAsync(RegisterDto model);
        Task LogoutAsync();
    }

}
