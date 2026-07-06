using LeagueManager.Application.DTOs.Transfers;
using LeagueManager.Domain.Entities;
using System.Linq.Expressions;

namespace LeagueManager.Application.Mappings.ManualQueries.Transfers
{
    public static class TransferQueries
    {
        public static Expression<Func<Transfer, TransferDto>> ToDtoProjection =>
            t => new TransferDto
            {
                Id = t.Id,
                ToClubId = t.ToClubId,
                FromClubId = t.FromClubId,
                Status = t.Status,
                RejectionReason = t.RejectionReason,
                TransferDate = t.TransferDate,
                PlayerId = t.PlayerId,
                TransferFee = t.TransferFee,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                CreatedBy = t.CreatedBy,
                UpdatedBy = t.UpdatedBy
            };
    }
}
