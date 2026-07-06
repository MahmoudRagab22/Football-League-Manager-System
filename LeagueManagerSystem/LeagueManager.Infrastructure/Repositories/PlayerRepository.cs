using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Players;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualQueries.Players;
using LeagueManager.Domain.Entities;
using LeagueManager.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Infrastructure.Repositories
{
    public class PlayerRepository(LeagueDbContext db) : Repository<Player>(db), IPlayerRepository
    {
        private readonly LeagueDbContext _db = db;
        public async Task<int> CountByClubIdAsync(Guid clubId)
        {
            return await _db.Players
                .Where(p => p.Id == clubId)
                .CountAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _db.Players
                .AnyAsync(p => p.Id == id);
        }

        public async Task<PlayerDto?> GetPlayerByIdAsync(Guid id)
        {
            return await _db.Players
                .Where(p => p.Id == id)
                .Select(PlayerQueries.ToDtoProjection)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> IsPlayerInClub(Guid playerId, Guid clubId)
        {

            return await _db.Players
                .AnyAsync(p => p.Id == playerId && p.ClubId == clubId);

        }
        public IQueryable<Player> GetPlayersQuery(QueryParameters parameters)
        {
            IQueryable<Player> query = _db.Players;

            query = ApplySearching(query, parameters);
            query = ApplyFiltering(query, parameters);
            query = ApplySorting(query, parameters);

            return query;
        }
        private IQueryable<Player> ApplySearching(IQueryable<Player> query, QueryParameters parameters)
        {
            if (string.IsNullOrWhiteSpace(parameters.Search))
                return query;

            var search = parameters.Search.Trim().ToLower();

            return query.Where(p =>
                p.Name.ToLower().Contains(search) ||
                p.Nationality.ToLower().Contains(search));
        }

        private IQueryable<Player> ApplyFiltering(IQueryable<Player> query, QueryParameters parameters)
        {

            if (parameters.Position.HasValue)
            {
                query = query.Where(p => p.Position == parameters.Position.Value);
            }

            return query;

        }


        private IQueryable<Player> ApplySorting(IQueryable<Player> query, QueryParameters parameters)
        {
            if (string.IsNullOrWhiteSpace(parameters.Sort))
                return query;

            var sort = parameters.Sort.ToLower();

            return sort switch
            {
                "name" => query.OrderBy(p => p.Name),
                "-name" => query.OrderByDescending(p => p.Name),

                "height" => query.OrderBy(p => p.HeightInCm),
                "-height" => query.OrderByDescending(p => p.HeightInCm),

                "weight" => query.OrderBy(p => p.WeightInKg),
                "-weight" => query.OrderByDescending(p => p.WeightInKg),

                _ => query
            };
        }
    }
}
