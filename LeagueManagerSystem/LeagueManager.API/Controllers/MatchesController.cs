using FluentValidation;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Matches;
using LeagueManager.Application.Extensions;
using LeagueManager.Application.Features.Matches.Commands.CancelMatch;
using LeagueManager.Application.Features.Matches.Commands.CompleteMatch;
using LeagueManager.Application.Features.Matches.Commands.CreateMatch;
using LeagueManager.Application.Features.Matches.Commands.ReschduleMatch;
using LeagueManager.Application.Features.Matches.Queries.GetAllMatches;
using LeagueManager.Application.Features.Matches.Queries.GetByID;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.API.Controllers
{

    [Authorize(Roles = "Admin")]
    [Route("matches")]
    [ApiController]
    public sealed class MatchesController(
        IMediator _mediator,
        IValidator<CreateMatchDto> createValidator,
        IValidator<RescheduleMatchDto> rescheduleValidator,
        IValidator<CompleteMatchDto> completeValidator ) : ControllerBase
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<PaginationResult<MatchDto>>> GetAllMatches([FromQuery] QueryParameters parameters)
        {

            var result = await _mediator.Send(new GetMatchesQuery(parameters));

            return Ok(result);

        }

        [AllowAnonymous]
        [HttpGet("{id:guid}", Name = "GetMatchById")]
        public async Task<IActionResult> GetById(Guid id)
        {

            var match = await _mediator.Send(new GetMatchByIdQuery(id));

            return Ok(match);

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMatchDto dto)
        {

            await createValidator.ValidateAndThrowAsync(dto);

            var id = await _mediator.Send(new CreateMatchCommand(dto, User.GetUserId()));

            return CreatedAtRoute("GetMatchById", new { id }, null);

        }

        [HttpPut("{id:guid}/reschedule")]
        public async Task<IActionResult> Reschedule(Guid id, [FromBody] RescheduleMatchDto dto)
        {

            await rescheduleValidator.ValidateAndThrowAsync(dto);

            await _mediator.Send(new RescheduleMatchCommand(id, dto.NewDate, User.GetUserId()));

            return NoContent();

        }

        [HttpPut("{id:guid}/complete")]
        public async Task<IActionResult> Complete(Guid id, [FromBody] CompleteMatchDto dto)
        {

            await completeValidator.ValidateAndThrowAsync(dto);

            await _mediator.Send(new CompleteMatchCommand(id, dto.HomeGoals, dto.AwayGoals, User.GetUserId()));

            return NoContent();

        }

        [HttpPut("{id:guid}/cancel")]
        public async Task<IActionResult> Cancel(Guid id)
        {

            await _mediator.Send(new CancelMatchCommand(id, User.GetUserId()));

            return NoContent();

        }

    }
}
