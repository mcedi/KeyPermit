using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.Keys.Queries;

public record GetKeysQuery : IRequest<List<KeyDto>>;

public sealed class GetKeysQueryHandler : IRequestHandler<GetKeysQuery, List<KeyDto>>
{
    private readonly IApplicationDbContext _context;

    public GetKeysQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<KeyDto>> Handle(GetKeysQuery request, CancellationToken cancellationToken)
    {
        return await _context.Keys
            .OrderBy(k => k.Name)
            .Select(k => new KeyDto(
                k.Id,
                k.Name,
                k.Description,
                k.ImageUrl,
                k.Price,
                k.KeyCategory.Name,
                k.KeyType.Name,
                k.KeyPublisher.Name,
                k.OwnerId != null, // IsSold is not a column, so it cannot be used in a query
                k.IsActive))
            .ToListAsync(cancellationToken);
    }
}