using FluentValidation;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Stadiums;
using LeagueManager.Application.Extensions;
using LeagueManager.Application.Features.Stadiums.Commands.CreateStadium;
using LeagueManager.Application.Features.Stadiums.Commands.DeleteStadium;
using LeagueManager.Application.Features.Stadiums.Commands.UpdateStadium;
using LeagueManager.Application.Features.Stadiums.Queries.GetAll;
using LeagueManager.Application.Features.Stadiums.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.API.Controllers
{

    [Authorize(Roles = "Admin")]
    [Route("stadiums")]
    [ApiController]
    public sealed class StadiumsController(
        IMediator _mediator,
        IValidator<CreateStadiumDto> createValidator,
        IValidator<UpdateStadiumDto> updateValidator) : ControllerBase
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<PaginationResult<StadiumDto>>> GetAll([FromQuery] QueryParameters parameters)
        {

            var result = await _mediator.Send(new GetStadiumsQuery(parameters));

            return Ok(result);

        }

        [AllowAnonymous]
        [HttpGet("{id:guid}", Name = "GetStadiumById")]
        public async Task<ActionResult<StadiumDto>> GetById(Guid id)
        {

            var stadium = await _mediator.Send(new GetStadiumByIdQuery(id));

            return Ok(stadium);

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStadiumDto dto)
        {

            await createValidator.ValidateAndThrowAsync(dto);

            var id = await _mediator.Send(new CreateStadiumCommand(dto, User.GetUserId()));

            return CreatedAtRoute("GetStadiumById", new { id }, null);

        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStadiumDto dto)
        {

            await updateValidator.ValidateAndThrowAsync(dto);

            await _mediator.Send(new UpdateStadiumCommand(id, dto, User.GetUserId()));

            return NoContent();

        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {

            await _mediator.Send(new DeleteStadiumCommand(id, User.GetUserId()));

            return NoContent();

        }

        private string? GetUser() => "dev-user";
    }
}
