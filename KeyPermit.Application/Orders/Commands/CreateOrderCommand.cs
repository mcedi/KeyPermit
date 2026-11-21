using KeyPermit.Application.Common.Exceptions;
using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Entities;
using KeyPermit.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.Orders.Commands;

public record CreateOrderCommand(List<Guid> KeyIds) : IRequest<Guid>;

public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public CreateOrderCommandHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var customerId = _currentUser.UserId
            ?? throw new UnauthorizedException("User is not authenticated.");

        var keys = await _context.Keys
            .Where(k => request.KeyIds.Contains(k.Id))
            .ToListAsync(cancellationToken);

        if (keys.Count != request.KeyIds.Count)
            throw new NotFoundException("One or more keys were not found.");

        var order = new Order(customerId, keys);

        _context.Orders.Add(order);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new DomainException("One or more keys were just sold. Please try again.");
        }

        return order.Id;
    }
}