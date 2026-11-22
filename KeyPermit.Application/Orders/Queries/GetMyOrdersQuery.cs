using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.Orders.Queries;

public record GetMyOrdersQuery : IRequest<List<OrderDto>>;

public sealed class GetMyOrdersQueryHandler : IRequestHandler<GetMyOrdersQuery, List<OrderDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public GetMyOrdersQueryHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<OrderDto>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
    {
        var customerId = _currentUser.UserId
            ?? throw new UnauthorizedException("User is not authenticated.");

        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderDto(
                o.Id,
                o.TotalPrice,
                o.CreatedAt,
                o.Items
                    .Select(i => new OrderItemDto(
                        i.KeyId,
                        i.Key.Name,
                        i.Price,
                        i.Key.ActivationCode))
                    .ToList()))
            .ToListAsync(cancellationToken);
    }
}