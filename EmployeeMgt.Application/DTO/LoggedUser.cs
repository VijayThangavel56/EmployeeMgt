using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMgt.Application.DTO
{
    public class LoggedUser
    {
        public string AspNetUserId { get; set; } = string.Empty;
        public long SystemUserId { get; set; }
    }
}
