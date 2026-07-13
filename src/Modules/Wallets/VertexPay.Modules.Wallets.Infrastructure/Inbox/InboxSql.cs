using VertexPay.Modules.Ledger.Infrastructure.Database;

namespace VertexPay.Modules.Wallets.Infrastructure.Inbox;

internal static class InboxSql
{
    public const string GetInboxMessages =
        $"""
            SELECT
            id,
            content 
        FROM {Schemas.Wallet}.inbox_messages
        WHERE processed_at IS NULL
        ORDER BY occurred_at
        LIMIT @Batch
        FOR UPDATE SKIP LOCKED
        """;

    public const string InserInboxMessage =
            $"""
            INSERT INTO {Schemas.Wallet}.inbox_messages(id, type, content, occurred_on_utc)
            VALUES (@Id, @Type, @Content::json, @OccurredOnUtc)
            """;

    public const string UpdateInboxMessage =
        $"""
            UPDATE {Schemas.Wallet}.inbox_messages
        SET processed_at = @ProcessedAt,
            error = @Error
        WHERE id = @Id
        """;

    public const string InboxConsumerExists =
        $"""
        SELECT EXISTS(
            SELECT 1
            FROM {Schemas.Wallet}.inbox_message_consumers
            WHERE inbox_message_id = @InboxMessageId AND name = @Name)
        """;


    public const string InsertInboxConsumer =
        $"""
        INSERT INTO {Schemas.Wallet}.inbox_message_consumers(inbox_message_id, name)
        VALUES (@InboxMessageId, @Name)
        """;


}




