using VertexPay.Modules.Payments.Infrastructure.Database;

namespace VertexPay.Modules.Payments.Infrastructure.Inbox;

internal static class InboxSql
{
    public const string GetInboxMessages =
        $"""
            SELECT
            id,
            content 
        FROM {Schemas.Payment}.inbox_messages
        WHERE processed_at IS NULL
        ORDER BY occurred_at
        LIMIT @Batch
        FOR UPDATE SKIP LOCKED
        """;

    public const string InsertInboxMessage =
            $"""
            INSERT INTO {Schemas.Payment}.inbox_messages(id, type, content, occurred_at)
            VALUES (@Id, @Type, @Content::json, @OccurredAt)
            """;

    public const string UpdateInboxMessage =
        $"""
            UPDATE {Schemas.Payment}.inbox_messages
        SET processed_at = @ProcessedAt,
            error = @Error
        WHERE id = @Id
        """;

    public const string InboxConsumerExists =
        $"""
        SELECT EXISTS(
            SELECT 1
            FROM {Schemas.Payment}.inbox_message_consumers
            WHERE inbox_message_id = @InboxMessageId AND name = @Name)
        """;


    public const string InsertInboxConsumer =
        $"""
        INSERT INTO {Schemas.Payment}.inbox_message_consumers(inbox_message_id, name)
        VALUES (@InboxMessageId, @Name)
        """;


}




