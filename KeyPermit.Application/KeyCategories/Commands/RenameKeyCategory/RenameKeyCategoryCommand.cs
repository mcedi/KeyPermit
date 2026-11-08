using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyCategories.Commands.RenameKeyCategory;

public record RenameKeyCategoryCommand(Guid Id, string Name) : IRequest;

public sealed class RenameKeyCategoryCommandHandler : IRequestHandler<RenameKeyCategoryCommand>
{
    private readonly IApplicationDbContext _context;

    public RenameKeyCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(RenameKeyCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.KeyCategories
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (category is null)
            throw new NotFoundException($"Category '{request.Id}' was not found.");

        var name = request.Name.Trim();

        // Business rule: category name must be unique
        var exists = await _context.KeyCategories
            .AnyAsync(c => c.Name == name && c.Id != request.Id, cancellationToken);

        if (exists)
            throw new DomainException($"Category '{name}' already exists.");

        category.Rename(name);
        await _context.SaveChangesAsync(cancellationToken);
    }
}