using System;

namespace EmployeeMgt.Domain.Entites
{
    public class Employee
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public int CompanyId { get; set; }  

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public DateTime? HireDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        public virtual Department Department { get; set; }= null!;
        public virtual Company Company { get; set; }=null!;
    }
}
