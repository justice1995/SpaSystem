using Asp.Versioning;
using MediatR;
using MenuSystem.API.Requests.MenuItems;
using MenuSystem.Application.Features.MenuItems.Commands.CreateMenuItem;
using MenuSystem.Application.Features.MenuItems.Commands.DeleteMenuItem;
using MenuSystem.Application.Features.MenuItems.Commands.ToggleMenuItemStatus;
using MenuSystem.Application.Features.MenuItems.Commands.UpdateMenuItem;
using MenuSystem.Application.Features.MenuItems.Queries.GetActiveMenuItems;
using MenuSystem.Application.Features.MenuItems.Queries.GetMenuItemById;
using MenuSystem.Application.Features.MenuItems.Queries.GetMenuItemsByCategory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenuSystem.API.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Authorize]
public class MenuItemsController : ControllerBase
{
    private readonly ISender _sender;

    public MenuItemsController(ISender sender) => _sender = sender;

    [HttpGet("active")]
    [AllowAnonymous]
    public async Task<IActionResult> GetActive(CancellationToken ct)
    {
        var result = await _sender.Send(new GetActiveMenuItemsQuery(), ct);
        return Ok(result);
    }

    [HttpGet("by-category/{categoryId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByCategory(Guid categoryId, CancellationToken ct)
    {
        var result = await _sender.Send(new GetMenuItemsByCategoryQuery(categoryId), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetMenuItemByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMenuItemRequest request, CancellationToken ct)
    {
        var result = await _sender.Send(new CreateMenuItemCommand(
            request.Name,
            request.CategoryId,
            request.Price,
            request.DurationMinutes,
            request.Description,
            request.ImageUrl), ct);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMenuItemRequest request, CancellationToken ct)
    {
        var result = await _sender.Send(new UpdateMenuItemCommand(
            id,
            request.Name,
            request.Price,
            request.DurationMinutes,
            request.Description,
            request.ImageUrl), ct);

        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new DeleteMenuItemCommand(id), ct);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    [HttpPatch("{id:guid}/toggle")]
    public async Task<IActionResult> Toggle(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new ToggleMenuItemStatusCommand(id), ct);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }
}
