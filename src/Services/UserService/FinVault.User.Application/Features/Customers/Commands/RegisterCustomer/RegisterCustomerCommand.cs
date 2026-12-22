using FinVault.User.Application.Features.Customers.DTOs;
using MediatR;

namespace FinVault.User.Application.Features.Customers.Commands.RegisterCustomer
{
    public sealed record RegisterCustomerCommand(
        string FirstName,
        string LastName,
        string Email,
        string PhoneNumber,
        DateOnly DateOfBirth)
        : IRequest<CustomerDto>;
}