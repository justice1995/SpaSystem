namespace MenuSystem.API.Requests.Categories;

public record CreateCategoryRequest(string Name, string? Description = null);
