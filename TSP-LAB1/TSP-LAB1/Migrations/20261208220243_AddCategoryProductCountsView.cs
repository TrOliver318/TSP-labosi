using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TSP_LAB1.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryProductCountsView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE VIEW vw_category_product_counts AS
                SELECT
                    c."Id" AS "CategoryId",
                    c."Name" AS "CategoryName",
                    COUNT(pc."ProductId") AS "ProductCount"
                FROM "Categories" AS c
                LEFT JOIN "ProductCategories" AS pc
                    ON c."Id" = pc."CategoryId"
                GROUP BY c."Id", c."Name";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW vw_category_product_counts;");
        }
    }
}
