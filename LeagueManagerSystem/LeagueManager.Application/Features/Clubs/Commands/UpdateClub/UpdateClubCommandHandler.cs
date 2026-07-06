using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Clubs;

namespace LeagueManager.Application.Features.Clubs.Commands.UpdateClub
{
    public sealed class UpdateClubCommandHandler
    : ICommandHandler<UpdateClubCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateClubCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateClubCommand request, CancellationToken cancellationToken)
        {
            // Get Entity
            var club = await _unitOfWork.Clubs.GetByIdAsync(request.ClubId);

            if (club is null)
                throw new NotFoundException("Club", request.ClubId);

            // Update using extension method
            club.UpdateFromDto(request.Dto, request.UpdatedBy);

            //  Save
            await _unitOfWork.SaveAsync();
        }
    }
}
