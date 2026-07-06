using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Players;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Players;
using LeagueManager.Application.Specification;

namespace LeagueManager.Application.Features.Players.Queries.GetAll
{
    public sealed class GetPlayersQueryHandler(IUnitOfWork _unitOfWork) : IQueryHandler<GetPlayersQuery, PaginationResult<PlayerDto>>
    {
        public async Task<PaginationResult<PlayerDto>> Handle(GetPlayersQuery request, CancellationToken cancellationToken)
        {
            var spec = new PlayerSpecification(request.Parameters);

            var items = await _unitOfWork.Players.GetAllWithSpecAsync(spec);
            var count = await _unitOfWork.Players.CountAsync(spec);

            return new PaginationResult<PlayerDto>
            {
                Items = items.Select(p => p.ToDto()).ToList(),
                PageNumber = request.Parameters.PageNumber,
                PageSize = request.Parameters.PageSize,
                TotalCount = count
            };
        }
    }
}
