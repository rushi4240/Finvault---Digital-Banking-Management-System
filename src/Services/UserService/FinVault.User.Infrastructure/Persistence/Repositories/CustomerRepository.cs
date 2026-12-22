using FinVault.User.Application.Interfaces.Persistence;
using FinVault.User.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinVault.User.Infrastructure.Persistence.Repositories
{
    public sealed class CustomerRepository
        : ICustomerRepository
    {
        private readonly UserDbContext _context;

        public CustomerRepository(UserDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            Customer customer,
            CancellationToken cancellationToken = default)
        {
            await _context.Customers.AddAsync(
                customer,
                cancellationToken);
        }

        public async Task<Customer?> GetByIdAsync(
            Guid customerId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(
                    c => c.Id == customerId,
                    cancellationToken);
        }

        public async Task<Customer?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(
                    c => c.Email == email,
                    cancellationToken);
        }

        public async Task<bool> ExistsByEmailAsync(
            string email,
            CancellationToken cancellationToken = default)
        {
            return await _context.Customers
                .AnyAsync(
                    c => c.Email == email,
                    cancellationToken);
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(
                cancellationToken);
        }
    }
}