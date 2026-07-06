using LeagueManager.Application.DTOs.Auth;
using LeagueManager.Application.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LeagueManager.Application.ServiceInterfaces;

namespace LeagueManager.API.Controllers
{
    [AllowAnonymous]
    [Route("auth")]
    [ApiController]
    public sealed class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync(
            [FromBody] UserRegisterationDto dto)
        {
            var result = await _authService.RegisterAsync(dto);

            return StatusCode(
                StatusCodes.Status201Created,
                result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(
            [FromBody] UserLoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (!string.IsNullOrWhiteSpace(result.RefreshToken)
                && result.RefreshTokenExpiration.HasValue)
            {
                SetRefreshTokenInCookie(
                    result.RefreshToken,
                    result.RefreshTokenExpiration.Value);
            }

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("add-role")]
        public async Task<IActionResult> AddRoleAsync(
            [FromBody] AddRoleToUserRequest request)
        {
            await _authService.AddRoleAsync(request);

            return NoContent();
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshTokenAsync()
        {
            var refreshToken =
                Request.Cookies["refreshToken"];

            if (string.IsNullOrWhiteSpace(refreshToken))
                throw new BadRequestException(
                    "Refresh token is missing");

            var result =
                await _authService.RefreshTokenAsync(
                    refreshToken);

            if (!string.IsNullOrWhiteSpace(result.RefreshToken)
                && result.RefreshTokenExpiration.HasValue)
            {
                SetRefreshTokenInCookie(
                    result.RefreshToken,
                    result.RefreshTokenExpiration.Value);
            }

            return Ok(result);
        }

        [HttpPost("revoke-token")]
        public async Task<IActionResult> RevokeTokenAsync(
            [FromBody] RevokeTokenDto dto)
        {
            var token =
                dto.Token ??
                Request.Cookies["refreshToken"];

            if (string.IsNullOrWhiteSpace(token))
                throw new BadRequestException(
                    "Refresh token is required");

            var result =
                await _authService.RevokeTokenAsync(token);

            if (!result)
                throw new UnauthorizedException(
                    "Invalid refresh token");

            return Ok();
        }

        private void SetRefreshTokenInCookie(
            string refreshToken,
            DateTime expires)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expires.ToLocalTime()
            };

            Response.Cookies.Append(
                "refreshToken",
                refreshToken,
                cookieOptions);
        }
    }
}