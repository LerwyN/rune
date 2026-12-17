using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RUNE.Database;

#nullable disable

namespace RUNE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261211170000_AddBannerCoverImage")]
public sealed class AddBannerCoverImage : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "CoverImagePath",
            table: "StoreBannerSlides",
            type: "text",
            nullable: true);

        migrationBuilder.Sql("UPDATE \"StoreBannerSlides\" SET \"CoverImagePath\" = \"ImagePath\" WHERE \"CoverImagePath\" IS NULL");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "CoverImagePath", table: "StoreBannerSlides");
    }
}
