using System.Linq.Expressions;
using HotelManagementSystem.Application.Features.Reservations.Dtos;
using HotelManagementSystem.Domain.Entities.Reservations;

namespace HotelManagementSystem.Application.Features.Reservations.Mappers
{
    public static class ReservationMappingExtension
    {
        public static readonly Expression<Func<Reservation, ReservationDto>> ProjectionExpression =
    r => new ReservationDto(
        r.Id,
        r.HotelId,
        r.RoomCategoryId,
        r.RoomId,
        r.Status,
        r.CheckInDate,
        r.CheckOutDate,
        r.ReservationNumber,
        r.NumberOfAdults,
        r.NumberOfChildren,
        r.SpecialRequests,
        r.BasePricePerNight.Amount,
        r.TotalAmount.Amount,
        r.TotalAmount.Currency,
        r.CancelledAt,
        r.CancellationReason,

        new ReservationGuestDto(
            r.Guest.Id,
            r.Guest.FirstName,
            r.Guest.LastName,
            r.Guest.Email == null ? null : r.Guest.Email.Value,
            r.Guest.DateOfBirth
        ),

        r.Room == null
            ? null
            : new ReservationRoomDto(
                r.Room.Id,
                r.Room.RoomNumber,
                r.Room.RoomCategoryId,
                r.Room.RoomCategory.Name
            )
    );
        public static IQueryable<ReservationDto> ToReservationDto(this IQueryable<Reservation> query)
            => query.Select(ProjectionExpression);
    }
}
