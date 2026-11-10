using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyPublishers.Commands.DeactivateKeyPublisher;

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

        keyPublisher.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);
    }
}