
using LeagueManager.Application.DTOs.Players;
using LeagueManager.Domain.Entities;
using System.Linq.Expressions;

namespace LeagueManager.Application.Mappings.ManualQueries.Players
{
    public sealed class PlayerQueries
    {
        public static Expression<Func<Player, PlayerDto>> ToDtoProjection =>
            p => new PlayerDto
            {
                Id = p.Id,
                Name = p.Name,
                BirthDate = p.BirthDate,
                ClubId = p.ClubId,
                PhotoUrl = p.PhotoUrl,
                HeightInCm = p.HeightInCm,
                WeightInKg = p.WeightInKg,
                ShirtNo = p.ShirtNo,
                Position = p.Position,
                Stats = p.Stats == null 
                  ?new PlayerStatsDto
                  {
                      Appearances = p.Stats.Appearances,
                      Assists = p.Stats.Assists,
                      Goals = p.Stats.Goals
                  }
                  : null,
                Contract = p.Contract != null 
                  ? new PlayerContractDto
                   {
                         SalaryPerMonth = p.Contract.SalaryPerMonth,
                         StartDate = p.Contract.StartDate,
                         EndDate = p.Contract.EndDate,
                   }
                  : null,
                Nationality = p.Nationality,
                CreatedAt = p.CreatedAt,
                CreatedBy = p.CreatedBy,
                UpdatedAt = p.UpdatedAt,
                UpdatedBy = p.UpdatedBy
            };
    }
}
