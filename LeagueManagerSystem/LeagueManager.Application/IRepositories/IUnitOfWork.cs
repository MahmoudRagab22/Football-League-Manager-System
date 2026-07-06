namespace LeagueManager.Application.IRepositories
{
    public interface IUnitOfWork
    {
        IClubRepository Clubs { get; }
        IPlayerRepository Players { get; }
        IMatchRepository Matches { get; }
        ITransferRepository Transfers { get; }
        IStadiumRepository Stadiums { get; }
        ILeagueRepository Leagues { get; }
        Task<int> SaveAsync();

    }
}
