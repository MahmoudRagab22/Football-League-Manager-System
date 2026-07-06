using LeagueManager.Application.DTOs.Common;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.Specification
{
    public sealed class TransferSpecification : BaseSpecification<Transfer>
    {
        public TransferSpecification(QueryParameters p)
        {
            // Filter
            Criteria = t =>
                (!p.PlayerId.HasValue || t.PlayerId == p.PlayerId.Value) &&
                (!p.FromClubId.HasValue || t.FromClubId == p.FromClubId.Value) &&
                (!p.ToClubId.HasValue || t.ToClubId == p.ToClubId.Value) &&
                (!p.TransferStatus.HasValue || t.Status == p.TransferStatus.Value);


            // Sorting
            if (p.Sort == "date")
                AddOrderBy(t => t.TransferDate);

            else if (p.Sort == "-date")
                AddOrderByDescending(t => t.TransferDate);

            else if (p.Sort == "fee")
                AddOrderBy(t => t.TransferFee);

            else if (p.Sort == "-fee")
                AddOrderByDescending(t => t.TransferFee);

            else
                AddOrderByDescending(t => t.CreatedAt); // default

            // Paging
            ApplyPaging(p.PageNumber, p.PageSize);
        }
    }
}
