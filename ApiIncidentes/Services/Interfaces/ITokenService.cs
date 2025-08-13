using System.Security.Claims;

namespace ApiIncidentes.Services.Interfaces
{
    public interface ITokenService
    {
        string BuildAccessToken(string usuario, IEnumerable<Claim> claims);
        string BuildRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}