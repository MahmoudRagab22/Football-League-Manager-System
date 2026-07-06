using LeagueManager.Application.DTOs.Leagues;
using LeagueManager.Domain.Entities;
using System.Linq.Expressions;

namespace LeagueManager.Application.Mappings.ManualQueries.Leagues
{
    public static class LeagueQueries
    {
        public static Expression<Func<League, LeagueDto>> ToDtoProjection =>
            l => new LeagueDto
            {
                Id = l.Id,
                Name = l.Name,
                SeasonYear = l.SeasonYear,
                CreatedAt = l.CreatedAt,
                UpdatedAt = l.UpdatedAt,
                CreatedBy = l.CreatedBy,
                UpdatedBy = l.UpdatedBy,
            };
    }
}
