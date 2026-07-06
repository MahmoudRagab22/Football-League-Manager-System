using LeagueManager.Application.DTOs.Auth;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.Helpers;
using LeagueManager.Application.ServiceInterfaces;
using LeagueManager.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace LeagueManager.Infrastructure.Services
{
    public sealed class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JwtOptions _jwt;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<JwtOptions> jwt)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwt = jwt.Value;
        }

        public async Task<AuthResponse> RegisterAsync(UserRegisterationDto dto)
        {
            if (await _userManager.FindByEmailAsync(dto.Email) is not null)
                throw new BadRequestException("Email is already registered");

            if (await _userManager.FindByNameAsync(dto.Username) is not null)
                throw new BadRequestException("Username is already registered");

            var user = new ApplicationUser(
                dto.FirstName,
                dto.LastName,
                dto.Username,
                dto.Email);

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => e.Description);

                throw new BadRequestException(
                    string.Join(", ", errors));
            }

            if (!await _roleManager.RoleExistsAsync("User"))
                throw new BadRequestException("Role 'User' does not exist");

            await _userManager.AddToRoleAsync(user, "User");

            var jwtToken = await CreateJwtToken(user);

            return new AuthResponse
            {
                Email = user.Email!,
                Username = user.UserName!,
                IsAuthenticated = true,
                Roles = new List<string> { "User" },
                Token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                TokenExpiration = jwtToken.ValidTo
            };
        }

        public async Task<AuthResponse> LoginAsync(UserLoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user is null)
                throw new UnauthorizedException("Email or password is incorrect");

            var validPassword = await _userManager.CheckPasswordAsync(
                user,
                dto.Password);

            if (!validPassword)
                throw new UnauthorizedException("Email or password is incorrect");

            var jwtToken = await CreateJwtToken(user);

            var roles = await _userManager.GetRolesAsync(user);

            var response = new AuthResponse
            {
                Email = user.Email!,
                Username = user.UserName!,
                IsAuthenticated = true,
                Roles = roles.ToList(),
                Token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                TokenExpiration = jwtToken.ValidTo
            };

            if (user.RefreshTokens.Any(t => t.IsActive))
            {
                var activeRefreshToken =
                    user.RefreshTokens.First(t => t.IsActive);

                response.RefreshToken = activeRefreshToken.Token;
                response.RefreshTokenExpiration =
                    activeRefreshToken.ExpiresOn;
            }
            else
            {
                var refreshToken = GenerateRefreshToken();

                response.RefreshToken = refreshToken.Token;
                response.RefreshTokenExpiration =
                    refreshToken.ExpiresOn;

                user.RefreshTokens.Add(refreshToken);

                await _userManager.UpdateAsync(user);
            }

            return response;
        }

        public async Task<AuthResponse> RefreshTokenAsync(string token)
        {
            var user = await _userManager.Users
                .SingleOrDefaultAsync(u =>
                    u.RefreshTokens.Any(t => t.Token == token));

            if (user is null)
                throw new UnauthorizedException("Invalid refresh token");

            var refreshToken = user.RefreshTokens
                .Single(t => t.Token == token);

            if (!refreshToken.IsActive)
                throw new UnauthorizedException("Inactive refresh token");

            refreshToken.Revoke();

            var newRefreshToken = GenerateRefreshToken();

            user.RefreshTokens.Add(newRefreshToken);

            await _userManager.UpdateAsync(user);

            var jwtToken = await CreateJwtToken(user);

            var roles = await _userManager.GetRolesAsync(user);

            return new AuthResponse
            {
                Email = user.Email!,
                Username = user.UserName!,
                IsAuthenticated = true,
                Roles = roles.ToList(),
                Token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                TokenExpiration = jwtToken.ValidTo,
                RefreshToken = newRefreshToken.Token,
                RefreshTokenExpiration = newRefreshToken.ExpiresOn
            };
        }

        public async Task<bool> RevokeTokenAsync(string token)
        {
            var user = await _userManager.Users
                .SingleOrDefaultAsync(u =>
                    u.RefreshTokens.Any(t => t.Token == token));

            if (user is null)
                throw new NotFoundException("User", token);

            var refreshToken = user.RefreshTokens
                .Single(t => t.Token == token);

            if (!refreshToken.IsActive)
                return false;

            refreshToken.Revoke();

            await _userManager.UpdateAsync(user);

            return true;
        }

        public async Task AddRoleAsync(AddRoleToUserRequest request)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);

            if (user is null)
                throw new NotFoundException("User", request.UserId);

            if (!await _roleManager.RoleExistsAsync(request.Role))
                throw new BadRequestException("Role does not exist");

            if (await _userManager.IsInRoleAsync(user, request.Role))
                throw new BadRequestException(
                    "User already assigned to this role");

            var result = await _userManager.AddToRoleAsync(
                user,
                request.Role);

            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => e.Description);

                throw new BadRequestException(
                    string.Join(", ", errors));
            }
        }

        private async Task<JwtSecurityToken> CreateJwtToken(
            ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);

            var roles = await _userManager.GetRolesAsync(user);

            var roleClaims = roles
                .Select(role => new Claim(ClaimTypes.Role, role))
                .ToList();

            var claims = new[]
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    user.UserName!),

                new Claim(
                    JwtRegisteredClaimNames.Email,
                    user.Email!),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString()),

                new Claim("uid", user.Id)
            }
            .Union(userClaims)
            .Union(roleClaims);

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwt.Key));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            return new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    _jwt.DurationInMinutes),
                signingCredentials: credentials);
        }

        private static RefreshToken GenerateRefreshToken()
        {
            var randomNumber = new byte[32];

            RandomNumberGenerator.Fill(randomNumber);

            return new RefreshToken(
                Convert.ToBase64String(randomNumber),
                DateTime.UtcNow.AddDays(7));
        }
    }
}

