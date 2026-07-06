using LeagueManager.Application.DTOs.Clubs;
using LeagueManager.Domain.Entities;
using LeagueManager.Domain.ValueObjects;

namespace LeagueManager.Application.Mappings.ManualMappings.Clubs
{
    public static class ClubMappings
    {
        public static Club ToEntity(this CreateClubDto dto, string? createdBy)
        {
            var websiteUrl = string.IsNullOrWhiteSpace(dto.WebsiteUrl)
                ? null
                : dto.WebsiteUrl;

            var photoUrl = string.IsNullOrWhiteSpace(dto.PhotoUrl)
                ? null
                : dto.PhotoUrl;

            var address = Address.Create(
              dto.Address.Street,
              dto.Address.City,
              dto.Address.Country,
              dto.Address.Zipcode
              );

            var club = Club.Create(
                dto.Name,
                dto.PhotoUrl,
                createdBy,
                dto.WebsiteUrl,
                dto.FoundedYear,
                dto.StadiumId,
                address,
                dto.LeagueId
            );

            if (dto.Links is not null)
            {
                var links = SocialLinks.Create(
                    dto.Links.FacebookUrl,
                    dto.Links.TwitterUrl,
                    dto.Links.InstagramUrl,
                    dto.Links.YoutubeUrl
                );

                club.UpdateSocialLinks(links, createdBy);
            }

            return club;
        }
        public static ClubDto ToDto(this Club club)
        {
            return new ClubDto
            {
                Id = club.Id,
                Name = club.Name,
                Address = new AddressDto
                {
                    Street = club.Address.Street,
                    City = club.Address.City,
                    Country = club.Address.Country,
                    Zipcode = club.Address.Zipcode
                },
                StadiumId = club.StadiumId,
                LeagueId = club.LeagueId,
                PhotoUrl = club.PhotoUrl,
                WebsiteUrl = club.WebsiteUrl,
                FoundedYear = club.FoundedYear,
                Links = club.Links is null ? null : new SocialLinksDto
                {
                    FacebookUrl = club.Links.FacebookUrl,
                    TwitterUrl = club.Links.TwitterUrl,
                    InstagramUrl = club.Links.InstagramUrl,
                    YoutubeUrl = club.Links.YoutubeUrl,
                },
                CreatedAt = club.CreatedAt,
                UpdatedAt = club.UpdatedAt,
                CreatedBy = club.CreatedBy,
                UpdatedBy = club.UpdatedBy,
            };
        }
        public static void UpdateFromDto(this Club club, UpdateClubDto dto, string? updatedBy)
        {
            if (club.Name != dto.Name)
                club.UpdateName(dto.Name, updatedBy);

            if(club.FoundedYear != dto.FoundedYear)
                club.UpdateFoundedYear(dto.FoundedYear, updatedBy);

            if (club.StadiumId != dto.StadiumId)
                club.ChangeStadium(dto.StadiumId, updatedBy);

            if (club.WebsiteUrl != dto.WebsiteUrl)
                club.UpdateWebsite(dto.WebsiteUrl, updatedBy);

            if (club.Address.Street != dto.Address.Street ||
                club.Address.City != dto.Address.City ||
                club.Address.Country != dto.Address.Country ||
                club.Address.Zipcode != dto.Address.Zipcode)
            {
                club.UpdateAddress(Address.Create(
                dto.Address.Street,
                dto.Address.City,
                dto.Address.Country,
                dto.Address.Zipcode), updatedBy);
            }


            if (dto.Links is null)
            {
                club.UpdateSocialLinks(null, updatedBy);
            }
            else
            {
                var links = SocialLinks.Create(
                    dto.Links.FacebookUrl,
                    dto.Links.TwitterUrl,
                    dto.Links.InstagramUrl,
                    dto.Links.YoutubeUrl
                );

                club.UpdateSocialLinks(links, updatedBy);
            }

        }
    }
   
}
