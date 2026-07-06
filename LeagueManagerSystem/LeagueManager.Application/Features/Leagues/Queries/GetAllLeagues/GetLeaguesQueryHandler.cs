using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Leagues;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Leagues;
using LeagueManager.Application.Specification;

namespace LeagueManager.Application.Features.Leagues.Queries.GetAllLeagues
{
    public sealed class GetLeaguesQueryHandler(IUnitOfWork _unitOfWork) : IQueryHandler<GetLeaguesQuery, PaginationResult<LeagueDto>>
    {

        public async Task<PaginationResult<LeagueDto>> Handle(
            GetLeaguesQuery request,
            CancellationToken ct)
        {
            var spec = new LeagueSpecification(request.Parameters);

            var items = await _unitOfWork.Leagues.GetAllWithSpecAsync(spec);
            var count = await _unitOfWork.Leagues.CountAsync(spec);

            return new PaginationResult<LeagueDto>
            {
                Items = items.Select(l => l.ToDto()).ToList(),
                PageNumber = request.Parameters.PageNumber,
                PageSize = request.Parameters.PageSize,
                TotalCount = count
            };
        }
    }
}
