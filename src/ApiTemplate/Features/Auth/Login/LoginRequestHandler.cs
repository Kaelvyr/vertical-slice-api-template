using ApiTemplate.Context;
using ApiTemplate.Core.Common;
using ApiTemplate.Core.Entities.Auth;
using ApiTemplate.Services.Auth;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.Features.Auth.Login;

public class LoginRequest : IRequest<ErrorOr<AuthResponse>>
{
    public required string Email { get; set; }
    public required string Password { get; set; }
}

public class LoginRequestHandler(
    ApiContext context,
    IJwtService jwtService)
    : IRequestHandler<LoginRequest, ErrorOr<AuthResponse>>
{
    public async ValueTask<ErrorOr<AuthResponse>> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await context.Set<User>().FirstOrDefaultAsync(x => x.Email == request.Email, cancellationToken);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
        {
            return new ErrorMessage { ErrorCode = ErrorCodes.INVALID_USERNAME_OR_PASSWORD, Message = "Invalid Username or Password" };
        }

        var authResponse = jwtService.Generate(user);

        var session = new Session
        {
            RefreshToken = authResponse.RefreshToken,
            UserId = user.Id,
            EspiresAt = DateTime.UtcNow.AddDays(7)
        };

        await context.Set<Session>().AddAsync(session, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return authResponse;
    }
}
