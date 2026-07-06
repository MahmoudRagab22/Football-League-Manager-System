using LeagueManager.Domain.Enums;

namespace LeagueManager.Application.DTOs.Transfers
{
    public sealed record TransferDto
    {
        public required Guid Id { get; init; }
        public required Guid PlayerId { get; init; }
        public Guid? FromClubId { get; init; }
        public required Guid ToClubId { get; init; }
        public required decimal TransferFee { get; init; }
        public DateTime? TransferDate { get; init; }
        public required TransferStatus Status { get; init; }
        public string? RejectionReason { get; init; }
        public required DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public string? CreatedBy { get; init; }
        public string? UpdatedBy { get; init; }


    }
}
