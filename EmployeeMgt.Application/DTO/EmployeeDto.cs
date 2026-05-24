using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMgt.Application.DTO
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; }
        public int DepartmentId { get; set; }
        public int CompanyId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public decimal Salary { get; set; }
        public DateTime? HireDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
 
        public Dictionary<int, string> Departments { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, string> Companies { get; set; } = new Dictionary<int, string>();
    }
}
