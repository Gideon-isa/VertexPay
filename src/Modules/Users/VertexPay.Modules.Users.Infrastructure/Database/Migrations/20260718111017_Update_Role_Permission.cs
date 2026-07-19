using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexPay.Modules.Users.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class Update_Role_Permission : Migration
{
    private static readonly string[] columns = new[] { "permission_code", "role_name" };

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            schema: "users",
            table: "permissions",
            column: "code",
            value: "wallet:close");

        migrationBuilder.InsertData(
            schema: "users",
            table: "role_permissions",
            columns: columns,
            values: new object[] { "wallet:close", "Member" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            schema: "users",
            table: "role_permissions",
            keyColumns: columns,
            keyValues: new object[] { "wallet:close", "Member" });

        migrationBuilder.DeleteData(
            schema: "users",
            table: "permissions",
            keyColumn: "code",
            keyValue: "wallet:close");
    }
}
