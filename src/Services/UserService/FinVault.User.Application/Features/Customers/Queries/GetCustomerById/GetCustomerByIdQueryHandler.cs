using FinVault.User.Application.Features.Customers.DTOs;
using FinVault.User.Application.Interfaces.Persistence;
using MediatR;

namespace FinVault.User.Application.Features.Customers.Queries.GetCustomerById
{
    public sealed class GetCustomerByIdQueryHandler
        : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
    {
        private readonly ICustomerRepository _customerRepository;

        public GetCustomerByIdQueryHandler(
            ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerDto?> Handle(
            GetCustomerByIdQuery request,
            CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(
                request.CustomerId,
                cancellationToken);

            if (customer is null)
            {
                return null;
            }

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