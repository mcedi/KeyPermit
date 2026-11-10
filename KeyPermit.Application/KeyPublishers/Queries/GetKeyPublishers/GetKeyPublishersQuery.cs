using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyPublishers.Queries.GetKeyPublishers;

public record GetKeyPublishersQuery : IRequest<List<KeyPublisherDto>>;

public sealed class GetKeyPublishersQueryHandler : IRequestHandler<GetKeyPublishersQuery, List<KeyPublisherDto>>
{
    private readonly IApplicationDbContext _context;

    public GetKeyPublishersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<KeyPublisherDto>> Handle(GetKeyPublishersQuery request, CancellationToken cancellationToken)
    {
        return await _context.KeyPublishers
            .OrderBy(p => p.Name)
            .Select(p => new KeyPublisherDto(p.Id, p.Name, p.IsActive))
            .ToListAsync(cancellationToken);
    }
}