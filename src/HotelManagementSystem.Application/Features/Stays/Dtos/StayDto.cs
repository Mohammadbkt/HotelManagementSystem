namespace HotelManagementSystem.Application.Features.Stays.Dtos
{
    public sealed record StayDto(
        Guid Id,
        Guid GuestId,
        Guid RoomId,
        Guid? ReservationId,
        DateTimeOffset CheckInDate,
        DateTimeOffset? CheckOutDate,
        StayGuestDto? Guest,
        StayRoomDto? Room
    );

    public sealed record StayGuestDto(
        Guid GuestId,
        string FirstName,
        string LastName,
        string FullName,
        string? Email,
        DateOnly DateOfBirth
    );

    public sealed record StayRoomDto(
        Guid RoomId,
        string RoomNumber,
        Guid RoomCategoryId,
        string RoomCategoryName,
        string? RoomStatus
    );
}
