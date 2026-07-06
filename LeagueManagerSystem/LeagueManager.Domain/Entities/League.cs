using LeagueManager.Domain.Entities.Common;
using LeagueManager.Domain.Entities.Marker;

namespace LeagueManager.Domain.Entities
{
    public class League : AuditableEntity, IAggregateRoot
    {
        public string Name { get; private set; } = string.Empty;
        public int SeasonYear { get; private set; }
        public bool IsDeleted { get; private set; } = false;

        private League() { }

        private League(string name, int seasonYear, string? createdBy)
        {
            Id = Guid.NewGuid();
            Name = name.Trim();
            SeasonYear = seasonYear;
            CreatedBy = createdBy;
            CreatedAt = DateTime.UtcNow;
        }

        public static League Create(string name, int seasonYear, string? createdBy)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("League name is required");

            var currentYear = DateTime.UtcNow.Year;

            if (seasonYear < 1950 || seasonYear > currentYear + 1)
                throw new Exception("Invalid season year");

            return new League(name, seasonYear, createdBy);
        }

        public void UpdateName(string name, string? updatedBy)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("League name is required");

            Name = name.Trim();
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsDeleted(string? updatedBy)
        {
            IsDeleted = true;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}