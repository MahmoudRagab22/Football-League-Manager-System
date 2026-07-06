using LeagueManager.Application.DTOs.Matches;
using LeagueManager.Domain.Entities;
using System.Linq.Expressions;

namespace LeagueManager.Application.Mappings.ManualQueries.Matches
{
    public static class MatchQueries
    {
        public static Expression<Func<Match, MatchDto>> ToDtoProjection =>
            m => new MatchDto
            {
                Id = m.Id,
                HomeClubId = m.HomeClubId,
                AwayClubId = m.AwayClubId,
                StadiumId = m.StadiumId,
                Status = m.Status,
                LeagueId = m.LeagueId,
                MatchDate = m.MatchDate,
                Score = m.Score != null
                    ? new MatchScoreDto
                    {
                        AwayGoals = m.Score.AwayGoals,
                        HomeGoals = m.Score.HomeGoals
                    }
                    : null,
                CreatedAt = m.CreatedAt,
                UpdatedAt = m.UpdatedAt,
                CreatedBy = m.CreatedBy,
                UpdatedBy = m.UpdatedBy
            };
    }
}
