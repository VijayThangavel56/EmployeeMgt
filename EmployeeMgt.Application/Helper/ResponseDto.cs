using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace EmployeeMgt.Application.Helper
{
    [Serializable]
    public class ResponseDto
    {
        public HttpStatusCode StatusCode { get; set; }
        public bool Success { get; set; }
        public object? Result { get; set; }
        public string? Messages { get; set; }
        public string? Title { set; get; }
    }
}
