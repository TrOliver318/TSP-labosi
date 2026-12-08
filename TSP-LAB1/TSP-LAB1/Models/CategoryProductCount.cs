namespace TSP_LAB1.Models
{
    public sealed class CategoryProductCount
    {
        public int CategoryId { get; set; }

        public required string CategoryName { get; set; }

        public long ProductCount { get; set; }
    }
}
