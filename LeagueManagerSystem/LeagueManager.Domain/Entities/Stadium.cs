using LeagueManager.Domain.Entities.Common;
using LeagueManager.Domain.Entities.Marker;
using LeagueManager.Domain.ValueObjects;

namespace LeagueManager.Domain.Entities
{
    public class Stadium : AuditableEntity, IAggregateRoot
    {
        public string Name { get; private set; } = string.Empty;
        public int Capacity { get; private set; }
        public int PitchLength { get; private set; }
        public int PitchWidth { get; private set; }
        public bool IsDeleted { get; private set; } = false;
        public string? PhotoUrl { get; private set; }

        public Address Address { get; private set; } = default!;

        private Stadium()
        {
        }

        private Stadium(
            string name,
            string? photoUrl,
            int capacity,
            int pitchLength,
            int pitchWidth,
            string? createdBy,
            Address address)
        {
            Id = Guid.NewGuid();
            Name = name;
            PhotoUrl = photoUrl;
            Capacity = capacity;
            PitchLength = pitchLength;
            PitchWidth = pitchWidth;
            CreatedBy = createdBy;
            CreatedAt = DateTime.UtcNow;
            Address = address;
        }
        public static Stadium Create(
           string name,
           string? photoUrl,
           int capacity,
           int pitchLength,
           int pitchWidth,
           string? createdBy,
           Address address)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Stadium name is required");
            
            if (capacity < 3000)
                throw new Exception("Stadium capacity must be at least 3000 seats");

            if (address is null)
                throw new Exception("Address is required");

            if (pitchLength < 90 || pitchLength > 120)
                throw new Exception("Invalid pitch length");

            if (pitchWidth < 45 || pitchWidth > 90)
                throw new Exception("Invalid pitch width");

            if (pitchLength <= pitchWidth)
                throw new Exception("Pitch length must be greater than width");

            if (!string.IsNullOrWhiteSpace(photoUrl) && !Uri.IsWellFormedUriString(photoUrl, UriKind.Absolute))
                throw new Exception("Invalid photo URL");

            return new Stadium(name, photoUrl, capacity, pitchLength, pitchWidth, createdBy, address);
        }

        #region Update
        public void UpdateName(string name, string? updatedBy)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Stadium name is required");

            Name = name;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateCapacity(int capacity, string? updatedBy)
        {
            if (capacity < 3000)
                throw new Exception("Stadium capacity must be at least 3000 seats");

            Capacity = capacity;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdatePitchDimensions(int length, int width, string? updatedBy)
        {

            if (length < 90 || length > 120)
                throw new Exception("Invalid pitch length");

            if (width < 45 || width > 90)
                throw new Exception("Invalid pitch width");

            if (length <= width)
                throw new Exception("Pitch length must be greater than width");

            PitchLength = length;
            PitchWidth = width;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateAddress(Address address, string? updatedBy)
        {
            if (address is null)
                throw new Exception("Address is required");

            Address = address;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdatePhoto(string? photoUrl, string? updatedBy)
        {
            if (!string.IsNullOrWhiteSpace(photoUrl) && !Uri.IsWellFormedUriString(photoUrl, UriKind.Absolute))
                throw new Exception("Invalid photo URL");

            PhotoUrl = photoUrl;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        #endregion

        #region Soft Delete
        public void MarkAsDeleted(string? updatedBy)
        {
            IsDeleted = true;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        } 
        #endregion

    }
}
