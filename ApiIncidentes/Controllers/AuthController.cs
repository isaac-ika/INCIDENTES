using System;
using System.Collections.Concurrent;
using System.Security.Claims;
using ApiIncidentes.Models.Dtos;
using ApiIncidentes.Models;
using ApiIncidentes.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiIncidentes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private static readonly ConcurrentDictionary<string, string> _refreshTokens
            = new();

        public AuthController(ITokenService tokenService)
            => _tokenService = tokenService;

        /// <summary>
        /// Autentica un usuario y devuelve un JWT + refresh token.
        /// </summary>
        /// <param name="req">Usuario y contraseña válidos.</param>
        /// <returns>
        /// 200 OK con <see cref="AuthResponse"/> si credenciales correctas; 
        /// 401 Unauthorized si fallan.
        /// </returns>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(401)]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            // TReemplaza con tu lógica real (BD).
            if (req.Usuario != "ADMIN12" || req.Contrasena != "ADMIN12")
                return Unauthorized(new { message = "Usuario o contraseña inválidos" });

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, req.Usuario)
            };

            var accessToken = _tokenService.BuildAccessToken(req.Usuario, claims);
            var refreshToken = _tokenService.BuildRefreshToken();

            _refreshTokens[req.Usuario] = refreshToken;

            return Ok(new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(
                                  HttpContext.RequestServices
                                             .GetRequiredService<Microsoft.Extensions.Options.IOptions<JwtSettings>>()
                                             .Value
                                             .DurationInMinutes
                              )
            });
        }

        /// <summary>
        /// Refresca el access token usando un refresh token válido.
        /// </summary>
        /// <param name="req">Contiene el refreshToken vigente.</param>
        /// <returns>
        /// 200 OK con nuevos tokens; 
        /// 400 BadRequest si el access token es inválido; 
        /// 401 Unauthorized si el refresh token no coincide.
        /// </returns>
        [HttpPost("refresh")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public IActionResult Refresh([FromBody] RefreshRequest req)
        {
            
            var expiredToken = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var principal = _tokenService.GetPrincipalFromExpiredToken(expiredToken);
            if (principal is null)
                return BadRequest("Token inválido");

            var usuario = principal.Identity!.Name!;
            if (!_refreshTokens.TryGetValue(usuario, out var savedRefresh)
                || savedRefresh != req.RefreshToken)
                return Unauthorized("Refresh token inválido");

            var newAccess = _tokenService.BuildAccessToken(usuario, principal.Claims);
            var newRefresh = _tokenService.BuildRefreshToken();
            _refreshTokens[usuario] = newRefresh;

            return Ok(new AuthResponse
            {
                AccessToken = newAccess,
                RefreshToken = newRefresh,
                ExpiresAt = DateTime.UtcNow.AddMinutes(
                                  HttpContext.RequestServices
                                             .GetRequiredService<Microsoft.Extensions.Options.IOptions<JwtSettings>>()
                                             .Value
                                             .DurationInMinutes
                              )
            });
        }

    }
}