using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services;

public class JwtTokenService
{
    private readonly IConfiguration _cfg;
    public JwtTokenService(IConfiguration cfg) => _cfg = cfg;

    public string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Secret"] ??
        "YourSuperSecretMustBeAtLeast32CharactersLong!"
        ));
        var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken( 
            _cfg["Jwt:Issuer"] ?? "TaskManagerAPI",
            _cfg["Jwt:Audience"] ?? "TaskManagerClient",
            claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials : cred
         );
         return new JwtSecurityTokenHandler().WriteToken(token);
    }
public string GenerateRefreshToken()=>
Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
}