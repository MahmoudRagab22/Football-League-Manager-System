using LeagueManager.Application.DTOs.Leagues;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualQueries.Leagues;
using LeagueManager.Domain.Entities;
using LeagueManager.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Infrastructure.Repositories
{
    public sealed class LeagueRepository(LeagueDbContext _db) : Repository<League>(_db), ILeagueRepository
    {
        public async Task<LeagueDto?> GetLeagueByIdAsync(Guid id)
        {
            return await _db.Leagues
                .Where(l => l.Id == id)
                .Select(LeagueQueries.ToDtoProjection)
                .FirstOrDefaultAsync();
        }
    }
}
