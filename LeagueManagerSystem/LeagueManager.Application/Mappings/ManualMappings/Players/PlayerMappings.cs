using LeagueManager.Application.DTOs.Players;
using LeagueManager.Domain.Entities;
using LeagueManager.Domain.ValueObjects;

namespace LeagueManager.Application.Mappings.ManualMappings.Players
{
    public static class PlayerMappings
    {
        public static Player ToEntity(this CreatePlayerDto dto, string? createdBy)
        {
            var photoUrl = string.IsNullOrWhiteSpace(dto.PhotoUrl)
                 ? null
                 : dto.PhotoUrl;

            var player = Player.Create(
                    dto.Name,
                    dto.ShirtNo,
                    dto.PhotoUrl,
                    dto.HeightInCm,
                    dto.WeightInKg,
                    dto.BirthDate,
                    createdBy,
                    dto.Nationality,
                    dto.Position);

            if (dto.ClubId.HasValue && dto.ClubId != Guid.Empty)
            {
                player.AssignToClub(dto.ClubId.Value);
            }

            return player;
        }

        public static PlayerDto ToDto(this Player player)
        {
            return new PlayerDto
            {
                Id = player.Id,
                Name = player.Name,
                ShirtNo = player.ShirtNo,
                WeightInKg = player.WeightInKg,
                HeightInCm = player.HeightInCm,
                Position = player.Position,
                PhotoUrl = player.PhotoUrl,
                Stats = player.Stats != null
                   ? new PlayerStatsDto
                   {
                       Appearances = player.Stats.Appearances,
                       Assists = player.Stats.Assists,
                       Goals = player.Stats.Goals
                   }
                   : null,
                Contract = player.Contract != null
                   ? new PlayerContractDto
                   {
                       SalaryPerMonth = player.Contract.SalaryPerMonth,
                       StartDate = player.Contract.StartDate,
                       EndDate = player.Contract.EndDate
                   }
                   : null,
                BirthDate = player.BirthDate,
                ClubId = player.ClubId,
                Nationality = player.Nationality,
                CreatedAt = player.CreatedAt,
                UpdatedAt = player.UpdatedAt,
                CreatedBy = player.CreatedBy,
                UpdatedBy = player.UpdatedBy,
            };
        }

        public static void UpdateFromDto(this Player player, UpdatePlayerDto dto, string? updatedBy)
        {
            if (player.Name != dto.Name)
                player.UpdateName(dto.Name, updatedBy);

            if (player.Nationality != dto.Nationality)
                player.UpdateNationality(dto.Nationality, updatedBy);

            if (player.ShirtNo != dto.ShirtNo)
                player.UpdateShirtNo(dto.ShirtNo, updatedBy);

            if (player.HeightInCm != dto.HeightInCm)
                player.UpdateHeight(dto.HeightInCm, updatedBy);

            if (player.WeightInKg != dto.WeightInKg)
                player.UpdateWeight(dto.WeightInKg, updatedBy);

            if (player.BirthDate != dto.BirthDate)
                player.UpdateBirthdate(dto.BirthDate, updatedBy);

            if (player.Position != dto.Position)
                player.UpdatePosition(dto.Position, updatedBy);

            if (dto.Stats is not null)
            {
                if (player.Stats == null
                                    || player.Stats.Appearances != dto.Stats.Appearances
                                    || player.Stats.Goals != dto.Stats.Goals
                                    || player.Stats.Assists != dto.Stats.Assists)
                {
                    var stats = PlayerStats.Create(
                        dto.Stats.Appearances,
                        dto.Stats.Goals,
                        dto.Stats.Assists);

                    player.UpdateStats(stats, updatedBy);
                }
            }

            if (dto.Contract is not null)
            {
                if (player.Contract == null
                    || player.Contract.StartDate != dto.Contract.StartDate
                    || player.Contract.EndDate != dto.Contract.EndDate
                    || player.Contract.SalaryPerMonth != dto.Contract.SalaryPerMonth)
                {
                    var contract = PlayerContract.Create(
                        dto.Contract.StartDate,
                        dto.Contract.EndDate,
                        dto.Contract.SalaryPerMonth);

                    player.UpdateContract(contract, updatedBy);
                }
            }
                
        }
    }
}
