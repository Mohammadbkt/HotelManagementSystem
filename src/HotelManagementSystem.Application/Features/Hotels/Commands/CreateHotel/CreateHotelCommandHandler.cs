using HotelManagementSystem.Domain.Common.Result;
using HotelManagementSystem.Domain.ValueObjects.Address;
using HotelManagementSystem.Domain.ValueObjects.PhoneNumber;
using HotelManagementSystem.Domain.Entities.Hotels;
using MediatR;
using HotelManagementSystem.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using HotelManagementSystem.Application.Features.Hotels.Dtos;

namespace HotelManagementSystem.Application.Features.Hotels.Commands.CreateHotel
{
    public sealed class CreateHotelCommandHandler(IAppDbContext context, ILogger<CreateHotelCommandHandler> logger) : IRequestHandler<CreateHotelCommand, Result<HotelDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<CreateHotelCommandHandler> _logger = logger;


        public async Task<Result<HotelDto>> Handle(CreateHotelCommand request, CancellationToken cancellationToken)
        {

            var addressResult = Address.Create(
            request.AddressLine1, request.City, request.Country,
            request.AddressLine2, request.StateOrProvince, request.PostalCode);

            if (addressResult.IsError)
            {
                _logger.LogWarning("Invalid address when creating hotel: {Errors}", addressResult.Errors);
                return Result<HotelDto>.Failure(addressResult.Errors);
            }

            var phoneResult = PhoneNumber.Create(request.PhoneNumber);

            if (phoneResult.IsError)
            {
                _logger.LogWarning("Invalid phone when creating hotel: {Errors}", phoneResult.Errors);
                return Result<HotelDto>.Failure(phoneResult.Errors);
            }

            var hotelResult = Hotel.Create(request.Name, addressResult.Value, phoneResult.Value);
            if (hotelResult.IsError)
            {
                _logger.LogWarning("Failed to create hotel: {Errors}", hotelResult.Errors);
                return Result<HotelDto>.Failure(hotelResult.Errors);
            }

            await _context.Hotels.AddAsync(hotelResult.Value);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Hotel {HotelId} created", hotelResult.Value.Id);
            return Result<HotelDto>.Success(new HotelDto(
                hotelResult.Value.Id,
                hotelResult.Value.Name,
                hotelResult.Value.Address.AddressLine1,
                hotelResult.Value.Address.City,
                hotelResult.Value.Address.Country,
                hotelResult.Value.Address.AddressLine2,
                hotelResult.Value.Address.StateOrProvince,
                hotelResult.Value.Address.PostalCode,
                hotelResult.Value.PhoneNumber.Value
            ));
        }
    }
}
