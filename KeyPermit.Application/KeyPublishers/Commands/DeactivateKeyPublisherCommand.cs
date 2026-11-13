using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyPublishers.Commands;

public record DeactivateKeyPublisherCommand(Guid Id) : IRequest;

public sealed class DeactivateKeyPublisherCommandHandler : IRequestHandler<DeactivateKeyPublisherCommand>
{
    private readonly IApplicationDbContext _context;

    public DeactivateKeyPublisherCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeactivateKeyPublisherCommand request, CancellationToken cancellationToken)
    {
        var keyPublisher = await _context.KeyPublishers
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (keyPublisher is null)
            throw new NotFoundException($"Key publisher '{request.Id}' was not found.");

        // Business rule: a key publisher with keys for sale cannot be deactivated
        var hasAvailableKeys = await _context.Keys
            .AnyAsync(k => k.KeyPublisherId == request.Id && k.IsActive && k.OwnerId == null, cancellationToken);

        if (hasAvailableKeys)
            throw new DomainException($"Key publisher '{keyPublisher.Name}' has keys for sale and cannot be deactivated.");

        keyPublisher.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);
    }
}