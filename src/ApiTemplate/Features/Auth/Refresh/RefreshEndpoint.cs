using ApiTemplate.Config.Http;
using ApiTemplate.Config.IoC;
using ApiTemplate.Core.Common;
using ApiTemplate.Services.Auth;
using Mediator;

namespace ApiTemplate.Features.Auth.Refresh;

public class RefreshEndpoint : IEndpoint
{
    public void Register(WebApplication app)
    {
        app.MapPut("refresh", static (RefreshRequest request, ISender sender, CancellationToken cancellationToken) => sender.Send(request, cancellationToken).ToResult())
            .AllowAnonymous()
            .WithTags("Auth")
            .Produces<AuthResponse>(200)
            .Produces<ErrorMessage>(400);
    }
}
