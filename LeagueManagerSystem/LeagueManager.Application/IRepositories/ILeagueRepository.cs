using LeagueManager.Application.DTOs.Leagues;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.IRepositories
{
    public interface ILeagueRepository : IRepository<League>
    {
        Task<LeagueDto?> GetLeagueByIdAsync(Guid id);
    }
}
