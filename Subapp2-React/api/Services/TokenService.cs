using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using QuizCraft.Api.Models;

namespace QuizCraft.Api.Services;

// Settings from the "Jwt" section in appsettings.json.
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "QuizCraft.Api";
    public string Audience { get; set; } = "QuizCraft.Client";
    public int ExpiresMinutes { get; set; } = 120;
}

// The claim names we put in the token. Program.cs tells JwtBearer to read names and roles from these.
public static class TokenClaims
{
    public const string UserId = JwtRegisteredClaimNames.Sub;
    public const string UserName = JwtRegisteredClaimNames.UniqueName;
    public const string Role = "role";
}

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(ApplicationUser user, IEnumerable<string> roles);
}

public class TokenService : ITokenService
{
    private readonly JwtSettings _settings;
    private readonly ILogger<TokenService> _logger;

    public TokenService(Microsoft.Extensions.Options.IOptions<JwtSettings> settings, ILogger<TokenService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public (string Token, DateTime ExpiresAt) CreateToken(ApplicationUser user, IEnumerable<string> roles)
    {
        var claims = new List<Claim>
        {
            new(TokenClaims.UserId, user.Id),
            new(TokenClaims.UserName, user.UserName ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        if (!string.IsNullOrEmpty(user.Email))
        {
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));
        }
        claims.AddRange(roles.Select(role => new Claim(TokenClaims.Role, role)));

        var expiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpiresMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        });

        _logger.LogInformation("JWT issued for user {UserName}, valid until {ExpiresAt:u}.", user.UserName, expiresAt);
        return (token, expiresAt);
    }
}
