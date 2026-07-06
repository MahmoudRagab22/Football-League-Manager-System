using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Players;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Players.Queries.GetById
{
    public sealed class GetPlayerByIdQueryHandler(IUnitOfWork _unitOfWork) : IQueryHandler<GetPlayerByIdQuery, PlayerDto?>
    {
        public async Task<PlayerDto?> Handle(GetPlayerByIdQuery request, CancellationToken cancellationToken)
        {
            PlayerDto? player = await _unitOfWork.Players.GetPlayerByIdAsync(request.Id);

            if (player == null)
                throw new NotFoundException("Player", request.Id);

            return player;
        }
    }
}
