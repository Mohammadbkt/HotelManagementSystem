using System.Linq.Expressions;
using HotelManagementSystem.Application.Features.Stays.Dtos;
using HotelManagementSystem.Domain.Entities.Stays;

namespace HotelManagementSystem.Application.Features.Stays.Mappers
{
    public static class StayMappersExtension
    {
        public static readonly Expression<Func<Stay, StayDto>> ProjectionExpression =
        s => new StayDto(
            s.Id,
            s.GuestId,
            s.RoomId,
            s.ReservationId,
            s.CheckInDate,
            s.CheckOutDate,
            new StayGuestDto(
                s.Guest.Id,
                s.Guest.FirstName,
                s.Guest.LastName,
                $"{s.Guest.FirstName} {s.Guest.LastName}".Trim(),
                s.Guest.Email == null ? null : s.Guest.Email.Value,
                s.Guest.DateOfBirth
            ),

            new StayRoomDto(
                s.Room.Id,
                s.Room.RoomNumber,
                s.Room.RoomCategoryId,
                s.Room.RoomCategory.Name,
                s.Room.Status.ToString()
            )
        );

        public static IQueryable<StayDto> ToStayDto(this IQueryable<Stay> query)
            => query.Select(ProjectionExpression);

    }
}
