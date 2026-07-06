using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Transfers;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Transfers;

namespace LeagueManager.Application.Features.Transfers.Queries.GetById
{
    public sealed class GetTransferByIdQueryHandler(IUnitOfWork _unitOfWork): IQueryHandler<GetTransferByIdQuery, TransferDto?>
    {

        public async Task<TransferDto?> Handle(
            GetTransferByIdQuery request,
            CancellationToken ct)
        {
            var transfer = await _unitOfWork.Transfers.GetByIdAsync(request.Id);

            if (transfer is null)
                throw new NotFoundException("Transfer", request.Id);

            return transfer.ToDto();
        }
    }
}
