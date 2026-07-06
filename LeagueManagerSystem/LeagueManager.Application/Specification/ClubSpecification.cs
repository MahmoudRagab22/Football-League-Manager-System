using LeagueManager.Application.DTOs.Common;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.Specification
{
    public sealed class ClubSpecification : BaseSpecification<Club>
    {
        public ClubSpecification(QueryParameters p)
        {
            var search = p.Search?.ToLower();

            Criteria = c =>
                // Search
                (string.IsNullOrWhiteSpace(search) ||
                    c.Name.ToLower().Contains(search) ||
                    c.Address.Country.ToLower().Contains(search))

                // Filters
                && (!p.LeagueId.HasValue || c.LeagueId == p.LeagueId.Value)
                && (!p.StadiumId.HasValue || c.StadiumId == p.StadiumId.Value);


            // Sorting
            if (p.Sort == "name")
                AddOrderBy(c => c.Name);

            else if (p.Sort == "-name")
                AddOrderByDescending(c => c.Name);

            else if (p.Sort == "foundedyear")
                AddOrderBy(c => c.FoundedYear);

            else if (p.Sort == "-foundedyear")
                AddOrderByDescending(c => c.FoundedYear);

            else
                AddOrderBy(c => c.Name); // default

            // Paging
            ApplyPaging(p.PageNumber, p.PageSize);
        }
    }
}
