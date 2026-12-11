using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using RUNE.Database;

#nullable disable

namespace RUNE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261211140000_AddGamePurchaseOptions")]
public sealed class AddGamePurchaseOptions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "GamePurchaseOptions",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GameId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                Price = table.Column<decimal>(type: "numeric", nullable: false),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsEnabled = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GamePurchaseOptions", x => x.Id);
                table.ForeignKey(
                    name: "FK_GamePurchaseOptions_Games_GameId",
                    column: x => x.GameId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_GamePurchaseOptions_GameId",
            table: "GamePurchaseOptions",
            column: "GameId");

        migrationBuilder.AddColumn<int>(name: "PurchaseOptionId", table: "CartItems", type: "integer", nullable: true);
        migrationBuilder.DropIndex(name: "IX_CartItems_UserId_GameId", table: "CartItems");
        migrationBuilder.CreateIndex(
            name: "IX_CartItems_UserId_GameId_PurchaseOptionId",
            table: "CartItems",
            columns: new[] { "UserId", "GameId", "PurchaseOptionId" },
            unique: true);
        migrationBuilder.CreateIndex(name: "IX_CartItems_PurchaseOptionId", table: "CartItems", column: "PurchaseOptionId");
        migrationBuilder.AddForeignKey(
            name: "FK_CartItems_GamePurchaseOptions_PurchaseOptionId",
            table: "CartItems",
            column: "PurchaseOptionId",
            principalTable: "GamePurchaseOptions",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_CartItems_GamePurchaseOptions_PurchaseOptionId", table: "CartItems");
        migrationBuilder.DropIndex(name: "IX_CartItems_PurchaseOptionId", table: "CartItems");
        migrationBuilder.DropIndex(name: "IX_CartItems_UserId_GameId_PurchaseOptionId", table: "CartItems");
        migrationBuilder.DropColumn(name: "PurchaseOptionId", table: "CartItems");
        migrationBuilder.CreateIndex(name: "IX_CartItems_UserId_GameId", table: "CartItems", columns: new[] { "UserId", "GameId" }, unique: true);
        migrationBuilder.DropTable(name: "GamePurchaseOptions");
    }
}
