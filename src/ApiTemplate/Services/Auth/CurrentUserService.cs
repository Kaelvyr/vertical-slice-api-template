using System.Security.Claims;

namespace ApiTemplate.Services.Auth;

public interface ICurrentUserService
{
    Guid UserId { get; }
}

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public Guid UserId
    {
        get
        {
            var value = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)!;

            if (Guid.TryParse(value, out Guid userId))
            {
                return userId;
            }

            return Guid.Empty;
        }
    }
}
