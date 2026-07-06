using LeagueManager.Application.DTOs.Clubs;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualQueries.Clubs;
using LeagueManager.Domain.Entities;
using LeagueManager.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Infrastructure.Repositories
{
    public sealed class ClubRepository(LeagueDbContext _db) : Repository<Club>(_db), IClubRepository
    {
        private IQueryable<Club> ApplySearching(IQueryable<Club> query, QueryParameters parameters)
        {
            if (string.IsNullOrWhiteSpace(parameters.Search))
                return query;

            string search = parameters.Search.Trim().ToLower();

            query = query.Where(c => c.Name.ToLower().Contains(search) ||
                    (c.Address.Country.ToLower().Contains(search)));

            return query;

            
        }
        private IQueryable<Club> ApplySorting(IQueryable<Club> query, QueryParameters parameters)
        {
            if (!string.IsNullOrWhiteSpace(parameters.Sort))
            {
                if (string.IsNullOrWhiteSpace(parameters.Sort))
                    return query.OrderBy(c => c.Name);

                var sort = parameters.Sort.ToLower();

                query = sort switch
                {
                    "name" => query.OrderBy(c => c.Name),
                    "-name" => query.OrderByDescending(c => c.Name),

                    "foundedYear" => query.OrderBy(c => c.FoundedYear).ThenBy(c => c.Name),
                    "-foundedYear" => query.OrderByDescending(c => c.FoundedYear).ThenByDescending(c => c.Name),

                    _ => query.OrderBy(c => c.Name)

                };
            }
            return query;
        }
        public IQueryable<Club> BuildClubsQuery(QueryParameters parameters)
        {
            IQueryable<Club> query = _db.Clubs;

            query = ApplySearching(query, parameters);

            query = ApplySorting(query, parameters);

            return query;
            
        }

        public async Task<ClubDto?> GetClubByIdAsync(Guid id)
        {
            return await _db.Clubs
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(ClubQueries.ToDtoProjection)
                .FirstOrDefaultAsync();
        }
    }
}
