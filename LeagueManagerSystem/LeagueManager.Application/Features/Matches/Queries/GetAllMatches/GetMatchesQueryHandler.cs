using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Matches;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Matches;
using LeagueManager.Application.Specification;

namespace LeagueManager.Application.Features.Matches.Queries.GetAllMatches
{
    public sealed class GetMatchesQueryHandler(IUnitOfWork _unitOfWork)
    : IQueryHandler<GetMatchesQuery, PaginationResult<MatchDto>>
    {

        public async Task<PaginationResult<MatchDto>> Handle(
            GetMatchesQuery request,
            CancellationToken ct)
        {
            var spec = new MatchSpecification(request.Parameters);

            var items = await _unitOfWork.Matches.GetAllWithSpecAsync(spec);
            var count = await _unitOfWork.Matches.CountAsync(spec);

            return new PaginationResult<MatchDto>
            {
                Items = items.Select(m => m.ToDto()).ToList(),
                PageNumber = request.Parameters.PageNumber,
                PageSize = request.Parameters.PageSize,
                TotalCount = count
            };
        }
    }
}
