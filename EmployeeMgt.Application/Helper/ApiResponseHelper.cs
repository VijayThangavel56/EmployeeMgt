using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace EmployeeMgt.Application.Helper
{

    public static class ApiResponseHelper
    {
        public static ResponseDto Ok(object? data = null)
        {
            return Success(HttpStatusCode.OK, null, data);
        }
        public static ResponseDto Created(object? data = null)
        {
            return Success(HttpStatusCode.Created, null, data);
        }
        public static ResponseDto NoContent()
        {
            return Success(HttpStatusCode.NoContent, null, null);
        }

        public static ResponseDto Success(HttpStatusCode statusCode, string? Message = null, object? data = null)
        {
            return new ResponseDto
            {
                StatusCode = statusCode,
                Success = true,
                Messages = Message,
                Result = data
            };
        }
        public static ResponseDto NotFound(string? Message = null, object? result = null)
        {
            return Failure(HttpStatusCode.NotFound, Message, result);
        }
        public static ResponseDto BadRequest(string? Message = null, object? result = null)
        {
            return Failure(HttpStatusCode.BadRequest, Message, result);
        }
        public static ResponseDto Unauthorized(string? Message = null, object? result = null)
        {
            return Failure(HttpStatusCode.Unauthorized, Message, result);
        }
        public static ResponseDto InternalServerError(string? Message = null, object? result = null)
        {
            return Failure(HttpStatusCode.InternalServerError, Message, result);
        }
        public static ResponseDto Failure(HttpStatusCode statusCode, string? Message = null, object? result = null)
        {
            return new ResponseDto
            {
                StatusCode = statusCode,
                Success = false,
                Messages = Message,
                Result = result
            };
        }
    }

}
