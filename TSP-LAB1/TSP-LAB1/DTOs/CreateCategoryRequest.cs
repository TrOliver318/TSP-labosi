using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace TSP_LAB1.DTOs
{
    [JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
    public sealed class CreateCategoryRequest
    {
        [Required]
        [MaxLength(80)]
        public required string Name { get; set; }

        [Required]
        [MaxLength(80)]
        [RegularExpression("^[a-z0-9]+(-[a-z0-9]+)*$")]
        public required string Slug { get; set; }

        [Required]
        [Range(0, 9999)]
        [JsonNumberHandling(JsonNumberHandling.Strict)]
        public int? SortOrder { get; set; }

        [Range(1, int.MaxValue)]
        [JsonNumberHandling(JsonNumberHandling.Strict)]
        public int? ParentCategoryId { get; set; }
    }
}
