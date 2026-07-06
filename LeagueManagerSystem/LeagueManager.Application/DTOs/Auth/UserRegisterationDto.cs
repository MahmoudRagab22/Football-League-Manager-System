namespace LeagueManager.Application.DTOs.Auth
{
    public sealed record UserRegisterationDto
    {
        public required string FirstName { get; init; } = string.Empty;
        public required string LastName { get; init; } = string.Empty;
        public required string Email { get; init; } = string.Empty;
        public required string Username { get; init; } = string.Empty;
        public required string Password { get; init; } = string.Empty;
        public required string ConfirmPassword { get; init; } = string.Empty;

    }
}
