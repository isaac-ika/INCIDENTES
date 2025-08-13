using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApiIncidentes.Models;
using ApiIncidentes.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ApiIncidentes.Services.Implementations
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _settings;
        private readonly byte[] _key;

        public TokenService(IOptions<JwtSettings> opts)
        {
            _settings = opts.Value;
            _key = Encoding.ASCII.GetBytes(_settings.Key);
        }

        public string BuildAccessToken(string usuario, IEnumerable<Claim> claims)
        {
            var now = DateTime.UtcNow;
            var jwt = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims.Append(new Claim(ClaimTypes.Name, usuario)),
                notBefore: now,
                expires: now.AddMinutes(_settings.DurationInMinutes),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(_key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            );
            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }

        public string BuildRefreshToken()
        {
            return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        }

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidAudience = _settings.Audience,
                ValidateIssuer = true,
                ValidIssuer = _settings.Issuer,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(_key),
                ValidateLifetime = false    
            };
            var principal = tokenHandler.ValidateToken(token, validationParameters, out var securityToken);
            if (securityToken is not JwtSecurityToken jwt ||
                !jwt.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                return null;
            return principal;
        }
    }
}