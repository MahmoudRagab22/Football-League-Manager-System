using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Leagues.Commands.DeleteLeague
{
    public sealed class DeleteLeagueCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<DeleteLeagueCommand>
    {
        public async Task Handle(
            DeleteLeagueCommand request,
            CancellationToken cancellationToken)
        {
            var league = await _unitOfWork.Leagues.GetByIdAsync(request.LeagueId);

            if (league == null)
                throw new NotFoundException("League", request.LeagueId);

            if (league.IsDeleted)
                throw new ConflictException("League already deleted");

            league.MarkAsDeleted(request.UserId);
            await _unitOfWork.SaveAsync();
        }
    }
}
