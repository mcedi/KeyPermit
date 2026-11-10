using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Entities;
using KeyPermit.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyPublishers.Commands.CreateKeyPublisher;

public record CreateKeyPublisherCommand(string Name) : IRequest<Guid>;

public sealed class CreateKeyPublisherCommandHandler : IRequestHandler<CreateKeyPublisherCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateKeyPublisherCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateKeyPublisherCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        // Business rule: publisher name must be unique
        var exists = await _context.KeyPublishers
            .AnyAsync(p => p.Name == name, cancellationToken);

        if (exists)
            throw new DomainException($"Key publisher '{name}' already exists.");

        var keyPublisher = new KeyPublisher(name);

        _context.KeyPublishers.Add(keyPublisher);
        await _context.SaveChangesAsync(cancellationToken);

        return keyPublisher.Id;
    }
}