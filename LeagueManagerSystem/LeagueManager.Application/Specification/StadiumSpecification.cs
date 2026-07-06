using LeagueManager.Application.DTOs.Common;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.Specification
{
    public sealed class StadiumSpecification : BaseSpecification<Stadium>
    {
        public StadiumSpecification(QueryParameters p)
        {
            // Search
            var search = p.Search?.Trim().ToLower();

            Criteria = s =>
                string.IsNullOrWhiteSpace(search) ||
                s.Name.ToLower().Contains(search) ||
                s.Address.City.ToLower().Contains(search);

            // Sorting
            if (p.Sort == "name")
                AddOrderBy(s => s.Name);

            else if (p.Sort == "-name")
                AddOrderByDescending(s => s.Name);

            else if (p.Sort == "capacity")
                AddOrderBy(s => s.Capacity);

            else if (p.Sort == "-capacity")
                AddOrderByDescending(s => s.Capacity);

            else
                AddOrderBy(s => s.Name);

            // Paging
            ApplyPaging(p.PageNumber, p.PageSize);
        }
    }
}
