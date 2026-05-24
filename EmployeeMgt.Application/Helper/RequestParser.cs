using EmployeeMgt.Application.Constants;
using EmployeeMgt.Application.DTO;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace EmployeeMgt.Application.Helper
{
    public static class RequestParser
    {
        public static ApiRequestInfo ParseInfo(HttpContext context)
        {
            return new ApiRequestInfo
            {
                IsAuthenticated = IsAuthenticated(context),
                LoggedUser = GetLoggedUSer(context)
            };
        }

        public static bool IsAuthenticated(HttpContext context) => context.User.Identity?.IsAuthenticated ?? false;

        public static LoggedUser? GetLoggedUSer(HttpContext context)
        {
            if (!IsAuthenticated(context)) return null;

            _ = long.TryParse(context.User.Claims.FirstOrDefault(c => c.Type == ClaimConstants.SystemUserId)?.Value, out long systemUserId);

            var aspNetUserId = context.User.Claims.FirstOrDefault(c => c.Type == ClaimConstants.Subject)?.Value ?? string.Empty;
            if (string.IsNullOrEmpty(aspNetUserId))
            {
                aspNetUserId = context.User.FindFirst(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            }
            return new LoggedUser
            {
                AspNetUserId = aspNetUserId ?? string.Empty,
                SystemUserId = systemUserId
            };
        }
    }
}
