using LeagueManager.Domain.Enums;

namespace LeagueManager.Application.DTOs.Players
{
    public sealed record CreatePlayerDto
    {
        public required string Name { get; init; }

        public int? ShirtNo { get; init; }
        public int? HeightInCm { get; init; }
        public int? WeightInKg { get; init; }

        public string? PhotoUrl { get; init; }
        public DateOnly? BirthDate { get; init; }

        public required string Nationality { get; init; }
        public required PlayerPosition Position { get; init; }

        public Guid? ClubId { get; init; }

        public PlayerStatsDto? Stats { get; init; }
        public PlayerContractDto? Contract { get; init; }
    }
}
