using KeyPermit.Application.KeyPublishers;
using KeyPermit.Application.KeyPublishers.Commands.CreateKeyPublisher;
using KeyPermit.Application.KeyPublishers.Commands.RenameKeyPublisher;
using KeyPermit.Application.KeyPublishers.Commands.DeactivateKeyPublisher;
using KeyPermit.Application.KeyPublishers.Queries.GetKeyPublisherById;
using KeyPermit.Application.KeyPublishers.Queries.GetKeyPublishers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KeyPermit.Api.Controllers;

[ApiController]
[Route("api/key-publishers")]
public sealed class KeyPublishersController : ControllerBase
{
    private readonly ISender _sender;

    public KeyPublishersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateKeyPublisherCommand command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);

        return Created($"/api/key-publishers/{id}", id);
    }

    [HttpGet]
    [ProducesResponseType<List<KeyPublisherDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var publishers = await _sender.Send(new GetKeyPublishersQuery(), cancellationToken);

        return Ok(publishers);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<KeyPublisherDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var keyPublisher = await _sender.Send(new GetKeyPublisherByIdQuery(id), cancellationToken);

        return Ok(keyPublisher);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Rename(Guid id, RenameKeyPublisherCommand command, CancellationToken cancellationToken)
    {
        await _sender.Send(command with { Id = id }, cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateKeyPublisherCommand(id), cancellationToken);

        return NoContent();
    }
}