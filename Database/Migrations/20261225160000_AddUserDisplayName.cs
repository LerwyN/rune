using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RUNE.Database;

#nullable disable

namespace RUNE.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261225160000_AddUserDisplayName")]
public sealed class AddUserDisplayName : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "DisplayName",
            table: "AspNetUsers",
            type: "character varying(40)",
            maxLength: 40,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Handle",
            table: "AspNetUsers",
            type: "character varying(100)",
            maxLength: 100,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "NormalizedHandle",
            table: "AspNetUsers",
            type: "character varying(100)",
            maxLength: 100,
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsHandleUnique",
            table: "AspNetUsers",
            type: "boolean",
            nullable: false,
            defaultValue: true);

        migrationBuilder.Sql("""
            UPDATE "AspNetUsers"
            SET "Handle" = CASE WHEN left("UserName", 1) = '@' THEN substring("UserName" FROM 2) ELSE "UserName" END,
                "NormalizedHandle" = upper(CASE WHEN left("UserName", 1) = '@' THEN substring("UserName" FROM 2) ELSE "UserName" END),
                "DisplayName" = COALESCE(NULLIF("DisplayName", ''), "UserName")
            WHERE "Handle" IS NULL;
            """);

        migrationBuilder.CreateIndex(
            name: "UserHandleIndex",
            table: "AspNetUsers",
            column: "NormalizedHandle",
            unique: true,
            filter: "\"IsHandleUnique\" = TRUE AND \"NormalizedHandle\" IS NOT NULL");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "UserHandleIndex", table: "AspNetUsers");
        migrationBuilder.DropColumn(name: "IsHandleUnique", table: "AspNetUsers");
        migrationBuilder.DropColumn(name: "NormalizedHandle", table: "AspNetUsers");
        migrationBuilder.DropColumn(name: "Handle", table: "AspNetUsers");
        migrationBuilder.DropColumn(name: "DisplayName", table: "AspNetUsers");
    }
}
