using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Matches.Commands.ReschduleMatch
{
    public sealed class RescheduleMatchCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<RescheduleMatchCommand>
    {

        public async Task Handle(RescheduleMatchCommand request, CancellationToken ct)
        {
            var match = await _unitOfWork.Matches.GetByIdAsync(request.MatchId);

            if (match is null)
                throw new NotFoundException("Match", request.MatchId);

            match.Reschedule(request.NewDate, request.UserId);

            await _unitOfWork.SaveAsync();
        }
    }
}
