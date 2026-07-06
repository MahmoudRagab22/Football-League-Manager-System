
namespace LeagueManager.Application.DTOs.Transfers
{
    public sealed record CreateTransferDto
    {
        public required Guid PlayerId { get; init; }
        public Guid? FromClubId { get; init; }
        public required Guid ToClubId { get; init; }
        public required decimal TransferFee { get; init; }

    }
}
