using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TSP_LAB1.Data;
using TSP_LAB1.DTOs;
using TSP_LAB1.Interfaces;

namespace TSP_LAB1.Controllers;

[ApiController]
[Route("api/categories")]
[Authorize(Roles = "Admin")]
public sealed class CategoriesController(
    ShopDbContext db,
    ICategoryService categories) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await db.CategoryProductCounts
            .AsNoTracking()
            .OrderBy(x => x.CategoryId)
            .ToListAsync();

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(
        CreateCategoryRequest request,
        CancellationToken ct)
    {
        var result = await categories.CreateAsync(request, ct);

        return StatusCode(StatusCodes.Status201Created, result);
    }
}