using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RUNE.Database;

#nullable disable

namespace RUNE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261212100000_AddPurchaseOptionDiscounts")]
public sealed class AddPurchaseOptionDiscounts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "OriginalPrice",
            table: "GamePurchaseOptions",
            type: "numeric",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "DiscountPercentage",
            table: "GamePurchaseOptions",
            type: "integer",
            nullable: false,
            defaultValue: 0);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "OriginalPrice", table: "GamePurchaseOptions");
        migrationBuilder.DropColumn(name: "DiscountPercentage", table: "GamePurchaseOptions");
    }
}
