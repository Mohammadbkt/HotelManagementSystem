using HotelManagementSystem.Domain.Common.Result;
using MediatR;

namespace HotelManagementSystem.Application.Features.Identity.Commands.ResendConfirmationEmail;

public sealed record ResendConfirmationEmailCommand(
    string Email
) : IRequest<Result>;
