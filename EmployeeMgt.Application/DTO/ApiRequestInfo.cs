using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMgt.Application.DTO
{
    public class ApiRequestInfo
    {
        public bool IsAuthenticated { get; set; }
        public LoggedUser? LoggedUser { get; set; }
    }
}
