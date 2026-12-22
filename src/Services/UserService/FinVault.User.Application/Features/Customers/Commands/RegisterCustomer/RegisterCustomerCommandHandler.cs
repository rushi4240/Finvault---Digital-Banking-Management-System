using FinVault.User.Application.Features.Customers.DTOs;
using FinVault.User.Application.Interfaces.Persistence;
using FinVault.User.Domain.Entities;
using MediatR;

namespace FinVault.User.Application.Features.Customers.Commands.RegisterCustomer
{
    public sealed class RegisterCustomerCommandHandler
        : IRequestHandler<RegisterCustomerCommand, CustomerDto>
    {
        private readonly ICustomerRepository _customerRepository;

        public RegisterCustomerCommandHandler(
            ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerDto> Handle(
            RegisterCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var customer = new Customer(
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber,
                request.DateOfBirth);

            bool emailExists =
                await _customerRepository.ExistsByEmailAsync(
                    customer.Email,
                    cancellationToken);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "A customer with this email already exists.");
            }

            await _customerRepository.AddAsync(
                customer,
                cancellationToken);

            await _customerRepository.SaveChangesAsync(
                cancellationToken);

            return new CustomerDto(
                customer.Id,
                customer.FirstName,
                customer.LastName,
                customer.Email,
                customer.PhoneNumber,
                customer.DateOfBirth,
                customer.IsActive,
                customer.CreatedAt);
        }
    }
}