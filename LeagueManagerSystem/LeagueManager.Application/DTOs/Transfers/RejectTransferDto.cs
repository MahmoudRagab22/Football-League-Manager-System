namespace LeagueManager.Application.DTOs.Transfers
{
    public sealed record RejectTransferDto
    {
        public required string Reason { get; init; }
    }
}
