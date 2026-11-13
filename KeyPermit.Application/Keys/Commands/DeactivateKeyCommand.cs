using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.Keys.Commands;

public record DeactivateKeyCommand(Guid Id) : IRequest;

public sealed class DeactivateKeyCommandHandler : IRequestHandler<DeactivateKeyCommand>
{
    private readonly IApplicationDbContext _context;

    public DeactivateKeyCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeactivateKeyCommand request, CancellationToken cancellationToken)
    {
        var key = await _context.Keys
            .FirstOrDefaultAsync(k => k.Id == request.Id, cancellationToken);

        if (key is null)
            throw new NotFoundException($"Key '{request.Id}' was not found.");

        key.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);
    }
}