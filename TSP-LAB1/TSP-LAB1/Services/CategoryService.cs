using Microsoft.EntityFrameworkCore;
using Npgsql;
using TSP_LAB1.Data;
using TSP_LAB1.DTOs;
using TSP_LAB1.Exceptions;
using TSP_LAB1.Interfaces;
using TSP_LAB1.Models;

namespace TSP_LAB1.Services;

public sealed class CategoryService(ShopDbContext db) : ICategoryService
{
    public async Task<CategoryResponse> CreateAsync(
        CreateCategoryRequest request,
        CancellationToken ct = default)
    {
        // Provjera postojanja nadredene kategorije
        if (request.ParentCategoryId.HasValue)
        {
            var parentExists = await db.Categories.AnyAsync(
                x => x.Id == request.ParentCategoryId.Value, ct);

            if (!parentExists)
                throw new ParentCategoryNotFoundException(
                    request.ParentCategoryId.Value);
        }

        // Kreiranje nove kategorije
        var category = new Category
        {
            Name = request.Name,
            Slug = request.Slug,
            SortOrder = request.SortOrder
                ?? throw new ArgumentException("SortOrder is required."),
            ParentCategoryId = request.ParentCategoryId
        };

        db.Categories.Add(category);

        // Spremanje kategorije i obrada duplikata
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg
                  && pg.SqlState == PostgresErrorCodes.UniqueViolation
                  && pg.ConstraintName == "IX_Categories_Slug")
        {
            throw new DuplicateCategorySlugException(request.Slug);
        }

        return new CategoryResponse(
            category.Id,
            category.Name,
            category.Slug,
            category.SortOrder,
            category.ParentCategoryId);
    }
}