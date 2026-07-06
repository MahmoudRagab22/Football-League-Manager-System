namespace LeagueManager.Application.DTOs.Auth
{
    public sealed record RevokeTokenDto
    {
        public string? Token { get; set; }
    }
}
