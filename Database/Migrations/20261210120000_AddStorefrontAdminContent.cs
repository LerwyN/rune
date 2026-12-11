using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using RUNE.Database;

#nullable disable

namespace RUNE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261210120000_AddStorefrontAdminContent")]
public sealed class AddStorefrontAdminContent : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "FreeGameImagePath", table: "Games", type: "text", nullable: true);
        migrationBuilder.AddColumn<DateTimeOffset>(name: "FreeUntilUtc", table: "Games", type: "timestamp with time zone", nullable: true);

        migrationBuilder.CreateTable(
            name: "StoreBannerSlides",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Position = table.Column<int>(type: "integer", nullable: false),
                GameId = table.Column<int>(type: "integer", nullable: true),
                Title = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                ButtonText = table.Column<string>(type: "text", nullable: false),
                TargetUrl = table.Column<string>(type: "text", nullable: false),
                ImagePath = table.Column<string>(type: "text", nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StoreBannerSlides", x => x.Id);
                table.ForeignKey(name: "FK_StoreBannerSlides_Games_GameId", column: x => x.GameId, principalTable: "Games", principalColumn: "Id", onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(name: "IX_StoreBannerSlides_Position", table: "StoreBannerSlides", column: "Position", unique: true);
        migrationBuilder.CreateIndex(name: "IX_StoreBannerSlides_GameId", table: "StoreBannerSlides", column: "GameId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "StoreBannerSlides");
        migrationBuilder.DropColumn(name: "FreeGameImagePath", table: "Games");
        migrationBuilder.DropColumn(name: "FreeUntilUtc", table: "Games");
    }
}
