using ApiTemplate.Core.Entities.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ApiTemplate.Services.Auth;

public record AuthResponse(string AccessToken, string RefreshToken);

public interface IJwtService
{
    AuthResponse Generate(User user);
    string GenerateToken(List<Claim> claims);
    string GenerateRefreshToken();
}

public class JwtService(IOptions<JwtOptions> options) : IJwtService
{
    public AuthResponse Generate(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
        };
        var accessToken = GenerateToken(claims);
        var refreshToken = GenerateRefreshToken();
        return new AuthResponse(accessToken, refreshToken);
    }

    public string GenerateToken(List<Claim> claims)
    {
        var key = Encoding.ASCII.GetBytes(options.Value.Key);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature),
            Audience = options.Value.Audience,
            Issuer = options.Value.Issuer,
        };
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public string GenerateRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
}

public class JwtOptions
{
    public required string Key { get; set; }
    public required string Issuer { get; set; }
    public required string Audience { get; set; }
}