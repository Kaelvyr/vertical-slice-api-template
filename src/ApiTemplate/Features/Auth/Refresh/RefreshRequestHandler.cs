using ApiTemplate.Context;
using ApiTemplate.Core.Common;
using ApiTemplate.Core.Entities;
using ApiTemplate.Features.Auth.Login;
using ApiTemplate.Services.Auth;
using Mediator;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ApiTemplate.Features.Auth.Refresh;

public record RefreshRequest(string RefreshToken) : IRequest<ErrorOr<LoginResponse>>;

public class RefreshRequestHandler(ApiContext context, IJwtService jwtService) : IRequestHandler<RefreshRequest, ErrorOr<LoginResponse>>
{
    public async ValueTask<ErrorOr<LoginResponse>> Handle(RefreshRequest request, CancellationToken cancellationToken)
    {
        var session = await context.Set<Session>()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.RefreshToken == request.RefreshToken, cancellationToken);

        if (session is null || session.EspiresAt <= DateTime.UtcNow)
        {
            return new ErrorMessage { ErrorCode = ErrorCodes.INVALID_USERNAME_OR_PASSWORD, Message = "Access Expired" };
        }

        var user = session.User;

        var accessToken = jwtService.GenerateToken([
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email)
        ]);

        session.RefreshToken = jwtService.GenerateRefreshToken();

        context.Set<Session>().Update(session);
        await context.SaveChangesAsync(cancellationToken);

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = session.RefreshToken
        };
    }
}
