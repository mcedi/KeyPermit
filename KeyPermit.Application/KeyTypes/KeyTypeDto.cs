namespace KeyPermit.Application.KeyTypes;

public record KeyTypeDto(
        Guid Id,
        string Name,
        bool IsActive);