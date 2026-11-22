namespace KeyPermit.Application.Orders;

public record OrderDto(
    Guid Id,
    decimal TotalPrice,
    DateTime CreatedAt,
    List<OrderItemDto> Items);

// ActivationCode is shown only to the order owner
public record OrderItemDto(
    Guid KeyId,
    string KeyName,
    decimal Price,
    string ActivationCode);