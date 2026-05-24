using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace EmployeeMgt.Domain.Entites
{
    public class RolePermission
    {
        public int Id { get; set; }
        public string RoleId { get; set; } = string.Empty;
        public int PermissionId { get; set; }

        public virtual Permission Permission { get; set; } = null!;
    }

}
