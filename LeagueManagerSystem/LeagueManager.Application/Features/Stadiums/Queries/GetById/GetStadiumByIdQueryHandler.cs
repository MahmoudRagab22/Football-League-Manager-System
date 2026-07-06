using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Stadiums;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Stadiums.Queries.GetById
{
    public sealed class GetStadiumByIdQueryHandler(IUnitOfWork _unitOfWork) : IQueryHandler<GetStadiumByIdQuery, StadiumDto?>
    {
        public async Task<StadiumDto?> Handle(
            GetStadiumByIdQuery request,
            CancellationToken cancellationToken)
        {

            var stadium = await _unitOfWork.Stadiums.GetStadiumByIdAsync(request.Id);

            if (stadium == null)
                throw new NotFoundException("Stadium", request.Id);

            return stadium;

        }
    }
}
