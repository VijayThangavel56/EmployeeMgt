using EmployeeMgt.Domain.Entites;

namespace EmployeeMgt.Domain.Interfaces
{
    public interface IUnitOfWorks : IDisposable
    {
        IRepositoryBase<Employee> Employees { get; }
        IRepositoryBase<Company> Companies { get; }
        IRepositoryBase<Department> Departments { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
