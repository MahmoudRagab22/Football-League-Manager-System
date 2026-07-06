using LeagueManager.Application.DTOs.Matches;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.Mappings.ManualMappings.Matches
{
    public static class MatchMappings
    {
        public static Match ToEntity(this CreateMatchDto dto, string? createdBy)
        {
            var match = Match.Create(
                dto.HomeClubId,
                dto.AwayClubId,
                dto.StadiumId,
                dto.LeagueId,
                dto.MatchDate,
                createdBy);

            return match;
        }
        
        public static MatchDto ToDto(this Match match)
        {
            return new MatchDto
            {
                Id = match.Id,
                HomeClubId = match.HomeClubId,
                AwayClubId = match.AwayClubId,
                StadiumId = match.StadiumId,
                Status = match.Status,
                MatchDate = match.MatchDate,
                LeagueId = match.LeagueId,
                Score = match.Score != null
                  ? new MatchScoreDto
                  {
                      AwayGoals = match.Score.AwayGoals,
                      HomeGoals = match.Score.HomeGoals
                  }
                  : null,
                CreatedAt = match.CreatedAt,
                UpdatedAt = match.UpdatedAt,
                CreatedBy = match.CreatedBy,
                UpdatedBy = match.UpdatedBy,
            };
        }
        
        public static void RescheduleFromDto(this Match match, RescheduleMatchDto dto, string? updatedBy)
        {
            if (match.MatchDate != dto.NewDate)
            {
                match.Reschedule(dto.NewDate, updatedBy);
            }
        }
        public static void CompleteFromDto(this Match match, CompleteMatchDto dto, string? updatedBy)
        {
            match.CompleteMatch(dto.HomeGoals, dto.AwayGoals, updatedBy);
        }
    }
}
