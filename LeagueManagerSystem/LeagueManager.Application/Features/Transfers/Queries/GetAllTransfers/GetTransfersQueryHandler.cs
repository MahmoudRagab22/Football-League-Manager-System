using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Transfers;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Transfers;
using LeagueManager.Application.Specification;

namespace LeagueManager.Application.Features.Transfers.Queries.GetAllTransfers
{
    public sealed class GetTransfersQueryHandler(IUnitOfWork _unitOfWork) : IQueryHandler<GetTransfersQuery, PaginationResult<TransferDto>>
    {
        public async Task<PaginationResult<TransferDto>> Handle(
            GetTransfersQuery request,
            CancellationToken ct)
        {
            var spec = new TransferSpecification(request.Parameters);

            var items = await _unitOfWork.Transfers.GetAllWithSpecAsync(spec);
            var count = await _unitOfWork.Transfers.CountAsync(spec);

            return new PaginationResult<TransferDto>
            {
                Items = items.Select(t => t.ToDto()).ToList(),
                PageNumber = request.Parameters.PageNumber,
                PageSize = request.Parameters.PageSize,
                TotalCount = count
            };
        }
    }
}
