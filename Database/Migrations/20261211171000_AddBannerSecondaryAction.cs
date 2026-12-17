using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RUNE.Database;

#nullable disable

namespace RUNE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261211171000_AddBannerSecondaryAction")]
public sealed class AddBannerSecondaryAction : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "SecondaryAction",
            table: "StoreBannerSlides",
            type: "text",
            nullable: false,
            defaultValue: "None");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "SecondaryAction", table: "StoreBannerSlides");
    }
}
