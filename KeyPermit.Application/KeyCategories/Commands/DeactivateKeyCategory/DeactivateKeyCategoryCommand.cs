using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyCategories.Commands.DeactivateKeyCategory;

public record DeactivateKeyCategoryCommand(Guid Id) : IRequest;

public sealed class DeactivateKeyCategoryCommandHandler : IRequestHandler<DeactivateKeyCategoryCommand>
{
    private readonly IApplicationDbContext _context;

    public DeactivateKeyCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeactivateKeyCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.KeyCategories
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (category is null)
            throw new NotFoundException($"Category '{request.Id}' was not found.");

        category.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);
    }
}