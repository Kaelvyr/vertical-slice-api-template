using ApiTemplate.Context;
using ApiTemplate.Core.Common;
using ApiTemplate.Core.Entities.Auth;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.Features.Auth.Register;

public class RegisterRequest : IRequest<ErrorOr<RegisterResponse>>
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
}

public class RegisterResponse(User user)
{
    public Guid Id { get; set; } = user.Id;
    public string Username { get; set; } = user.Username;
    public string Email { set; get; } = user.Email;
}

public class RegisterRequestHandler(ApiContext context) : IRequestHandler<RegisterRequest, ErrorOr<RegisterResponse>>
{
    public async ValueTask<ErrorOr<RegisterResponse>> Handle(RegisterRequest request, CancellationToken cancellationToken)
    {
        var userSet = context.Set<User>();

        var existingEmail = await userSet.CountAsync(x => x.Email == request.Email, cancellationToken);
        if (existingEmail > 0)
            return new ErrorMessage { ErrorCode = ErrorCodes.EMAIL_ALREADY_REGISTERED, Message = "Email already registered" };

        var existingUsername = await userSet.CountAsync(x => x.Username == request.Username, cancellationToken);
        if (existingUsername > 0)
            return new ErrorMessage { ErrorCode = ErrorCodes.USERNAME_ALREADY_REGISTERED, Message = "Username already registered" };

        var user = new User
        {
            Id = Guid.CreateVersion7(),
            Username = request.Username,
            Email = request.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
        };

        await userSet.AddAsync(user, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return new RegisterResponse(user);
    }
}