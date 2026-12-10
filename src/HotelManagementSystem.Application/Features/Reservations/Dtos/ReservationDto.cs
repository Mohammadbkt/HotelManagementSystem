using HotelManagementSystem.Domain.Entities.Reservations;

namespace HotelManagementSystem.Application.Features.Reservations.Dtos
{
    public sealed record ReservationDto(
        Guid ReservationId,
        Guid HotelId,
        Guid RoomCategoryId,
        Guid? RoomId,
        ReservationStatus ReservationStatus,
        DateOnly CheckInDate,
        DateOnly CheckOutDate,
        string ReservationNumber,
        int NumberOfAdults,
        int NumberOfChildren,
        string? SpecialRequests,
        decimal BasePricePerNight,
        decimal TotalAmount,
        string Currency,
        DateTimeOffset? CancelledAt,
        string? CancellationReason,
        ReservationGuestDto Guest,
        ReservationRoomDto? Room
    );

    public sealed record ReservationGuestDto(
       Guid GuestId,
       string FirstName,
       string LastName,
       string? Email,
       DateOnly DateOfBirth
   )
    {
        public string FullName => $"{FirstName} {LastName}".Trim();
    }

    public sealed record ReservationRoomDto(
    Guid RoomId,
    string RoomNumber,
    Guid RoomCategoryId,
    string RoomCategoryName
);

}
