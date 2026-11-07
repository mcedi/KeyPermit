using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyCategories.Queries.GetKeyCategories;

public record GetKeyCategoriesQuery : IRequest<List<KeyCategoryDto>>;

public sealed class GetKeyCategoriesQueryHandler : IRequestHandler<GetKeyCategoriesQuery, List<KeyCategoryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetKeyCategoriesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<KeyCategoryDto>> Handle(GetKeyCategoriesQuery request, CancellationToken cancellationToken)
    {
        return await _context.KeyCategories
            .OrderBy(c => c.Name)
            .Select(c => new KeyCategoryDto(c.Id, c.Name, c.IsActive))
            .ToListAsync(cancellationToken);
    }
}