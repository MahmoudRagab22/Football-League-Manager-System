using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Transfers;

namespace LeagueManager.Application.Features.Transfers.Queries.GetById
{
    public sealed record GetTransferByIdQuery(Guid Id) : IQuery<TransferDto?>;
}
