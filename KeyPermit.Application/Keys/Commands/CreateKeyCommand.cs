using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Entities;
using KeyPermit.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.Keys.Commands;

public record CreateKeyCommand(
    string Name,
    string? Description,
    string? ImageUrl,
    decimal Price,
    string ActivationCode,
    Guid KeyCategoryId,
    Guid KeyTypeId,
    Guid KeyPublisherId) : IRequest<Guid>;

public sealed class CreateKeyCommandHandler : IRequestHandler<CreateKeyCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateKeyCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateKeyCommand request, CancellationToken cancellationToken)
    {
        // Referenced category, type and publisher must exist and be active
        if (!await _context.KeyCategories.AnyAsync(c => c.Id == request.KeyCategoryId && c.IsActive, cancellationToken))
            throw new NotFoundException($"Key category '{request.KeyCategoryId}' was not found.");

        if (!await _context.KeyTypes.AnyAsync(t => t.Id == request.KeyTypeId && t.IsActive, cancellationToken))
            throw new NotFoundException($"Key type '{request.KeyTypeId}' was not found.");

        if (!await _context.KeyPublishers.AnyAsync(p => p.Id == request.KeyPublisherId && p.IsActive, cancellationToken))
            throw new NotFoundException($"Key publisher '{request.KeyPublisherId}' was not found.");

        var activationCode = request.ActivationCode.Trim();

        // Business rule: activation code must be unique
        if (await _context.Keys.AnyAsync(k => k.ActivationCode == activationCode, cancellationToken))
            throw new DomainException("A key with this activation code already exists.");

        var key = new Key(
            request.Name,
            request.Description,
            request.ImageUrl,
            request.Price,
            activationCode,
            request.KeyCategoryId,
            request.KeyTypeId,
            request.KeyPublisherId);

        _context.Keys.Add(key);
        await _context.SaveChangesAsync(cancellationToken);

        return key.Id;
    }
}