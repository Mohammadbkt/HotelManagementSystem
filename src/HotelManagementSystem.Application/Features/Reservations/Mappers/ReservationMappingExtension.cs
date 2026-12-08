using System.Linq.Expressions;
using HotelManagementSystem.Application.Features.Reservations.Dtos;
using HotelManagementSystem.Domain.Entities.Reservations;

namespace HotelManagementSystem.Application.Features.Reservations.Mappers
{
    public static class ReservationMappingExtension
    {
        public static Expression<Func<Reservation, ReservationDto>> ProjectionExpression =
        r => new ReservationDto(
            r.Id,
            r.HotelId,
            r.RoomId,
            r.Status,
            r.CheckInDate,
            r.CheckOutDate
            );

        public static IQueryable<ReservationDto> ToReservationDto(this IQueryable<Reservation> query)
            => query.Select(ProjectionExpression);
    }
}
