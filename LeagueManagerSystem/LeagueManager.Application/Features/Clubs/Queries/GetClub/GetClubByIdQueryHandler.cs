using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Clubs;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;


namespace LeagueManager.Application.Features.Clubs.Queries.GetClub
{
    public sealed class GetClubByIdQueryHandler(IUnitOfWork _unitOfWork) : IQueryHandler<GetClubByIdQuery, ClubDto>
    {
        public async Task<ClubDto?> Handle(GetClubByIdQuery request, CancellationToken cancellationToken)
        {

            var clubDto = await _unitOfWork.Clubs
                .GetClubByIdAsync(request.Id);

            if (clubDto is null)
                throw new NotFoundException("Club", request.Id);

            return clubDto;
        }
    }
}
