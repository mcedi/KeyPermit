using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyTypes.Commands;

public record DeactivateKeyTypeCommand(Guid Id) : IRequest;

public sealed class DeactivateKeyTypeCommandHandler : IRequestHandler<DeactivateKeyTypeCommand>
{
    private readonly IApplicationDbContext _context;

    public DeactivateKeyTypeCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeactivateKeyTypeCommand request, CancellationToken cancellationToken)
    {
        var keyType = await _context.KeyTypes
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (keyType is null)
            throw new NotFoundException($"Key type '{request.Id}' was not found.");

        // Business rule: a key type with keys for sale cannot be deactivated
        var hasAvailableKeys = await _context.Keys
            .AnyAsync(k => k.KeyTypeId == request.Id && k.IsActive && k.OwnerId == null, cancellationToken);

        if (hasAvailableKeys)
            throw new DomainException($"Key type '{keyType.Name}' has keys for sale and cannot be deactivated.");

        keyType.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);
    }
}