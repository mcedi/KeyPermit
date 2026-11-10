using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.KeyPublishers.Queries.GetKeyPublisherById;

public record GetKeyPublisherByIdQuery(Guid Id) : IRequest<KeyPublisherDto>;

public sealed class GetKeyPublisherByIdQueryHandler : IRequestHandler<GetKeyPublisherByIdQuery, KeyPublisherDto>
{
    private readonly IApplicationDbContext _context;

    public GetKeyPublisherByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<KeyPublisherDto> Handle(GetKeyPublisherByIdQuery request, CancellationToken cancellationToken)
    {
        var keyPublisher = await _context.KeyPublishers
            .Where(p => p.Id == request.Id)
            .Select(p => new KeyPublisherDto(p.Id, p.Name, p.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

        if (keyPublisher is null)
            throw new NotFoundException($"Key publisher '{request.Id}' was not found.");

        return keyPublisher;
    }
}