using KeyPermit.Application.KeyTypes;
using KeyPermit.Application.KeyTypes.Commands.CreateKeyType;
using KeyPermit.Application.KeyTypes.Queries.GetKeyTypes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KeyPermit.Api.Controllers;

[ApiController]
[Route("api/key-types")]
public sealed class KeyTypesController : ControllerBase
{
    private readonly ISender _sender;

    public KeyTypesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateKeyTypeCommand command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);

        return Created($"/api/key-types/{id}", id);
    }

    [HttpGet]
    [ProducesResponseType<List<KeyTypeDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var keyTypes = await _sender.Send(new GetKeyTypesQuery(), cancellationToken);

        return Ok(keyTypes);
    }
}