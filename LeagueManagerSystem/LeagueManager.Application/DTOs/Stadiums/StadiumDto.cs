using LeagueManager.Application.DTOs.Clubs;

namespace LeagueManager.Application.DTOs.Stadiums
{
    public sealed record StadiumDto
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required int Capacity { get; init; }
        public required int PitchLength { get; init; }
        public required int PitchWidth { get; init; }
        public string? PhotoUrl { get; init; }
        public required AddressDto Address { get; init; }
        public required DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public string? CreatedBy { get; init; }
        public string? UpdatedBy { get; init; }
    }
}
