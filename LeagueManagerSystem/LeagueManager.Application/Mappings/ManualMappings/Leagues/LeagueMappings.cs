using LeagueManager.Application.DTOs.Leagues;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.Mappings.ManualMappings.Leagues
{
    public static class LeagueMappings
    {
        public static League ToEntity(this CreateLeagueDto dto, string? createdBy)
        {
            var league = League.Create(
                dto.Name,
                dto.SeasonYear,
                createdBy);

            return league;
        }

        public static LeagueDto ToDto(this League league)
        {
            return new LeagueDto
            {
                Id = league.Id,
                Name = league.Name,
                SeasonYear = league.SeasonYear,
                CreatedAt = league.CreatedAt,
                CreatedBy = league.CreatedBy,
                UpdatedAt = league.UpdatedAt,
                UpdatedBy = league.UpdatedBy,
            };
        }

        public static void UpdateFromDto(this League league, UpdateLeagueDto dto, string? updatedBy)
        {
            if (league.Name != dto.Name)
                league.UpdateName(dto.Name, updatedBy);
        }

    }
}
