using LeagueManager.Application.DTOs.Stadiums;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.IRepositories
{
    public interface IStadiumRepository : IRepository<Stadium>
    {
        Task<StadiumDto?> GetStadiumByIdAsync(Guid id);
    }
}
