using FluentValidation;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Leagues;
using LeagueManager.Application.Extensions;
using LeagueManager.Application.Features.Leagues.Commands.CreateLeague;
using LeagueManager.Application.Features.Leagues.Commands.DeleteLeague;
using LeagueManager.Application.Features.Leagues.Commands.UpdateLeague;
using LeagueManager.Application.Features.Leagues.Queries.GetAllLeagues;
using LeagueManager.Application.Features.Leagues.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.API.Controllers
{

    [Authorize(Roles = "Admin")]
    [Route("leagues")]
    [ApiController]
    public sealed class LeaguesController(
        IMediator _mediator,
        IValidator<CreateLeagueDto> createValidator,
        IValidator<UpdateLeagueDto> updateValidator) : ControllerBase
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<PaginationResult<LeagueDto>>> GetAllLeagues([FromQuery] QueryParameters parameters)
        {

            PaginationResult<LeagueDto> leagues = await _mediator.Send(new GetLeaguesQuery(parameters));

            return Ok(leagues);

        }

        [AllowAnonymous]
        [HttpGet("{id:guid}", Name = "GetLeagueById")]
        public async Task<ActionResult<LeagueDto>> GetLeague(Guid id)
        {

            LeagueDto? league = await _mediator.Send(new GetLeagueByIdQuery(id));

            return Ok(league);

        }

        [HttpPost]
        public async Task<IActionResult> CreateLeague([FromBody] CreateLeagueDto dto)
        {

            await createValidator.ValidateAndThrowAsync(dto);

            Guid id = await _mediator.Send(new CreateLeagueCommand(dto, User.GetUserId()));

            return CreatedAtRoute("GetLeagueById", new { id }, null);

        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateLeague(Guid id, [FromBody] UpdateLeagueDto dto)
        {

            await updateValidator.ValidateAndThrowAsync(dto);

            await _mediator.Send(new UpdateLeagueCommand(id, dto, User.GetUserId()));

            return NoContent();

        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteLeague(Guid id)
        {

            await _mediator.Send(new DeleteLeagueCommand(id, User.GetUserId()));

            return NoContent();

        }
    }
}
