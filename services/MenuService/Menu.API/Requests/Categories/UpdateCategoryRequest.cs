namespace MenuSystem.API.Requests.Categories;

public record UpdateCategoryRequest(string Name, string? Description = null);
