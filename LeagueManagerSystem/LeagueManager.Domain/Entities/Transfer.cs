using LeagueManager.Domain.Entities.Common;
using LeagueManager.Domain.Entities.Marker;
using LeagueManager.Domain.Enums;

namespace LeagueManager.Domain.Entities
{
    public class Transfer : AuditableEntity, IAggregateRoot
    {
        public Guid PlayerId { get; private set; }
        public Guid? FromClubId { get; private set; }
        public Guid ToClubId { get; private set; }
        public decimal TransferFee { get; private set; }
        public DateTime? TransferDate { get; private set; }
        public TransferStatus Status { get; private set; }
        public string? RejectionReason { get; private set; }

        private Transfer() { }

        private Transfer(
            Guid playerId,
            Guid? fromClubId,
            Guid toClubId,
            decimal transferFee,
            string? createdBy)
        {
            Id = Guid.NewGuid();
            PlayerId = playerId;
            FromClubId = fromClubId;
            ToClubId = toClubId;
            TransferFee = transferFee;
            Status = TransferStatus.Pending;
            CreatedBy = createdBy;
            CreatedAt = DateTime.UtcNow;
        }

        public static Transfer Create(
            Guid playerId,
            Guid? fromClubId,
            Guid toClubId,
            decimal transferFee,
            string? createdBy)
        {
            if (playerId == Guid.Empty)
                throw new Exception("Player is required");

            if (toClubId == Guid.Empty)
                throw new Exception("Destination club is required");

            if (fromClubId == toClubId)
                throw new Exception("Cannot transfer to same club");

            if (transferFee < 0)
                throw new Exception("Transfer fee cannot be negative");

            if (fromClubId is null && transferFee > 0)
                throw new Exception("Free agent should not have transfer fee");

            return new Transfer(playerId, fromClubId, toClubId, transferFee, createdBy);
        }

        public void Approve(string? updatedBy)
        {
            if (Status != TransferStatus.Pending)
                throw new Exception("Only pending transfers can be approved");

            Status = TransferStatus.Approved;
            TransferDate = DateTime.UtcNow;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Reject(string reason, string? updatedBy)
        {
            if (Status != TransferStatus.Pending)
                throw new Exception("Only pending transfers can be rejected");

            if (string.IsNullOrWhiteSpace(reason))
                throw new Exception("Rejection reason is required");

            Status = TransferStatus.Rejected;
            RejectionReason = reason;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel(string? updatedBy)
        {
            if (Status != TransferStatus.Pending)
                throw new Exception("Only pending transfers can be cancelled");

            Status = TransferStatus.Cancelled;

            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}