using FluentValidation;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Transfers;
using LeagueManager.Application.Extensions;
using LeagueManager.Application.Features.Transfers.Commands.ApproveTransfer;
using LeagueManager.Application.Features.Transfers.Commands.CancelTransfer;
using LeagueManager.Application.Features.Transfers.Commands.CreateTransfer;
using LeagueManager.Application.Features.Transfers.Commands.RejectTransfer;
using LeagueManager.Application.Features.Transfers.Queries.GetAllTransfers;
using LeagueManager.Application.Features.Transfers.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.API.Controllers
{

    [Authorize(Roles = "Admin")]
    [Route("transfers")]
    [ApiController]
    public sealed class TransfersController(
        IMediator _mediator,
        IValidator<CreateTransferDto> createValidator,
        IValidator<RejectTransferDto> rejectValidator) : ControllerBase
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
        {

            var result = await _mediator.Send(new GetTransfersQuery(parameters));

            return Ok(result);

        }

        [AllowAnonymous]
        [HttpGet("{id:guid}", Name = "GetTransferById")]
        public async Task<IActionResult> GetById(Guid id)
        {

            
            var transfer = await _mediator.Send(new GetTransferByIdQuery(id));

            return Ok(transfer);

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransferDto dto)
        {

            await createValidator.ValidateAndThrowAsync(dto);

            var id = await _mediator.Send(new CreateTransferCommand(dto, User.GetUserId()));

            return CreatedAtRoute("GetTransferById", new { id }, null);

        }

        [HttpPut("{id:guid}/approve")]
        public async Task<IActionResult> Approve(Guid id)
        {

            await _mediator.Send(new ApproveTransferCommand(id, User.GetUserId()));

            return NoContent();

        }

        [HttpPut("{id:guid}/reject")]
        public async Task<IActionResult> Reject(Guid id, [FromBody] RejectTransferDto dto)
        {

            await rejectValidator.ValidateAndThrowAsync(dto);

            await _mediator.Send(new RejectTransferCommand(id, dto.Reason, User.GetUserId()));

            return NoContent();

        }

        [HttpPut("{id:guid}/cancel")]
        public async Task<IActionResult> Cancel(Guid id)
        {

            await _mediator.Send(new CancelTransferCommand(id, User.GetUserId()));

            return NoContent();

        }

    }
}
