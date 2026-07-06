using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Matches.Commands.CancelMatch
{
    public sealed class CancelMatchCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<CancelMatchCommand>
    {

        public async Task Handle(CancelMatchCommand request, CancellationToken ct)
        {
            var match = await _unitOfWork.Matches.GetByIdAsync(request.MatchId);

            if (match is null)
                throw new NotFoundException("Match", request.MatchId);

            match.Cancel(request.UserId);

            await _unitOfWork.SaveAsync();
        }
    }
}
