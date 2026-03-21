using ApiTemplate.Config.Http;
using ApiTemplate.Config.IoC;
using ApiTemplate.Core.Common;
using Mediator;

namespace ApiTemplate.Features.Auth.Register;

public class RegisterEndpoint : IEndpoint
{
    public void Register(WebApplication app)
    {
        app.MapPost("register", static (RegisterRequest request, ISender sender, CancellationToken cancellationToken) => sender.Send(request, cancellationToken).ToResult())
            .AllowAnonymous()
            .WithTags("Auth")
            .Produces<RegisterResponse>()
            .Produces<ErrorMessage>(400);
    }
}