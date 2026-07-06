using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Clubs.Commands.DeleteClub
{
    public sealed class DeleteClubCommandHandler
     : ICommandHandler<DeleteClubCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteClubCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteClubCommand request, CancellationToken cancellationToken)
        {
            var club = await _unitOfWork.Clubs
                .GetByIdAsync(request.ClubId);

            if (club is null)
                throw new NotFoundException("Club", request.ClubId);

            if (club.IsDeleted)
                throw new ConflictException("Club already deleted");

            // Soft Delete
            club.MarkAsDeleted(request.UserId);

            await _unitOfWork.SaveAsync();
        }
    }
}
