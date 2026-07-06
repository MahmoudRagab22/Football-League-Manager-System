using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Transfers;

namespace LeagueManager.Application.Features.Transfers.Queries.GetAllTransfers
{
    public sealed record GetTransfersQuery(QueryParameters Parameters) : IQuery<PaginationResult<TransferDto>>;
}
