using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMgt.Application.DTO
{
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = false;
        public string Description { get; set; } = string.Empty;
    }
}
