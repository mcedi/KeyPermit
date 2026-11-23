using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.Keys.Queries;

public record GetKeysQuery(int Page = 1, int PageSize = 10) : IRequest<PagedResult<KeyDto>>;

public sealed class GetKeysQueryHandler : IRequestHandler<GetKeysQuery, PagedResult<KeyDto>>
{
    private readonly IApplicationDbContext _context;

    public GetKeysQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<KeyDto>> Handle(GetKeysQuery request, CancellationToken cancellationToken)
    {
        // Only keys for sale: active and not sold
        var query = _context.Keys
            .AsNoTracking()
            .Where(k => k.IsActive && k.OwnerId == null);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(k => k.Name)
            .ThenBy(k => k.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(k => new KeyDto(
                k.Id,
                k.Name,
                k.Description,
                k.ImageUrl,
                k.Price,
                k.KeyCategory.Name,
                k.KeyType.Name,
                k.KeyPublisher.Name))
            .ToListAsync(cancellationToken);

        return new PagedResult<KeyDto>(items, request.Page, request.PageSize, totalCount);
    }
}