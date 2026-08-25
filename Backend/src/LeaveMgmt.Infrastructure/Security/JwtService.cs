using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LeaveMgmt.Application.Interfaces;
using LeaveMgmt.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace LeaveMgmt.Infrastructure.Security;

public class JwtService : IJwtService
{
    // NOTE: hardcoded for this internship demo — move to configuration/environment
    // variable (e.g. appsettings.json + IConfiguration) before any real deployment.
    public const string Secret = "leave-mgmt-super-secret-key-change-in-prod-123456";

    public string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(ClaimTypes.Email, user.Email)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
