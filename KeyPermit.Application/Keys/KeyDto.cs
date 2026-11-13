namespace KeyPermit.Application.Keys;

// ActivationCode is intentionally excluded: only the owner may see it
public record KeyDto(
    Guid Id,
    string Name,
    string? Description,
    string? ImageUrl,
    decimal Price,
    string CategoryName,
    string TypeName,
    string PublisherName,
    bool IsSold,
    bool IsActive);