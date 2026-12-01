using HotelManagementSystem.Domain.Common.Result;
using MediatR;

namespace HotelManagementSystem.Application.Features.Identity.Commands.ConfitEmail
{
    public sealed record ConfirmEmailCommand(
        string Email,
        string Token
    ) : IRequest<Result>;

}
