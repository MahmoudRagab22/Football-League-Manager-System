using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Matches.Commands.CompleteMatch
{
    public sealed class CompleteMatchCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<CompleteMatchCommand>
    {

        public async Task Handle(CompleteMatchCommand request, CancellationToken ct)
        {
            var match = await _unitOfWork.Matches.GetByIdAsync(request.MatchId);

            if (match is null)
                throw new NotFoundException("Match", request.MatchId);

            match.CompleteMatch(request.HomeGoals, request.AwayGoals, request.UserId);

            await _unitOfWork.SaveAsync();
        }
    }
}
