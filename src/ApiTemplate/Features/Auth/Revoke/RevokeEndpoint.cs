using ApiTemplate.Config.Http;
using ApiTemplate.Config.IoC;
using ApiTemplate.Core.Common;
using ApiTemplate.Features.Auth.Register;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace ApiTemplate.Features.Auth.Revoke;

public class RevokeEndpoint : IEndpoint
{
    public void Register(WebApplication app)
    {
        app.MapDelete("revoke", static ([FromQuery(Name = "token")] string[] tokens, ISender sender, HttpContext context, CancellationToken cancellationToken) =>
            sender.Send(new RevokeRequest(context) { Tokens = [.. tokens] }, cancellationToken).ToResult()
            )
            .WithTags("Auth")
            .Produces<RegisterResponse>()
            .Produces<ErrorMessage>(400);
    }
}
