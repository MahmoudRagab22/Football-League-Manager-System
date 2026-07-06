using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Players;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.IRepositories
{
    public interface IPlayerRepository : IRepository<Player>
    {
        Task<int> CountByClubIdAsync(Guid clubId);
        Task<bool> ExistsAsync(Guid id);
        Task<bool> IsPlayerInClub(Guid playerId, Guid clubId);
        IQueryable<Player> GetPlayersQuery(QueryParameters parameters);
        Task<PlayerDto?> GetPlayerByIdAsync(Guid id);
    }
}
