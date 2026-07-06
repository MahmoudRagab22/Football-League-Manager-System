using FluentValidation;
using LeagueManager.Application.DTOs.Clubs;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.Extensions;
using LeagueManager.Application.Features.Clubs.Commands.CreateClub;
using LeagueManager.Application.Features.Clubs.Commands.DeleteClub;
using LeagueManager.Application.Features.Clubs.Commands.UpdateClub;
using LeagueManager.Application.Features.Clubs.Queries.GetAllClubs;
using LeagueManager.Application.Features.Clubs.Queries.GetClub;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.API.Controllers
{

    [Authorize(Roles = "Admin")]
    [Route("clubs")]
    [ApiController]
    public sealed class ClubsController(
        IMediator _mediator,
        IValidator<CreateClubDto> createValidator,
        IValidator<UpdateClubDto> updateValidator) : ControllerBase
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
        {

            var result = await _mediator.Send(new GetClubsQuery(parameters));

            return Ok(result);

        }

        [AllowAnonymous]
        [HttpGet("{id:guid}", Name = "GetClubById")]
        public async Task<ActionResult<ClubDto>> GetById(Guid id)
        {

            var club = await _mediator.Send(new GetClubByIdQuery(id));

            return Ok(club);

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateClubDto dto)
        {

            await createValidator.ValidateAndThrowAsync(dto);

            var id = await _mediator.Send(new CreateClubCommand(dto, User.GetUserId()));

            return CreatedAtRoute("GetClubById", new { id }, null);

        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateClubDto dto)
        {

            await updateValidator.ValidateAndThrowAsync(dto);

            await _mediator.Send(new UpdateClubCommand(id, dto, User.GetUserId()));

            return NoContent();

        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {

            await _mediator.Send(new DeleteClubCommand(id, User.GetUserId()));

            return NoContent();

        }

    }
}
