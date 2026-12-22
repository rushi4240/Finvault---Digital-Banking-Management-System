using FinVault.User.Application.Interfaces.Persistence;
using FinVault.User.Infrastructure.Persistence;
using FinVault.User.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FinVault.User.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<UserDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<
                ICustomerRepository,
                CustomerRepository>();

            return services;
        }
    }
}