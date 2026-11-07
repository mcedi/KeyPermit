namespace KeyPermit.Application.KeyCategories;

public record KeyCategoryDto(
        Guid Id, 
        string Name, 
        bool IsActive);
