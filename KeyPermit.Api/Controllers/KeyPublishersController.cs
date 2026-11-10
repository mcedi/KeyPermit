using KeyPermit.Application.KeyPublishers.Commands.CreateKeyPublisher;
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
}