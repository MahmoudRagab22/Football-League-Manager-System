using LeagueManager.Application.Specification;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Infrastructure.Persistence
{
    public static class SpecificationEvaluator<T> where T : class
    {
        public static IQueryable<T> GetQuery(
            IQueryable<T> inputQuery,
            ISpecification<T> spec)
        {
            var query = inputQuery;

            // Criteria (Where)
            if (spec.Criteria is not null)
            {
                query = query.Where(spec.Criteria);
            }

            // Includes
            if (spec.Includes is not null && spec.Includes.Count > 0)
            {
                query = spec.Includes
                    .Aggregate(query, (current, include) => current.Include(include));
            }

            // Sorting
            if (spec.OrderBy is not null)
            {
                query = query.OrderBy(spec.OrderBy);
            }
            else if (spec.OrderByDescending is not null)
            {
                query = query.OrderByDescending(spec.OrderByDescending);
            }

            // Paging
            if (spec.IsPagingEnabled)
            {
                query = query
                    .Skip(spec.Skip)
                    .Take(spec.Take);
            }

            return query;
        }
    }
}
