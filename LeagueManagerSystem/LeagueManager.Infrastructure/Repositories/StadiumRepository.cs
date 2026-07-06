using LeagueManager.Application.DTOs.Stadiums;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualQueries.Stadiums;
using LeagueManager.Domain.Entities;
using LeagueManager.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Infrastructure.Repositories
{
    public sealed class StadiumRepository(LeagueDbContext _db) : Repository<Stadium>(_db), IStadiumRepository
    {
        public async Task<StadiumDto?> GetStadiumByIdAsync(Guid id)
        {
            return await _db.Stadiums
              .Where(s => s.Id == id)
              .Select(StadiumQueries.ToDtoProjection)
              .FirstOrDefaultAsync();
        }
    }
}
