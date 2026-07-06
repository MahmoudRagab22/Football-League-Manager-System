using LeagueManager.Application.Abstractions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Transfers;

namespace LeagueManager.Application.Features.Transfers.Commands.CreateTransfer
{
    public sealed class CreateTransferCommandHandler(IUnitOfWork _unitOfWork): ICommandHandler<CreateTransferCommand, Guid>
    {
        public async Task<Guid> Handle(CreateTransferCommand request, CancellationToken ct)
        {
            var transfer = request.Dto.ToEntity(request.UserId);

            await _unitOfWork.Transfers.AddAsync(transfer);
            await _unitOfWork.SaveAsync();

            return transfer.Id;
        }
    }
}
