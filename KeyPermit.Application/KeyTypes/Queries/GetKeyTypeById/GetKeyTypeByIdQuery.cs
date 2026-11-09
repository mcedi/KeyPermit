using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyTypes.Queries.GetKeyTypeById;

public record GetKeyTypeByIdQuery(Guid Id) : IRequest<KeyTypeDto>;

public sealed class GetKeyTypeByIdQueryHandler : IRequestHandler<GetKeyTypeByIdQuery, KeyTypeDto>
{
    private readonly IApplicationDbContext _context;

    public GetKeyTypeByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<KeyTypeDto> Handle(GetKeyTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var keyType = await _context.KeyTypes
            .Where(c => c.Id == request.Id)
            .Select(c => new KeyTypeDto(c.Id, c.Name, c.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

        if (keyType is null)
            throw new NotFoundException($"Key type '{request.Id}' was not found.");

        return keyType;
    }
}