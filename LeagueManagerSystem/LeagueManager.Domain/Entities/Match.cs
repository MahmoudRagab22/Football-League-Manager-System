using LeagueManager.Domain.Entities.Common;
using LeagueManager.Domain.Entities.Marker;
using LeagueManager.Domain.Enums;
using LeagueManager.Domain.ValueObjects;

namespace LeagueManager.Domain.Entities
{
    public class Match : AuditableEntity, IAggregateRoot
    {
        public Guid HomeClubId { get; private set; }
        public Guid AwayClubId { get; private set; }
        public Guid StadiumId { get; private set; }
        public Guid LeagueId { get; private set; }
        public DateTime MatchDate { get; private set; }
        public MatchScore? Score { get; private set; }
        public MatchStatus Status { get; private set; }
        public bool IsDeleted { get; private set; } = false;

        private Match() { }

        private Match(
            Guid homeClubId,
            Guid awayClubId,
            Guid stadiumId,
            Guid leagueId,
            DateTime matchDate,
            string? createdBy)
        {
            Id = Guid.NewGuid();
            HomeClubId = homeClubId;
            AwayClubId = awayClubId;
            StadiumId = stadiumId;
            LeagueId = leagueId;
            MatchDate = matchDate;
            Status = MatchStatus.Scheduled;
            CreatedBy = createdBy;
            CreatedAt = DateTime.UtcNow;
        }

        public static Match Create(
            Guid homeClubId,
            Guid awayClubId,
            Guid stadiumId,
            Guid leagueId,
            DateTime matchDate,
            string? createdBy)
        {
            if (homeClubId == Guid.Empty || awayClubId == Guid.Empty)
                throw new Exception("Both clubs are required");

            if (homeClubId == awayClubId)
                throw new Exception("Home and away clubs cannot be the same");

            if (stadiumId == Guid.Empty)
                throw new Exception("Stadium is required");

            if (leagueId == Guid.Empty)
                throw new Exception("League is required");

            if (matchDate < DateTime.UtcNow)
                throw new Exception("Match date cannot be in the past");

            return new Match(homeClubId, awayClubId, stadiumId, leagueId, matchDate, createdBy);
        }

        public void Reschedule(DateTime newDate, string? updatedBy)
        {
            if (Status != MatchStatus.Scheduled)
                throw new Exception("Only scheduled matches can be rescheduled");

            if (newDate < DateTime.UtcNow)
                throw new Exception("Invalid match date");

            MatchDate = newDate;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }

        public void CompleteMatch(int homeGoals, int awayGoals, string? updatedBy)
        {
            if (Status != MatchStatus.Scheduled)
                throw new Exception("Only scheduled matches can be completed");

            Score = MatchScore.Create(homeGoals, awayGoals);
            Status = MatchStatus.Completed;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel(string? updatedBy)
        {
            if (Status != MatchStatus.Scheduled)
                throw new Exception("Only scheduled matches can be cancelled");

            Status = MatchStatus.Cancelled;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }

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