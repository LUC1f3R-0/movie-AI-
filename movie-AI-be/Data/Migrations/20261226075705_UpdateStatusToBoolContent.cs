using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace movie_AI_be.Data.Migrations
{
    public partial class UpdateStatusToBoolContent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE contents
                ALTER COLUMN "Status" DROP DEFAULT;

                ALTER TABLE contents
                ALTER COLUMN "Status" TYPE boolean
                USING CASE
                    WHEN "Status" = 1 THEN TRUE
                    WHEN "Status" IN (0, 2) THEN FALSE
                END;

                ALTER TABLE contents
                ALTER COLUMN "Status" SET DEFAULT FALSE;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE contents
                ALTER COLUMN "Status" DROP DEFAULT;

                ALTER TABLE contents
                ALTER COLUMN "Status" TYPE integer
                USING CASE
                    WHEN "Status" = TRUE THEN 1
                    WHEN "Status" = FALSE THEN 2
                END;

                ALTER TABLE contents
                ALTER COLUMN "Status" SET DEFAULT 0;
                """);
        }
    }
}