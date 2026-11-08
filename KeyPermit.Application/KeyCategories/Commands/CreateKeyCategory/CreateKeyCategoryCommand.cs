using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Entities;
using KeyPermit.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyCategories.Commands.CreateKeyCategory;

public record CreateKeyCategoryCommand(string Name) : IRequest<Guid>;

public sealed class CreateKeyCategoryCommandHandler : IRequestHandler<CreateKeyCategoryCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateKeyCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateKeyCategoryCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        // Business rule: category name must be unique
        var exists = await _context.KeyCategories
            .AnyAsync(c => c.Name == name, cancellationToken);

        if (exists)
            throw new DomainException($"Category '{name}' already exists.");

        var category = new KeyCategory(name);

        _context.KeyCategories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);

        return category.Id;
    }
}