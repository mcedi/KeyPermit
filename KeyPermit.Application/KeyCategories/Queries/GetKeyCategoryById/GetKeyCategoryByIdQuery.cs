using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyCategories.Queries.GetKeyCategoryById;

public record GetKeyCategoryByIdQuery(Guid Id) : IRequest<KeyCategoryDto>;

public sealed class GetKeyCategoryByIdQueryHandler : IRequestHandler<GetKeyCategoryByIdQuery, KeyCategoryDto>
{
    private readonly IApplicationDbContext _context;

    public GetKeyCategoryByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<KeyCategoryDto> Handle(GetKeyCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await _context.KeyCategories
            .Where(c => c.Id == request.Id)
            .Select(c => new KeyCategoryDto(c.Id, c.Name, c.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

        if (category is null)
            throw new NotFoundException($"Category '{request.Id}' was not found.");

        return category;
    }
}