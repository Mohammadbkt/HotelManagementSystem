using HotelManagementSystem.Application.Common.Interfaces;
using HotelManagementSystem.Domain.Common.Result;
using MediatR;

namespace HotelManagementSystem.Application.Features.Identity.Commands.ResendConfirmationEmail;

public sealed class ResendConfirmEmailCommandHandler : IRequestHandler<ResendConfirmationEmailCommand, Result>
{
    private readonly IUserService _identityService;

    public ResendConfirmEmailCommandHandler(IUserService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result> Handle(ResendConfirmationEmailCommand request, CancellationToken cancellationToken)
    {
        var result = await _identityService.SendEmailConfirmationAsync(request.Email, cancellationToken);

        if (result.IsSuccess)
            return Result.Success();
        else
            return Result.Failure(result.Errors);
    }
}
