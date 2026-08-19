namespace MenuSystem.API.Requests.MenuItems;

public record CreateMenuItemRequest(
    string Name,
    Guid CategoryId,
    decimal Price,
    int DurationMinutes,
    string? Description = null,
    string? ImageUrl = null);
