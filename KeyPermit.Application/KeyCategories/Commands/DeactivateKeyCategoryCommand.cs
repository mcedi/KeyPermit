using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyCategories.Commands;

public record DeactivateKeyCategoryCommand(Guid Id) : IRequest;

public sealed class DeactivateKeyCategoryCommandHandler : IRequestHandler<DeactivateKeyCategoryCommand>
{
    private readonly IApplicationDbContext _context;

    public DeactivateKeyCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeactivateKeyCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.KeyCategories
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (category is null)
            throw new NotFoundException($"Key category '{request.Id}' was not found.");

        // Business rule: a category with keys for sale cannot be deactivated
        var hasAvailableKeys = await _context.Keys
            .AnyAsync(k => k.KeyCategoryId == request.Id && k.IsActive && k.OwnerId == null, cancellationToken);

        if (hasAvailableKeys)
            throw new DomainException($"Key category '{category.Name}' has keys for sale and cannot be deactivated.");

        category.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);
    }
}