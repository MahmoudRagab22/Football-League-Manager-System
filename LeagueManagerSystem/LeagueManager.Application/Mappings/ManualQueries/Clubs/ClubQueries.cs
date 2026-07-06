using LeagueManager.Application.DTOs.Clubs;
using LeagueManager.Domain.Entities;
using System.Linq.Expressions;

namespace LeagueManager.Application.Mappings.ManualQueries.Clubs
{
    public static class ClubQueries
    {
        public static Expression<Func<Club, ClubDto>> ToDtoProjection =>
            c => new ClubDto
            {
                Id = c.Id,
                Name = c.Name,
                LeagueId = c.LeagueId,
                StadiumId = c.StadiumId,
                FoundedYear = c.FoundedYear,
                WebsiteUrl = c.WebsiteUrl,
                Address = new AddressDto
                {
                    Street = c.Address.Street,
                    City = c.Address.City,
                    Country = c.Address.Country,
                    Zipcode = c.Address.Zipcode
                },
                Links = c.Links == null
                  ? null
                  : new SocialLinksDto
                {
                      FacebookUrl = c.Links.FacebookUrl,
                      TwitterUrl = c.Links.TwitterUrl,
                      InstagramUrl = c.Links.InstagramUrl,
                      YoutubeUrl = c.Links.YoutubeUrl
                },
                PhotoUrl = c.PhotoUrl,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                CreatedBy = c.CreatedBy,
                UpdatedBy = c.UpdatedBy

            };
    }
}
