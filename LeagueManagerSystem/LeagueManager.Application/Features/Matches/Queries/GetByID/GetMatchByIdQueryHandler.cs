using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Matches;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Matches;

namespace LeagueManager.Application.Features.Matches.Queries.GetByID
{
    public sealed class GetMatchByIdQueryHandler(IUnitOfWork _unitOfWork) : IQueryHandler<GetMatchByIdQuery, MatchDto?>
    {

        public async Task<MatchDto?> Handle(
            GetMatchByIdQuery request,
            CancellationToken ct)
        {
            var match = await _unitOfWork.Matches.GetByIdAsync(request.Id);

            if (match is null)
                throw new NotFoundException("Match", request.Id);

            return match.ToDto();
        }
    }
}
