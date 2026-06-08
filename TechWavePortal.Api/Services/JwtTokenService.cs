using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace TechWavePortal.Api.Services
{
    public class JwtTokenService
    {
        private readonly IConfiguration _configuration;

        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public (string Token, DateTime ExpiresAt) GenerateToken(string username)
        {
            var key =
                _configuration["Jwt:Key"] ??
                _configuration["Jwt__Key"];

            var issuer =
                _configuration["Jwt:Issuer"] ??
                _configuration["Jwt__Issuer"] ??
                "TechWavePortal.Api";

            var audience =
                _configuration["Jwt:Audience"] ??
                _configuration["Jwt__Audience"] ??
                "TechWavePortal.Mvc";

            var durationText =
                _configuration["Jwt:DurationInMinutes"] ??
                _configuration["Jwt__DurationInMinutes"] ??
                "60";

            if (string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException("JWT signing key is missing in configuration.");
            }

            var duration = int.Parse(durationText);

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(duration);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expires,
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return (tokenString, expires);
        }
    }
}