using ApiTemplate.Context;
using ApiTemplate.Core.Common;
using ApiTemplate.Core.Entities.Auth;
using Mediator;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ApiTemplate.Features.Auth.Revoke;

public class RevokeRequest(HttpContext context) : IRequest<ErrorOr<Empty>>
{
    public List<string> Tokens { get; init; } = null!;
    public Guid UserId => Guid.Parse(context.User.Claims.First(x => x.Type == ClaimTypes.NameIdentifier).Value);
}

public class RevokeRequestHandler(ApiContext context) : IRequestHandler<RevokeRequest, ErrorOr<Empty>>
{
    public async ValueTask<ErrorOr<Empty>> Handle(RevokeRequest request, CancellationToken cancellationToken)
    {
        var query = context.Set<Session>()
            .Where(x => x.UserId == request.UserId);

        if (request.Tokens is not null && request.Tokens.Count > 0)
        {
            query = query.Where(x => request.Tokens.Contains(x.RefreshToken));
        }

        await query.ExecuteDeleteAsync(cancellationToken);

        return Empty.Value;
    }
}
