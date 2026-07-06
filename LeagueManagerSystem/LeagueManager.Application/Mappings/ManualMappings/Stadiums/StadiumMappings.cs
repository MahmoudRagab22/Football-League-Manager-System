using LeagueManager.Application.DTOs.Clubs;
using LeagueManager.Application.DTOs.Stadiums;
using LeagueManager.Domain.Entities;
using LeagueManager.Domain.ValueObjects;

namespace LeagueManager.Application.Mappings.ManualMappings.Stadiums
{
    public static class StadiumMappings
    {
        public static Stadium ToEntity(this CreateStadiumDto dto, string? createdBy)
        {
            var address = Address.Create(
                dto.Address.Street,
                dto.Address.City,
                dto.Address.Country,
                dto.Address.Zipcode);
            
            var stadium = Stadium.Create(
                dto.Name,
                dto.PhotoUrl,
                dto.Capacity,
                dto.PitchLength,
                dto.PitchWidth,
                createdBy,
                address);

            return stadium;
        }
        public static StadiumDto ToDto(this Stadium stadium)
        {
            return new StadiumDto
            {
                Id = stadium.Id,
                Name = stadium.Name,
                Capacity = stadium.Capacity,
                PhotoUrl = stadium.PhotoUrl,
                PitchLength = stadium.PitchLength,
                PitchWidth = stadium.PitchWidth,
                Address = new AddressDto
                {
                    Street = stadium.Address.Street,
                    City = stadium.Address.City,
                    Country = stadium.Address.Country,
                    Zipcode = stadium.Address.Zipcode
                },
                CreatedAt = stadium.CreatedAt,
                UpdatedAt = stadium.UpdatedAt,
                CreatedBy = stadium.CreatedBy,
                UpdatedBy = stadium.UpdatedBy
            };
        }

        public static void UpdateFromDto(this Stadium stadium, UpdateStadiumDto dto, string? updatedBy)
        {
            if (stadium.Name != dto.Name)
                stadium.UpdateName(dto.Name, updatedBy);

            if (stadium.Capacity != dto.Capacity)
                stadium.UpdateCapacity(dto.Capacity, updatedBy);

            if (stadium.PitchLength != dto.PitchLength || stadium.PitchWidth != dto.PitchWidth)
                stadium.UpdatePitchDimensions(dto.PitchLength, dto.PitchWidth, updatedBy);

            var photoUrl = string.IsNullOrWhiteSpace(dto.PhotoUrl)
                  ? null
                  : dto.PhotoUrl;

            if (stadium.PhotoUrl != dto.PhotoUrl)
                stadium.UpdatePhoto(dto.PhotoUrl, updatedBy);

            if (stadium.Address.Street != dto.Address.Street ||
                stadium.Address.City != dto.Address.City ||
                stadium.Address.Country != dto.Address.Country ||
                stadium.Address.Zipcode != dto.Address.Zipcode)
            {
                stadium.UpdateAddress(Address.Create(
                   dto.Address.Street,
                   dto.Address.City,
                   dto.Address.Country,
                   dto.Address.Zipcode), updatedBy);
            }
        }
    }
}
