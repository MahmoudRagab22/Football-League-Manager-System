using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Leagues;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Leagues.Queries.GetById
{
    public sealed class GetLeagueByIdQueryHandler(IUnitOfWork _unitOfWork) : IQueryHandler<GetLeagueByIdQuery, LeagueDto?>
    {
        public async Task<LeagueDto?> Handle(
            GetLeagueByIdQuery request,
            CancellationToken cancellationToken)
        {
            var league = await _unitOfWork.Leagues.GetLeagueByIdAsync(request.Id);

            if (league == null)
                throw new NotFoundException("League", request.Id);

            return league;
        }
    }
}
