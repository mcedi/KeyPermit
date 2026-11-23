using KeyPermit.Application.Common;
using KeyPermit.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using KeyPermit.Application.Keys.Commands;
using KeyPermit.Application.Keys.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using KeyPermit.Application.Keys;

namespace KeyPermit.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/keys")]
public sealed class KeysController : ControllerBase
{
    private readonly ISender _sender;

    public KeysController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateKeyCommand command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);

        return Created($"/api/keys/{id}", id);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<PagedResult<KeyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var keys = await _sender.Send(new GetKeysQuery(page, pageSize), cancellationToken);

        return Ok(keys);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType<KeyDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var key = await _sender.Send(new GetKeyByIdQuery(id), cancellationToken);

        return Ok(key);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateKeyCommand(id), cancellationToken);

        return NoContent();
    }

}