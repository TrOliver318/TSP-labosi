using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TSP_LAB1.Migrations
{
    /// <inheritdoc />
    public partial class ConvertCategorySortOrderToInteger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Provjera ispravnosti postojecih podataka
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1
                        FROM "Categories"
                        WHERE "SortOrder" !~ '^[0-9]{1,4}$'
                    ) THEN
                        RAISE EXCEPTION
                            'SortOrder contains invalid values.';
                    END IF;
                END $$;
                """);

            // Konverzija postojecih vrijednosti u integer
            migrationBuilder.Sql("""
                ALTER TABLE "Categories"
                ALTER COLUMN "SortOrder" TYPE integer
                USING "SortOrder"::integer;
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Category_SortOrder",
                table: "Categories",
                sql: "\"SortOrder\" BETWEEN 0 AND 9999");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Category_SortOrder",
                table: "Categories");

            // Vracanje stupca na tekstualni tip
            migrationBuilder.Sql("""
                ALTER TABLE "Categories"
                ALTER COLUMN "SortOrder" TYPE text
                USING "SortOrder"::text;
                """);
        }
    }
}
