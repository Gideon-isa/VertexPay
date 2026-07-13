using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VertexPay.Modules.Ledger.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class Create_Database : Migration
{
    private static readonly string[] columns = new[] { "provider_id", "product_type" };
    private static readonly string[] columnsArray = new[] { "ledger_transaction_id", "type" };

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "ledger");

        migrationBuilder.CreateTable(
            name: "commission_policy",
            schema: "ledger",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                product_type = table.Column<string>(type: "text", nullable: false),
                commission_type = table.Column<string>(type: "text", nullable: false),
                rate_or_amount = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                effective_from_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                deactivated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                modified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_by = table.Column<Guid>(type: "uuid", nullable: false),
                modified_by = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_commission_policy", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "inbox_message_consumers",
            schema: "ledger",
            columns: table => new
            {
                inbox_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_inbox_message_consumers", x => new { x.inbox_message_id, x.name });
            });

        migrationBuilder.CreateTable(
            name: "inbox_messages",
            schema: "ledger",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "text", nullable: false),
                content = table.Column<string>(type: "jsonb", maxLength: 2000, nullable: false),
                occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                processed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                error = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_inbox_messages", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ledger_transactions",
            schema: "ledger",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                business_transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                reverses_ledger_transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                modified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_by = table.Column<Guid>(type: "uuid", nullable: false),
                modified_by = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_ledger_transactions", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "outbox_message_consumers",
            schema: "ledger",
            columns: table => new
            {
                outbox_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_outbox_message_consumers", x => new { x.outbox_message_id, x.name });
            });

        migrationBuilder.CreateTable(
            name: "outbox_messages",
            schema: "ledger",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "text", nullable: false),
                content = table.Column<string>(type: "jsonb", maxLength: 2000, nullable: false),
                occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                processed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                error = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_outbox_messages", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ledger_entries",
            schema: "ledger",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                account_type = table.Column<string>(type: "text", nullable: false),
                account_reference_id = table.Column<Guid>(type: "uuid", nullable: true),
                type = table.Column<string>(type: "text", nullable: false),
                amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                ledger_transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                modified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_by = table.Column<Guid>(type: "uuid", nullable: false),
                modified_by = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_ledger_entries", x => x.id);
                table.ForeignKey(
                    name: "fk_ledger_entries_ledger_transaction_ledger_transaction_id",
                    column: x => x.ledger_transaction_id,
                    principalSchema: "ledger",
                    principalTable: "ledger_transactions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_commission_policy_provider_id_product_type",
            schema: "ledger",
            table: "commission_policy",
            columns: columns,
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_ledger_entries_ledger_transaction_id",
            schema: "ledger",
            table: "ledger_entries",
            column: "ledger_transaction_id");

        migrationBuilder.CreateIndex(
            name: "ix_ledger_entries_ledger_transaction_id_type",
            schema: "ledger",
            table: "ledger_entries",
            columns: columnsArray);

        migrationBuilder.CreateIndex(
            name: "ix_ledger_transactions_business_transaction_id",
            schema: "ledger",
            table: "ledger_transactions",
            column: "business_transaction_id");

        migrationBuilder.CreateIndex(
            name: "ix_ledger_transactions_created_at_utc",
            schema: "ledger",
            table: "ledger_transactions",
            column: "created_at_utc");

        migrationBuilder.CreateIndex(
            name: "ix_ledger_transactions_reverses_ledger_transaction_id",
            schema: "ledger",
            table: "ledger_transactions",
            column: "reverses_ledger_transaction_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "commission_policy",
            schema: "ledger");

        migrationBuilder.DropTable(
            name: "inbox_message_consumers",
            schema: "ledger");

        migrationBuilder.DropTable(
            name: "inbox_messages",
            schema: "ledger");

        migrationBuilder.DropTable(
            name: "ledger_entries",
            schema: "ledger");

        migrationBuilder.DropTable(
            name: "outbox_message_consumers",
            schema: "ledger");

        migrationBuilder.DropTable(
            name: "outbox_messages",
            schema: "ledger");

        migrationBuilder.DropTable(
            name: "ledger_transactions",
            schema: "ledger");
    }
}
