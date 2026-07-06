namespace LeagueManager.Application.DTOs.Auth
{
    public sealed record AddRoleToUserRequest
    {
        public required string UserId { get; set; } = string.Empty;
        public required string Role { get; set; } = string.Empty;
    }
}
