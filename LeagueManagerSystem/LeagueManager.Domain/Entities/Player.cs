using LeagueManager.Domain.Entities.Common;
using LeagueManager.Domain.Entities.Marker;
using LeagueManager.Domain.Enums;
using LeagueManager.Domain.ValueObjects;

namespace LeagueManager.Domain.Entities
{
    public class Player : AuditableEntity, IAggregateRoot
    {
        public string Name { get; private set; } = string.Empty;
        public int? ShirtNo { get; private set; }
        public int? HeightInCm { get; private set; }
        public int? WeightInKg { get; private set; }
        public string? PhotoUrl { get; private set; }
        public DateOnly? BirthDate { get; private set; } 
        public string Nationality { get; private set; } = string.Empty;
        public PlayerPosition Position { get; private set; } = default!;
        public PlayerStats? Stats { get; private set; } 
        public PlayerContract? Contract { get; private set; }
        public bool IsDeleted { get; private set; } = false;
        public Guid? ClubId { get; private set; }

        private Player()
        {

        }
        private Player(
            string name,
            int? shirtNo,
            string? photoUrl,
            int? heightInCm,
            int? weightInKg,
            DateOnly? birthDate,
            string? createdBy,
            string nationality,
            PlayerPosition playerPosition)
        {
            Id = Guid.NewGuid();
            Name = name;
            ShirtNo = shirtNo;
            PhotoUrl = photoUrl;
            HeightInCm = heightInCm;
            WeightInKg = weightInKg;
            BirthDate = birthDate;
            CreatedBy = createdBy;
            CreatedAt = DateTime.UtcNow;
            Nationality = nationality;
            ClubId = null;
            Position = playerPosition;
        }

        public static Player Create(
            string name,
            int? shirtNo,
            string? photoUrl,
            int? heightInCm,
            int? weightInKg,
            DateOnly? birthDate,
            string? createdBy,
            string nationality,
            PlayerPosition playerPosition)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Player name is required");

            if (string.IsNullOrWhiteSpace(nationality))
                throw new Exception("Player nationality is required");

            if (shirtNo is not null && (shirtNo < 1 || shirtNo > 99))
                throw new Exception("Invalid shirt number");

            if (birthDate is not null && birthDate > DateOnly.FromDateTime(DateTime.UtcNow))
                throw new Exception("Invalid birth date");

            if (heightInCm is not null && heightInCm < 145)
                throw new Exception("Invalid height");

            if (weightInKg is not null && weightInKg < 40)
                throw new Exception("Invalid weight");

            if (!string.IsNullOrWhiteSpace(photoUrl) && !Uri.IsWellFormedUriString(photoUrl, UriKind.Absolute))
                throw new Exception("Invalid photo URL");

            if (!Enum.IsDefined(typeof(PlayerPosition), playerPosition))
                throw new Exception("Invalid position");

            return new Player(name, shirtNo, photoUrl, heightInCm, weightInKg, birthDate, createdBy, nationality, playerPosition);
        }
        public void AssignToClub(Guid clubId)
        {
            if (clubId == Guid.Empty)
                throw new Exception("Invalid club");

            if (ClubId == clubId)
                return;

            if (ClubId is not null)
                throw new Exception("Player already assigned to a club");

            ClubId = clubId;
        }
        public void RemoveFromClub()
        {
            ClubId = null;
        }

        #region Update
        public void UpdateName(string name, string? updatedBy)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Player name is required");

            Name = name;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateShirtNo(int? shirtNo, string? updatedBy)
        {
            if (shirtNo is not null && (shirtNo < 1 || shirtNo > 99))
                throw new Exception("Invalid shirt number");

            ShirtNo = shirtNo;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateNationality(string nationality, string? updatedBy)
        {
            if (string.IsNullOrWhiteSpace(nationality))
                throw new Exception("Player nationality is required");

            Nationality = nationality;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateHeight(int? heightInCm, string? updatedBy)
        {
            if (heightInCm is not null && heightInCm < 145)
                throw new Exception("Invalid height");

            HeightInCm = heightInCm;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateWeight(int? weightInKg, string? updatedBy)
        {
            if (weightInKg is not null && weightInKg < 40)
                throw new Exception("Invalid weight");

            WeightInKg = weightInKg;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateBirthdate(DateOnly? birthDate, string? updatedBy)
        {
            if (birthDate is not null && birthDate > DateOnly.FromDateTime(DateTime.UtcNow))
                throw new Exception("Invalid birth date");

            BirthDate = birthDate;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdatePosition(PlayerPosition position, string? updatedBy)
        {
            if (!Enum.IsDefined(typeof(PlayerPosition), position))
                throw new Exception("Invalid position");

            Position = position;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateStats(PlayerStats stats, string? updatedBy)
        {
            if (stats is null)
                throw new Exception("Stats required");

            Stats = stats;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
        public void UpdateContract(PlayerContract contract, string? updatedBy)
        {
            if (contract is null)
                throw new Exception("Contract required");

            Contract = contract;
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
