using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using RUNE.Database;

#nullable disable

namespace RUNE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261210130000_AddStandaloneFreeGameOffers")]
public sealed class AddStandaloneFreeGameOffers : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "FreeGameOffers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Position = table.Column<int>(type: "integer", nullable: false),
                GameId = table.Column<int>(type: "integer", nullable: true),
                Title = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                ImagePath = table.Column<string>(type: "text", nullable: true),
                ButtonText = table.Column<string>(type: "text", nullable: false),
                TargetUrl = table.Column<string>(type: "text", nullable: false),
                FreeUntilUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FreeGameOffers", x => x.Id);
                table.ForeignKey(name: "FK_FreeGameOffers_Games_GameId", column: x => x.GameId, principalTable: "Games", principalColumn: "Id", onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(name: "IX_FreeGameOffers_Position", table: "FreeGameOffers", column: "Position", unique: true);
        migrationBuilder.CreateIndex(name: "IX_FreeGameOffers_GameId", table: "FreeGameOffers", column: "GameId");

        migrationBuilder.Sql("""
            INSERT INTO "FreeGameOffers" ("Position", "GameId", "Title", "Description", "ImagePath", "ButtonText", "TargetUrl", "FreeUntilUtc", "IsActive")
            SELECT ROW_NUMBER() OVER (ORDER BY g."DisplayOrder", g."Id"), g."Id", g."Title", g."Description",
                   COALESCE(g."FreeGameImagePath", g."BannerImagePath", g."CoverImagePath"), 'Oyunu İncele',
                   '/Games/Details/' || g."Id"::text, g."FreeUntilUtc", TRUE
            FROM "Games" AS g
            WHERE g."IsFreeGame" = TRUE
            ORDER BY g."DisplayOrder", g."Id"
            LIMIT 6;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable(name: "FreeGameOffers");
}
