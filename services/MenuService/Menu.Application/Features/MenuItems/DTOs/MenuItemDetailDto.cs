namespace MenuSystem.Application.Features.MenuItems.DTOs;

public record MenuItemDetailDto(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    int DurationMinutes,
    bool IsActive,
    string? ImageUrl,
    Guid CategoryId,
    string CategoryName);
