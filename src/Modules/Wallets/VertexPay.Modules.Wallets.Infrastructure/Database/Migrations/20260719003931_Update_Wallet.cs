using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexPay.Modules.Wallets.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class Update_Wallet : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "closure_reason",
            schema: "wallet",
            table: "wallet",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "closure_type",
            schema: "wallet",
            table: "wallet",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "freeze_type",
            schema: "wallet",
            table: "wallet",
            type: "integer",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "closure_reason",
            schema: "wallet",
            table: "wallet");

        migrationBuilder.DropColumn(
            name: "closure_type",
            schema: "wallet",
            table: "wallet");

        migrationBuilder.DropColumn(
            name: "freeze_type",
            schema: "wallet",
            table: "wallet");
    }
}
