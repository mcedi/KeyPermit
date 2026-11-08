using KeyPermit.Application.KeyCategories;
using KeyPermit.Application.KeyCategories.Commands.CreateKeyCategory;
using KeyPermit.Application.KeyCategories.Commands.DeactivateKeyCategory;
using KeyPermit.Application.KeyCategories.Commands.RenameKeyCategory;
using KeyPermit.Application.KeyCategories.Queries.GetKeyCategories;
using KeyPermit.Application.KeyCategories.Queries.GetKeyCategoryById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KeyPermit.Api.Controllers;

[ApiController]
[Route("api/key-categories")]
public sealed class KeyCategoriesController : ControllerBase
{
    private readonly ISender _sender;

    public KeyCategoriesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateKeyCategoryCommand command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);

        return Created($"/api/key-categories/{id}", id);
    }

    [HttpGet]
    [ProducesResponseType<List<KeyCategoryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var categories = await _sender.Send(new GetKeyCategoriesQuery(), cancellationToken);

        return Ok(categories);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<KeyCategoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var category = await _sender.Send(new GetKeyCategoryByIdQuery(id), cancellationToken);

        return Ok(category);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Rename(Guid id, RenameKeyCategoryCommand command, CancellationToken cancellationToken)
    {
        await _sender.Send(command with { Id = id }, cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateKeyCategoryCommand(id), cancellationToken);

        return NoContent();
    }
}