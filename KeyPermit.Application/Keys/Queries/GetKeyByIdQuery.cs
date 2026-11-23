using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.Keys.Queries;

public record GetKeyByIdQuery(Guid Id) : IRequest<KeyDto>;

public sealed class GetKeyByIdQueryHandler : IRequestHandler<GetKeyByIdQuery, KeyDto>
{
    private readonly IApplicationDbContext _context;

    public GetKeyByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<KeyDto> Handle(GetKeyByIdQuery request, CancellationToken cancellationToken)
    {
        // Sold or inactive keys are not visible in the shop
        var key = await _context.Keys
            .AsNoTracking()
            .Where(k => k.Id == request.Id && k.IsActive && k.OwnerId == null)
            .Select(k => new KeyDto(
                k.Id,
                k.Name,
                k.Description,
                k.ImageUrl,
                k.Price,
                k.KeyCategory.Name,
                k.KeyType.Name,
                k.KeyPublisher.Name))
            .FirstOrDefaultAsync(cancellationToken);

        if (key is null)
            throw new NotFoundException($"Key '{request.Id}' was not found.");

        return key;
    }
}