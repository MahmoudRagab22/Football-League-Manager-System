using LeagueManager.Application.DTOs.Clubs;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.IRepositories
{
    public interface IClubRepository : IRepository<Club>
    {
        IQueryable<Club> BuildClubsQuery(QueryParameters queryParameters);

        Task<ClubDto?> GetClubByIdAsync(Guid id);
    }
}
