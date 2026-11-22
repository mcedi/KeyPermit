using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.Orders.Queries;

public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto>;

public sealed class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public GetOrderByIdQueryHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var customerId = _currentUser.UserId
            ?? throw new UnauthorizedException("User is not authenticated.");

        // Another customer's order returns 404, not 403 (IDOR protection)
        var order = await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == request.Id && o.CustomerId == customerId)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (order is null)
            throw new NotFoundException($"Order '{request.Id}' was not found.");

        return order;
    }
}