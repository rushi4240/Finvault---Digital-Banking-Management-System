using FinVault.User.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinVault.User.Infrastructure.Persistence
{
    public sealed class UserDbContext : DbContext
    {
        public UserDbContext(
            DbContextOptions<UserDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(UserDbContext).Assembly);
        }
    }
}