using LeagueManager.Application.DTOs.Auth;

namespace LeagueManager.Application.ServiceInterfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(UserRegisterationDto dto);
        Task<AuthResponse> LoginAsync(UserLoginDto dto);
        Task AddRoleAsync(AddRoleToUserRequest dto);
        Task<AuthResponse> RefreshTokenAsync(string token);
        Task<bool> RevokeTokenAsync(string token);
    }
}
