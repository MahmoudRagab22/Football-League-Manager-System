using LeagueManager.Application.IRepositories;
using LeagueManager.Domain.Entities;
using LeagueManager.Infrastructure.Persistence.Data;

namespace LeagueManager.Infrastructure.Repositories
{
    public class TransferRepository(LeagueDbContext _db) : Repository<Transfer>(_db), ITransferRepository
    {
    }
}
