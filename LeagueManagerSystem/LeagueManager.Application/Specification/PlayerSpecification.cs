using LeagueManager.Application.DTOs.Common;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.Specification
{
    public sealed class PlayerSpecification : BaseSpecification<Player>
    {
        public PlayerSpecification(QueryParameters p)
        {
            // Search and Filter
            Criteria = x =>
            (string.IsNullOrEmpty(p.Search) ||
                x.Name.ToLower().Contains(p.Search.ToLower()) ||
                x.Nationality.ToLower().Contains(p.Search.ToLower()))
            && (!p.Position.HasValue || x.Position == p.Position.Value)
            && (!p.ClubId.HasValue || x.ClubId == p.ClubId.Value);

            // Sorting
            if (p.Sort == "name")
                AddOrderBy(x => x.Name);

            else if (p.Sort == "-name")
                AddOrderByDescending(x => x.Name);

            else if (p.Sort == "height")
                AddOrderBy(x => x.HeightInCm);

            else if (p.Sort == "-height")
                AddOrderByDescending(x => x.HeightInCm);

            else
                AddOrderBy(x => x.Name);

            // Paging
            ApplyPaging(p.PageNumber, p.PageSize);
        }
    }
}
