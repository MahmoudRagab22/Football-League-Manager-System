using LeagueManager.Domain.Entities.Marker;

namespace LeagueManager.Domain.ValueObjects
{
    public record Address : IValueObject
    {
        public string Street { get; init; } = string.Empty;
        public string City { get; init; } = string.Empty;
        public string Country { get; init; } = string.Empty;
        public string? Zipcode { get; init; } 

        private Address(string street, string city, string country, string? zipcode)
        {
            Street = street;
            City = city;
            Country = country;
            Zipcode = zipcode;
        }
        public static Address Create(
            string street,
            string city,
            string country,
            string? zipcode)
        {
            if (string.IsNullOrWhiteSpace(street))
                throw new Exception("Street is required");

            if (string.IsNullOrWhiteSpace(city))
                throw new Exception("City is required");

            if (string.IsNullOrWhiteSpace(country))
                throw new Exception("Country is required");

            if (zipcode is not null && zipcode.Length < 3)
                throw new Exception("Zipcode must be greater than or equal to 3 characters");

            return new Address(
            street,
            city,
            country,
            zipcode);
        }


    }
}
