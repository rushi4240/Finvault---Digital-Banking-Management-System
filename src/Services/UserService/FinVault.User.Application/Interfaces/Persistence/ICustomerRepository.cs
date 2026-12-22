using FinVault.User.Domain.Entities;

namespace FinVault.User.Application.Interfaces.Persistence
{
    public interface ICustomerRepository
    {
        Task AddAsync(
            Customer customer,
            CancellationToken cancellationToken = default);

        Task<Customer?> GetByIdAsync(
            Guid customerId,
            CancellationToken cancellationToken = default);

        Task<Customer?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}
