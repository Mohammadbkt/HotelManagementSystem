namespace HotelManagementSystem.Application.Features.Guests.Dtos
{
    public sealed record GuestDto(
        Guid Id,
        string FirstName,
        string LastName,
        string? Email,
        DateOnly DateOfBirth
    );

}
