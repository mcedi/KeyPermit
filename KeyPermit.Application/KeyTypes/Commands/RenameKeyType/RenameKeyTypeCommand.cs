using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyTypes.Commands.RenameKeyType;

public record RenameKeyTypeCommand(Guid Id, string Name) : IRequest;

public sealed class RenameKeyTypeCommandHandler : IRequestHandler<RenameKeyTypeCommand>
{
    private readonly IApplicationDbContext _context;

    public RenameKeyTypeCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(RenameKeyTypeCommand request, CancellationToken cancellationToken)
    {
        var keyType = await _context.KeyTypes
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (keyType is null)
            throw new NotFoundException($"Key type '{request.Id}' was not found.");

        var name = request.Name.Trim();

        // Business rule: type name must be unique
        var exists = await _context.KeyTypes
            .AnyAsync(c => c.Name == name && c.Id != request.Id, cancellationToken);

        if (exists)
            throw new DomainException($"Key type '{name}' already exists.");

        keyType.Rename(name);
        await _context.SaveChangesAsync(cancellationToken);
    }
}