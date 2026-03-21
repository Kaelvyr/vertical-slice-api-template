using ApiTemplate.Config.Auth;
using ApiTemplate.Config.IoC;
using ApiTemplate.Services.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configuration = builder.Configuration;

services.AddOpenApi("v1", opt => opt.AddDocumentTransformer<BearerSecuritySchemeTransformer>());

services.AddCors(o => o.AddPolicy("CorsPolicy", builder =>
    {
        builder
            .WithOrigins(configuration.GetSection("Cors:Origins").Get<string[]>()!)
            .AllowAnyMethod()
            .AllowAnyHeader();
    }));

services.Configure<JwtOptions>(configuration.GetSection("Jwt"));

services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        var options = configuration.GetSection("Jwt").Get<JwtOptions>()!;
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key)),
            ValidateIssuer = true,
            ValidIssuer = options.Issuer,
            ValidateAudience = true,
            RequireAudience = true,
            ValidAudience = options.Audience,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.Zero
        };

        opt.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Cookies["Authorization"];
                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token; // Set token if found
                }
                return Task.CompletedTask;
            }
        };
    });

services
    .AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser()
        .Build());

services.AddDatabase(configuration);

services.AddHttpContextAccessor();
services.AddMediator(opt =>
{
    opt.ServiceLifetime = ServiceLifetime.Scoped;
});
services.AddSingleton<IJwtService, JwtService>();
services.AddScoped<ICurrentUserService, CurrentUserService>();

var app = builder.Build();

app.UseCors("CorsPolicy");

app.MapEndpoints();

app.MapOpenApi().AllowAnonymous();
app.MapScalarApiReference(opt =>
{
    opt.AddDocument("v1");
    opt.AddHttpAuthentication("Bearer", opt => opt.WithToken("your-bearer-token"));
    opt.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
}).AllowAnonymous();

app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();
app.Run();
