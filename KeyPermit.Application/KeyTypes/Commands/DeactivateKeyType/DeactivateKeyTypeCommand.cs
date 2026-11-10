using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyTypes.Commands.DeactivateKeyType;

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

        keyType.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);
    }
}