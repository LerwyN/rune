using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RUNE.Database;

#nullable disable

namespace RUNE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261211150000_AdminHomepagePlacement")]
public sealed class AdminHomepagePlacement : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var column in new[]
        {
            "ShowInPopular", "ShowInFeatured", "ShowInUpcoming", "ShowInDeals",
            "ShowInFreeToPlay", "ShowInNewReleases"
        })
        {
            migrationBuilder.AddColumn<bool>(
                name: column,
                table: "Games",
                type: "boolean",
                nullable: false,
                defaultValue: true);
        }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var column in new[]
        {
            "ShowInPopular", "ShowInFeatured", "ShowInUpcoming", "ShowInDeals",
            "ShowInFreeToPlay", "ShowInNewReleases"
        })
        {
            migrationBuilder.DropColumn(name: column, table: "Games");
        }
    }
}
