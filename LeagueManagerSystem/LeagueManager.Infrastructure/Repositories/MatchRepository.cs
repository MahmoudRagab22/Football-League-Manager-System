using LeagueManager.Application.IRepositories;
using LeagueManager.Domain.Entities;
using LeagueManager.Infrastructure.Persistence.Data;

namespace LeagueManager.Infrastructure.Repositories
{
    public class MatchRepository(LeagueDbContext _db) : Repository<Match>(_db), IMatchRepository
    {
    }
}
