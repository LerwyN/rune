using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RUNE.Database;

#nullable disable

namespace RUNE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261210090000_AddGameHomepageSections")]
public sealed class AddGameHomepageSections : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsBestSeller",
            table: "Games",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IsFreeGame",
            table: "Games",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<decimal>(
            name: "OriginalPrice",
            table: "Games",
            type: "numeric",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "IsBestSeller", table: "Games");
        migrationBuilder.DropColumn(name: "IsFreeGame", table: "Games");
        migrationBuilder.DropColumn(name: "OriginalPrice", table: "Games");
    }
}
