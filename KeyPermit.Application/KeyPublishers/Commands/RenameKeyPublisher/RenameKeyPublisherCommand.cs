using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyPublishers.Commands.RenameKeyPublisher;

public record RenameKeyPublisherCommand(Guid Id, string Name) : IRequest;

public sealed class RenameKeyPublisherCommandHandler : IRequestHandler<RenameKeyPublisherCommand>
{
    private readonly IApplicationDbContext _context;

    public RenameKeyPublisherCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(RenameKeyPublisherCommand request, CancellationToken cancellationToken)
    {
        var keyPublisher = await _context.KeyPublishers
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (keyPublisher is null)
            throw new NotFoundException($"Key publisher '{request.Id}' was not found.");

        var name = request.Name.Trim();

        // Business rule: publisher name must be unique
        var exists = await _context.KeyPublishers
            .AnyAsync(p => p.Name == name && p.Id != request.Id, cancellationToken);

        if (exists)
            throw new DomainException($"Key publisher '{name}' already exists.");

        keyPublisher.Rename(name);
        await _context.SaveChangesAsync(cancellationToken);
    }
}