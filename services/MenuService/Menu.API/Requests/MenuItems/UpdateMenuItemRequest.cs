namespace MenuSystem.API.Requests.MenuItems;

public record UpdateMenuItemRequest(
    string Name,
    decimal Price,
    int DurationMinutes,
    string? Description = null,
    string? ImageUrl = null);
