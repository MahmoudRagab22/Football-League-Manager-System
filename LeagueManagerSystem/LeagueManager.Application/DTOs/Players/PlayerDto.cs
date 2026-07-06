using LeagueManager.Domain.Enums;

namespace LeagueManager.Application.DTOs.Players
{
    public sealed record PlayerDto
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public int? ShirtNo { get; init; }
        public int? HeightInCm { get; init; }
        public int? WeightInKg { get; init; }
        public string? PhotoUrl { get; init; }
        public DateOnly? BirthDate { get; init; }
        public required string Nationality { get; init; }
        public required PlayerPosition Position { get; init; }
        public PlayerStatsDto? Stats { get; init; }
        public PlayerContractDto? Contract { get; init; }
        public Guid? ClubId { get; init; }
        public required DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public string? CreatedBy { get; init; }
        public string? UpdatedBy { get; init; }
    }
    public sealed record PlayerStatsDto
    {
        public required int Appearances { get; init; }
        public required int Goals { get; init; }
        public required int Assists { get; init; }
    }
    public sealed record PlayerContractDto
    {
        public required DateTime StartDate { get; init; }
        public DateTime? EndDate { get; init; }
        public required decimal SalaryPerMonth { get; init; }
    }
}
