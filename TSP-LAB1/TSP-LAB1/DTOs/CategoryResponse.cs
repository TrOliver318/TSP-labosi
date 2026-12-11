namespace TSP_LAB1.DTOs
{
    public sealed record CategoryResponse(
    int Id,
    string Name,
    string Slug,
    int SortOrder,
    int? ParentCategoryId);
}
