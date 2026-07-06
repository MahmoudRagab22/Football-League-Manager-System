using System.Text.Json.Serialization;

namespace LeagueManager.Application.DTOs.Auth
{
    public sealed class AuthResponse
    {
        public string? Message { get; set; }
        public required bool IsAuthenticated { get; set; }
        public required string Username { get; set; } = string.Empty;
        public required string Email { get; set; } = string.Empty;
        public required List<string> Roles { get; set; } = new();
        public required string Token { get; set; } = string.Empty;
        public required DateTime TokenExpiration { get; set; }

        [JsonIgnore]
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiration { get; set; }
    }
}
