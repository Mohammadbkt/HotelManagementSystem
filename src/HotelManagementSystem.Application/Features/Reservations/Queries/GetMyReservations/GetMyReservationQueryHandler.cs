using HotelManagementSystem.Application.Common.Interfaces;
using HotelManagementSystem.Application.Common.Models;
using HotelManagementSystem.Application.Features.Reservations.Dtos;
using HotelManagementSystem.Application.Features.Reservations.Mappers;
using HotelManagementSystem.Application.Features.Reservations.Queries.GetReservations;
using HotelManagementSystem.Domain.Common.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelManagementSystem.Application.Features.Reservations.Queries.GetMyReservations;

public sealed class GetMyReservationsQueryHandler(
    IAppDbContext context,
    ICurrentUserService currentUser,
    ILogger<GetReservationsQueryHandler> logger)
    : IRequestHandler<GetMyReservationsQuery, Result<PaginatedList<ReservationDto>>>
{
    private readonly IAppDbContext _context = context;
    private readonly ICurrentUserService _currentUser = currentUser;
    private readonly ILogger<GetReservationsQueryHandler> _logger = logger;

    public async Task<Result<PaginatedList<ReservationDto>>> Handle(GetMyReservationsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;

        var guestId = await _context.Guests
            .Where(g => g.UserId == userId)
            .Select(g => g.Id)
            .FirstOrDefaultAsync(cancellationToken);


        var query = _context.Reservations
                            .Where(r => r.GuestId == guestId)
                            .AsNoTracking()
                            .AsQueryable();


        if (request.RoomId.HasValue)
            query = query.Where(r => r.RoomId == request.RoomId);

        if (request.Status.HasValue)
            query = query.Where(r => r.Status == request.Status);

        if (request.CheckInDate.HasValue)
            query = query.Where(r => r.CheckInDate == request.CheckInDate);

        if (request.CheckOutDate.HasValue)
            query = query.Where(r => r.CheckOutDate == request.CheckOutDate);

        query = request.SortBy?.ToLowerInvariant() switch
        {
            "checkoutdate" => request.SortDirection == SortDirection.Ascending
                ? query.OrderBy(r => r.CheckOutDate)
                : query.OrderByDescending(r => r.CheckOutDate),

            "status" => request.SortDirection == SortDirection.Ascending
                ? query.OrderBy(r => r.Status)
                : query.OrderByDescending(r => r.Status),

            _ => request.SortDirection == SortDirection.Ascending
                ? query.OrderBy(r => r.CheckInDate)
                : query.OrderByDescending(r => r.CheckInDate)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToReservationDto()
                    .ToListAsync(cancellationToken);

        var paginatedResult = new PaginatedList<ReservationDto>
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize),
            Items = items
        };

        _logger.LogInformation("Retrieved {TotalCount} reservations (page {PageNumber}/{TotalPages})", totalCount, request.PageNumber, paginatedResult.TotalPages);
        return Result<PaginatedList<ReservationDto>>.Success(paginatedResult);


    }
}
