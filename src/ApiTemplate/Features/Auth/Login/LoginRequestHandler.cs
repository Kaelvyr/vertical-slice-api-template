using ApiTemplate.Context;
using ApiTemplate.Core.Common;
using ApiTemplate.Core.Entities;
using ApiTemplate.Services.Auth;
using Mediator;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ApiTemplate.Features.Auth.Login;

public class LoginRequest : IRequest<ErrorOr<LoginResponse>>
{
    public required string Email { get; set; }
    public required string Password { get; set; }
}

public class LoginResponse
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
}

public class LoginRequestHandler(
    ApiContext context,
    IJwtService jwtService)
    : IRequestHandler<LoginRequest, ErrorOr<LoginResponse>>
{
    public async ValueTask<ErrorOr<LoginResponse>> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await context.Set<User>().FirstOrDefaultAsync(x => x.Email == request.Email, cancellationToken);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
        {
            return new ErrorMessage { ErrorCode = ErrorCodes.INVALID_USERNAME_OR_PASSWORD, Message = "Invalid Username or Password" };
        }

        var accessToken = jwtService.GenerateToken([
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email)
        ]);

        var session = new Session
        {
            RefreshToken = jwtService.GenerateRefreshToken(),
            UserId = user.Id,
            EspiresAt = DateTime.UtcNow.AddDays(7)
        };

        await context.Set<Session>().AddAsync(session, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = session.RefreshToken
        };
    }
}
