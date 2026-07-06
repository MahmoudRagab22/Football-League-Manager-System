using LeagueManager.Application.DTOs.Common;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.Specification
{
    public sealed class LeagueSpecification : BaseSpecification<League>
    {
        public LeagueSpecification(QueryParameters p)
        {
            
            var search = p.Search?.ToLower();

            Criteria = l =>
                // Search
                (string.IsNullOrWhiteSpace(search) ||
                    l.Name.ToLower().Contains(search))

                // Filter
                && (!p.SeasonYear.HasValue || l.SeasonYear == p.SeasonYear.Value);


            // Sorting
            if (p.Sort == "name")
                AddOrderBy(l => l.Name);

            else if (p.Sort == "-name")
                AddOrderByDescending(l => l.Name);

            else if (p.Sort == "seasonyear")
                AddOrderBy(l => l.SeasonYear);

            else if (p.Sort == "-seasonyear")
                AddOrderByDescending(l => l.SeasonYear);

            else
                AddOrderBy(l => l.Name); // default

            // Paging
            ApplyPaging(p.PageNumber, p.PageSize);
        }
    }
}
