using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Stadiums;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Stadiums;
using LeagueManager.Application.Specification;

namespace LeagueManager.Application.Features.Stadiums.Queries.GetAll
{
    public sealed class GetStadiumsQueryHandler(IUnitOfWork _unitOfWork) : IQueryHandler<GetStadiumsQuery, PaginationResult<StadiumDto>>
    {
        public async Task<PaginationResult<StadiumDto>> Handle(
            GetStadiumsQuery request,
            CancellationToken ct)
        {
            var spec = new StadiumSpecification(request.Parameters);

            var items = await _unitOfWork.Stadiums.GetAllWithSpecAsync(spec);
            var count = await _unitOfWork.Stadiums.CountAsync(spec);

            return new PaginationResult<StadiumDto>
            {
                Items = items.Select(s => s.ToDto()).ToList(),
                PageNumber = request.Parameters.PageNumber,
                PageSize = request.Parameters.PageSize,
                TotalCount = count
            };
        }
    }
}
