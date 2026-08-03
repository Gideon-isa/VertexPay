using VertexPay.Modules.Transactions.Infrastructure.Database;

namespace VertexPay.Modules.Transactions.Infrastructure.Outbox;

internal static class OutboxSql
{
    public const string GetPendingMessages =
        $"""
        SELECT
            id,   
            content
        FROM {Schemas.Transaction}.outbox_messages
        WHERE processed_at IS NULL
        ORDER BY occurred_at
        LIMIT @Batch
        FOR UPDATE SKIP LOCKED
        """;

    public const string UpdateMessages =
        $"""
        UPDATE {Schemas.Transaction}.outbox_messages
        SET processed_at = @ProcessedAt,
            error = @Error
        WHERE id = @Id
        """;

    public const string InsertOutboxConsumerMessages =
        $"""
        INSERT INTO {Schemas.Transaction}.outbox_message_consumers(outbox_message_id, name)
        VALUES (@OutboxMessageId, @Name)
        """;

    public const string OutboxConsumerMessagesExists =
        $"""
        SELECT EXISTS(
            SELECT 1
            FROM {Schemas.Transaction}.outbox_message_consumers
            WHERE outbox_Message_id = @OutboxMessageId AND name = @Name)
        """;
}

