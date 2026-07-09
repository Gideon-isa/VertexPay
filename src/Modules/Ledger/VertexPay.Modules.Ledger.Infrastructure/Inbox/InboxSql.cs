using VertexPay.Modules.Ledger.Infrastructure.Database;

namespace VertexPay.Modules.Ledger.Infrastructure.Inbox;

internal static class InboxSql
{
    public const string GetInboxMessages =
        $"""
            SELECT
            id,
            content 
        FROM {Schemas.Ledger}.inbox_messages
        WHERE processed_on_utc IS NULL
        ORDER BY occurred_on_utc
        LIMIT @Batch
        FOR UPDATE SKIP LOCKED
        """;

    public const string InserInboxMessage =
            $"""
            INSERT INTO {Schemas.Ledger}.inbox_messages(id, type, content, occurred_on_utc)
            VALUES (@Id, @Type, @Content::json, @OccurredOnUtc)
            """;

    public const string UpdateInboxMessage =
        $"""
            UPDATE {Schemas.Ledger}.inbox_messages
        SET processed_on_utc = @ProcessedOnUtc,
            error = @Error
        WHERE id = @Id
        """;

    public const string InboxConsumerExists =
        $"""
        SELECT EXISTS(
            SELECT 1
            FROM {Schemas.Ledger}.inbox_message_consumers
            WHERE inbox_message_id = @InboxMessageId AND name = @Name)
        """;


    public const string InsertInboxConsumer =
        $"""
        INSERT INTO {Schemas.Ledger}.inbox_message_consumers(inbox_message_id, name)
        VALUES (@InboxMessageId, @Name)
        """;


}




