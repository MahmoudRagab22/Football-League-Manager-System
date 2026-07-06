using FluentValidation;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Players;
using LeagueManager.Application.Extensions;
using LeagueManager.Application.Features.Players.Commands.CreatePlayer;
using LeagueManager.Application.Features.Players.Commands.DeletePlayer;
using LeagueManager.Application.Features.Players.Commands.UpdatePlayer;
using LeagueManager.Application.Features.Players.Queries.GetAll;
using LeagueManager.Application.Features.Players.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.API.Controllers
{

    [Authorize(Roles = "Admin")]
    [Route("players")]
    [ApiController]
    public sealed class PlayersController(
        IMediator _mediator,
        IValidator<CreatePlayerDto> createValidator,
        IValidator<UpdatePlayerDto> updateValidator) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<PaginationResult<PlayerDto>>> GetAllPlayers([FromQuery] QueryParameters parameters)
        {

            PaginationResult<PlayerDto> players = await _mediator.Send(new GetPlayersQuery(parameters));

            return Ok(players);

        }

        [AllowAnonymous]
        [HttpGet("{id:guid}", Name = "GetPlayerById")]
        public async Task<ActionResult<PlayerDto>> GetPlayer(Guid id)
        {

            PlayerDto? player = await _mediator.Send(new GetPlayerByIdQuery(id));

            return Ok(player);

        }

        [HttpPost]
        public async Task<IActionResult> CreatePlayer([FromBody] CreatePlayerDto dto)
        {

            await createValidator.ValidateAndThrowAsync(dto);

            Guid id = await _mediator.Send(new CreatePlayerCommand(dto, User.GetUserId()));

            return CreatedAtRoute("GetPlayerById", new { id }, null);

        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdatePlayer(Guid id, [FromBody] UpdatePlayerDto dto)
        {

            await updateValidator.ValidateAndThrowAsync(dto);

            await _mediator.Send(new UpdatePlayerCommand(id, dto, User.GetUserId()));

            return NoContent();

        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeletePlayer(Guid id)
        {

            await _mediator.Send(new DeletePlayerCommand(id, User.GetUserId()));

            return NoContent();

        }
    }
}
