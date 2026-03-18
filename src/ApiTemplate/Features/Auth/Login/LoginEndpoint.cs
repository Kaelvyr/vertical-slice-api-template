using ApiTemplate.Config.Http;
using ApiTemplate.Config.IoC;
using ApiTemplate.Core.Common;
using Mediator;

namespace ApiTemplate.Features.Auth.Login;

public class LoginEndpoint : IEndpoint
{
    public void Register(WebApplication app)
    {
        app.MapPost("login", static (LoginRequest request, ISender sender, CancellationToken cancellationToken) => sender.Send(request).ToResult())
            .AllowAnonymous()
            .WithTags("Auth")
            .Produces<LoginResponse>(200)
            .Produces<ErrorMessage>(400);
    }
}
