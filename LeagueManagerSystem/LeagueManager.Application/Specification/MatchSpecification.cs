using LeagueManager.Application.DTOs.Common;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.Specification
{
    public sealed class MatchSpecification : BaseSpecification<Match>
    {
        public MatchSpecification(QueryParameters p)
        {
            var search = p.Search?.ToLower();

            Criteria = m =>
                // Filters
                (!p.LeagueId.HasValue || m.LeagueId == p.LeagueId.Value) &&
                (!p.StadiumId.HasValue || m.StadiumId == p.StadiumId.Value) &&
                (!p.MatchStatus.HasValue || m.Status == p.MatchStatus.Value) &&
                (!p.FromDate.HasValue || m.MatchDate >= p.FromDate.Value) &&
                (!p.ToDate.HasValue || m.MatchDate <= p.ToDate.Value) &&

                // Search
                (string.IsNullOrEmpty(search) ||
                    m.HomeClubId.ToString().Contains(search) ||
                    m.AwayClubId.ToString().Contains(search));

            // Sorting

            if (p.Sort == "date")
                AddOrderBy(m => m.MatchDate);

            else if (p.Sort == "-date")
                AddOrderByDescending(m => m.MatchDate);

            else
                AddOrderBy(m => m.MatchDate); // default

            // Paging
            ApplyPaging(p.PageNumber, p.PageSize);
        }
    }
}
