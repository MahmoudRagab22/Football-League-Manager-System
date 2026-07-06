namespace LeagueManager.Application.DTOs.Auth
{
    public sealed record UserLoginDto
    {
        public required string Email { get; init; } = string.Empty;
        public required string Password { get; init; } = string.Empty;

    }
}
