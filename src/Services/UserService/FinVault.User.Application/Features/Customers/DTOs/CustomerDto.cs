namespace FinVault.User.Application.Features.Customers.DTOs
{
    public sealed record CustomerDto(
        Guid Id,
        string FirstName,
        string LastName,
        string Email,
        string PhoneNumber,
        DateOnly DateOfBirth,
        bool IsActive,
        DateTime CreatedAt);
}