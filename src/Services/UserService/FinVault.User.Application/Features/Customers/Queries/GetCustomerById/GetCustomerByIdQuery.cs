using FinVault.User.Application.Features.Customers.DTOs;
using MediatR;

namespace FinVault.User.Application.Features.Customers.Queries.GetCustomerById
{
    public sealed record GetCustomerByIdQuery(
        Guid CustomerId)
        : IRequest<CustomerDto?>;
}