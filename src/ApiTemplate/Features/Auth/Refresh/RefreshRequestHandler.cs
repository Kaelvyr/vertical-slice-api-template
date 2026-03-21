using ApiTemplate.Context;
using ApiTemplate.Core.Common;
using ApiTemplate.Core.Entities.Auth;
using ApiTemplate.Services.Auth;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.Features.Auth.Refresh;

public record RefreshRequest(string RefreshToken) : IRequest<ErrorOr<AuthResponse>>;

public class RefreshRequestHandler(ApiContext context, IJwtService jwtService) : IRequestHandler<RefreshRequest, ErrorOr<AuthResponse>>
{
    public async ValueTask<ErrorOr<AuthResponse>> Handle(RefreshRequest request, CancellationToken cancellationToken)
    {
        var session = await context.Set<Session>()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.RefreshToken == request.RefreshToken, cancellationToken);

        if (session is null || session.EspiresAt <= DateTime.UtcNow)
        {
            return new ErrorMessage { ErrorCode = ErrorCodes.INVALID_USERNAME_OR_PASSWORD, Message = "Access Expired" };
        }

        var authResponse = jwtService.Generate(session.User);

        session.RefreshToken = authResponse.RefreshToken;

        context.Set<Session>().Update(session);
        await context.SaveChangesAsync(cancellationToken);

        return authResponse;
    }
}
