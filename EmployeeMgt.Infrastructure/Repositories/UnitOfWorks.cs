using EmployeeMgt.Domain.Entites;
using EmployeeMgt.Domain.Interfaces;
using EmployeeMgt.Domain.Repositories;
using EmployeeMgt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace EmployeeMgt.Infrastructure.Repositories
{
    public class UnitOfWorks : IUnitOfWorks, IDisposable
    {
        private readonly AppDbContext _context;
        private readonly ILogger<UnitOfWorks> _logger;
        private IDbContextTransaction? _transaction;
        private bool _disposed;

        public IRepositoryBase<Employee> Employees { get; }
        public IRepositoryBase<Company> Companies { get; }
        public IRepositoryBase<Department> Departments { get; }
 
        public UnitOfWorks(AppDbContext context, ILogger<UnitOfWorks> logger)
        {
            _context = context;
            _logger = logger;
            Employees = new RepositoryBase<Employee>(_context);
            Companies = new RepositoryBase<Company>(_context);
            Departments = new RepositoryBase<Department>(_context);
        }

        public async Task BeginTransactionAsync()
        {
            _transaction ??= await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            try
            {
                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Transaction commit failed. Rolling back...");
                if (_transaction != null)
                {
                    await _transaction.RollbackAsync();
                }
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _transaction?.Dispose();
                    _context?.Dispose();
                }
                _disposed = true;
            }
        }
    }
}
