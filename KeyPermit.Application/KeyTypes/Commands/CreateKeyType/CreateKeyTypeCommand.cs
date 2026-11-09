using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Entities;
using KeyPermit.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyTypes.Commands.CreateKeyType;

public record CreateKeyTypeCommand(string Name) : IRequest<Guid>;

public sealed class CreateKeyTypeCommandHandler : IRequestHandler<CreateKeyTypeCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateKeyTypeCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateKeyTypeCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        // Business rule: type name must be unique
        var exists = await _context.KeyTypes
            .AnyAsync(c => c.Name == name, cancellationToken);

        if (exists)
            throw new DomainException($"Key type '{name}' already exists.");

        var keyType = new KeyType(name);

        _context.KeyTypes.Add(keyType);
        await _context.SaveChangesAsync(cancellationToken);

        return keyType.Id;
    }
}