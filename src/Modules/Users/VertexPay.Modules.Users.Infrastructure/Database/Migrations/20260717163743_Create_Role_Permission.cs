using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VertexPay.Modules.Users.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class Create_Role_Permission : Migration
{
    private static readonly string[] columns = new[] { "permission_code", "role_name" };

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "role_permissions",
            schema: "users",
            columns: table => new
            {
                permission_code = table.Column<string>(type: "character varying(100)", nullable: false),
                role_name = table.Column<string>(type: "character varying(50)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_role_permissions", x => new { x.permission_code, x.role_name });
                table.ForeignKey(
                    name: "fk_role_permissions_permissions_permission_code",
                    column: x => x.permission_code,
                    principalSchema: "users",
                    principalTable: "permissions",
                    principalColumn: "code",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_role_permissions_roles_role_name",
                    column: x => x.role_name,
                    principalSchema: "users",
                    principalTable: "roles",
                    principalColumn: "name",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            schema: "users",
            table: "role_permissions",
            columns: columns,
            values: new object[,]
            {
                { "kyc:approve-tier", "Administrator" },
                { "kyc:review", "Administrator" },
                { "kyc:submit", "Member" },
                { "kyc:update", "Member" },
                { "ledger:read-all", "Administrator" },
                { "notification:read-own", "Member" },
                { "profile:read", "Member" },
                { "profile:update", "Member" },
                { "provider:disable", "Administrator" },
                { "provider:enable", "Administrator" },
                { "reconciliation:read", "Administrator" },
                { "refund:initiate", "Administrator" },
                { "transaction:create", "Member" },
                { "transaction:read-all", "Administrator" },
                { "transaction:read-own-transaction", "Member" },
                { "user:read-all", "Administrator" },
                { "wallet:freeze", "Administrator" },
                { "wallet:fund", "Member" },
                { "wallet:read-balance", "Member" },
                { "wallet:unfreeze", "Administrator" }
            });

        migrationBuilder.CreateIndex(
            name: "ix_role_permissions_role_name",
            schema: "users",
            table: "role_permissions",
            column: "role_name");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "role_permissions",
            schema: "users");
    }
}
