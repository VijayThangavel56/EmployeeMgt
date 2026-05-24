using EmployeeMgt.Application.Helper;
using Microsoft.AspNetCore.Diagnostics;
using System.Net;

namespace EmployeeMgt.Web.ServiceExtentions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);
            var response = new ResponseDto()
            {
                Success = false,
                Messages = exception.Message,
            };

            switch (exception)
            {
                case BadHttpRequestException:
                    response.StatusCode = (HttpStatusCode)StatusCodes.Status400BadRequest;
                    response.Title = exception.GetType().Name;
                    break;
                case UnauthorizedAccessException:
                    response.StatusCode = (HttpStatusCode)StatusCodes.Status401Unauthorized;
                    response.Title = exception.GetType().Name;
                    break;
                case KeyNotFoundException:
                    response.StatusCode = (HttpStatusCode)StatusCodes.Status404NotFound;
                    response.Title = exception.GetType().Name;
                    break;
                case NotImplementedException:
                    response.StatusCode = (HttpStatusCode)StatusCodes.Status501NotImplemented;
                    response.Title = exception.GetType().Name;
                    break;
                case TimeoutException:
                    response.StatusCode = (HttpStatusCode)StatusCodes.Status408RequestTimeout;
                    response.Title = exception.GetType().Name;
                    break;
                case ArgumentNullException:
                case ArgumentException:
                    response.StatusCode = (HttpStatusCode)StatusCodes.Status400BadRequest;
                    response.Title = exception.GetType().Name;
                    break;
                default:
                    response.StatusCode = (HttpStatusCode)StatusCodes.Status500InternalServerError;
                    response.Title = "Internal Server Error";
                    break;
            }

            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode = (int)response.StatusCode;
            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
            return true;

        }
    }
}
