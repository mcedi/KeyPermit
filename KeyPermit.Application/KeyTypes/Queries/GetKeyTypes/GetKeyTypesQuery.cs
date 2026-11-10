using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Application.KeyTypes;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyTypes.Queries.GetKeyTypes;

public record GetKeyTypesQuery : IRequest<List<KeyTypeDto>>;

public sealed class GetKeyTypesQueryHandler : IRequestHandler<GetKeyTypesQuery, List<KeyTypeDto>>
{
    private readonly IApplicationDbContext _context;

    public GetKeyTypesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<KeyTypeDto>> Handle(GetKeyTypesQuery request, CancellationToken cancellationToken)
    {
        return await _context.KeyTypes
            .OrderBy(c => c.Name)
            .Select(c => new KeyTypeDto(c.Id, c.Name, c.IsActive))
            .ToListAsync(cancellationToken);
    }
}