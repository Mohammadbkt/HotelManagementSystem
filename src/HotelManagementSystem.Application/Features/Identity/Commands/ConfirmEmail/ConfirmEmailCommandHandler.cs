using HotelManagementSystem.Application.Common.Interfaces;
using HotelManagementSystem.Domain.Common.Result;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HotelManagementSystem.Application.Features.Identity.Commands.ConfitEmail;

public sealed class ConfirmEmailCommandHandler(
    IUserService userService,
    ILogger<ConfirmEmailCommandHandler> logger
    ) : IRequestHandler<ConfirmEmailCommand, Result>
{
    private readonly IUserService _userService = userService;
    private readonly ILogger<ConfirmEmailCommandHandler> _logger = logger;

    public async Task<Result> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {

        var result = await _userService.ConfirmEmailAsync(request.Email, request.Token, cancellationToken);

        if (result.IsError)
        {
            _logger.LogError("Failed to confirm email for {Email}. Errors: {Errors}", request.Email, result.Errors);
            return Result.Failure(result.Errors);
        }

        _logger.LogInformation("Successfully confirmed email for {Email}", request.Email);
        return Result.Success();
    }
}
