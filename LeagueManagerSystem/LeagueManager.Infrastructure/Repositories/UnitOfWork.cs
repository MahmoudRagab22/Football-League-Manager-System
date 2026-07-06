using LeagueManager.Application.IRepositories;
using LeagueManager.Infrastructure.Persistence.Data;

namespace LeagueManager.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LeagueDbContext _db;
        public IClubRepository Clubs { get; }
        public IPlayerRepository Players { get; }
        public IMatchRepository Matches { get; }
        public ITransferRepository Transfers { get; }
        public IStadiumRepository Stadiums { get; }
        public ILeagueRepository  Leagues{ get; }

        public UnitOfWork(
            LeagueDbContext db,
            IClubRepository clubRepository,
            IPlayerRepository playerRepository,
            IMatchRepository matchRepository,
            ITransferRepository transferRepository,
            IStadiumRepository stadiumRepository,
            ILeagueRepository leagueRepository
            )
        {
            _db = db;
            Clubs = clubRepository;
            Players = playerRepository;
            Matches = matchRepository;
            Transfers = transferRepository;
            Stadiums = stadiumRepository;
            Leagues = leagueRepository;
        }
        public async Task<int> SaveAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
