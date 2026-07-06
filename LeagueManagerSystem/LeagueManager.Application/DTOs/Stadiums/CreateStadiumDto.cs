using LeagueManager.Application.DTOs.Clubs;

namespace LeagueManager.Application.DTOs.Stadiums
{
    public sealed record CreateStadiumDto
    {
        public required string Name { get; init; } 
        public required int Capacity { get; init; }
        public required int PitchLength { get; init; }
        public required int PitchWidth { get; init; }
        public string? PhotoUrl { get; init; }
        public required AddressDto Address { get; init; } 
    }
}
