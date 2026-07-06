using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Clubs;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualQueries.Clubs;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Application.Features.Clubs.Queries.GetAllClubs
{
    public sealed class GetClubsQueryHandler(IUnitOfWork _unitOfWork) : IQueryHandler<GetClubsQuery, PaginationResult<ClubDto>>
    {
        public async Task<PaginationResult<ClubDto>> Handle(GetClubsQuery request, CancellationToken cancellationToken)
        {
            var parameters = request.Parameters;

            var pageNumber = parameters.PageNumber <= 0 ? 1 : parameters.PageNumber;
            var pageSize = parameters.PageSize <= 0 ? 1 : parameters.PageSize;

            pageSize = Math.Min(pageSize, 50);

            var query = _unitOfWork.Clubs.BuildClubsQuery(parameters);

            var totalCount = await query.CountAsync();

            var skip = (pageNumber - 1) * pageSize;

            var items = await query
                 .Skip(skip)
                 .Take(pageSize)
                 .Select(ClubQueries.ToDtoProjection)
                 .ToListAsync();

            return new PaginationResult<ClubDto>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}
