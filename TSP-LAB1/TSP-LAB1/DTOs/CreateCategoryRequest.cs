namespace TSP_LAB1.DTOs
{
    public sealed class CreateCategoryRequest
    {
        public required string Name { get; set; }

        public required string Slug { get; set; }

        public int SortOrder { get; set; }

        public int? ParentCategoryId { get; set; }
    }
}
