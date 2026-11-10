namespace KeyPermit.Application.KeyPublishers;

public record KeyPublisherDto(
        Guid Id,
        string Name,
        bool IsActive);
