using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.Features.Stadiums.Commands.DeleteStadium
{
    public sealed record DeleteStadiumCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<DeleteStadiumCommand>
    {
        public async Task Handle(
            DeleteStadiumCommand request,
            CancellationToken cancellationToken)
        {
            Stadium? stadium = await _unitOfWork.Stadiums.GetByIdAsync(request.Id);

            if (stadium == null)
                throw new NotFoundException("Stadium", request.Id);

            stadium.MarkAsDeleted(request.UserId);
            await _unitOfWork.SaveAsync();
        }
    }
}
