using LeagueManager.Application.DTOs.Clubs;
using LeagueManager.Application.DTOs.Stadiums;
using LeagueManager.Domain.Entities;
using System.Linq.Expressions;

namespace LeagueManager.Application.Mappings.ManualQueries.Stadiums
{
    public static class StadiumQueries
    {
        public static Expression<Func<Stadium, StadiumDto>> ToDtoProjection =>
            s => new StadiumDto
            {
                Id = s.Id,
                Name = s.Name,
                Capacity = s.Capacity,
                PhotoUrl = s.PhotoUrl,
                PitchLength = s.PitchLength,
                PitchWidth = s.PitchWidth,
                Address = new AddressDto
                {
                    Street = s.Address.Street,
                    City = s.Address.City,
                    Country = s.Address.Country,
                    Zipcode = s.Address.Zipcode
                },
                CreatedAt = s.CreatedAt,
                CreatedBy = s.CreatedBy,
                UpdatedAt = s.UpdatedAt,
                UpdatedBy = s.UpdatedBy
            };
    }
}
