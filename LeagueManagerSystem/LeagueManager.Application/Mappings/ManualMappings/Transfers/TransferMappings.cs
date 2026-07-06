using LeagueManager.Application.DTOs.Transfers;
using LeagueManager.Domain.Entities;

namespace LeagueManager.Application.Mappings.ManualMappings.Transfers
{
    public static class TransferMappings
    {
        public static Transfer ToEntity(this CreateTransferDto dto, string? createdBy)
        {

            var transfer = Transfer.Create(
                dto.PlayerId,
                dto.FromClubId,
                dto.ToClubId,
                dto.TransferFee,
                createdBy);

            return transfer;

        }

        public static TransferDto ToDto(this Transfer transfer)
        {
            return new TransferDto
            {
                Id = transfer.Id,
                ToClubId = transfer.ToClubId,
                FromClubId = transfer.FromClubId,
                Status = transfer.Status,
                RejectionReason = transfer.RejectionReason,
                TransferDate = transfer.TransferDate,
                PlayerId = transfer.PlayerId,
                TransferFee = transfer.TransferFee,
                CreatedAt = transfer.CreatedAt,
                UpdatedAt = transfer.UpdatedAt,
                CreatedBy = transfer.CreatedBy,
                UpdatedBy = transfer.UpdatedBy
            };
        }

        public static void ApproveFromDto(this Transfer transfer, string? updatedBy)
        {
            transfer.Approve(updatedBy);
        }
        public static void RejectFromDto(this Transfer transfer, RejectTransferDto dto, string? updatedBy)
        {
            transfer.Reject(dto.Reason, updatedBy);
        }
        public static void CancelFromDto(this Transfer transfer, string? updatedBy)
        {
            transfer.Cancel(updatedBy);
        }
    }
}
