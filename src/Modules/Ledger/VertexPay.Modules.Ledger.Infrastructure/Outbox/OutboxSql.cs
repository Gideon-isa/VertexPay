namespace VertexPay.Modules.Ledger.Infrastructure.Outbox;

internal static class OutboxSql
{
    public const string GetPendingMessages =
        $"""
        SELECT
            id,   
            content
        FROM users.outbox_messages
        WHERE processed_on_utc IS NULL
        ORDER BY occurred_on_utc
        LIMIT @Batch
        FOR UPDATE SKIP LOCKED
        """;

    public const string UpdateMessages =
        $""""
        UPDATE users.outbox_messages
        SET processed_on_utc = @ProcessedOnUtc,
            error = @Error
        WHERE id = @Id
        """";

    public const string InsertOutboxConsumerMessages =
        """
        INSERT INTO ticketing.outbox_message_consumers(outbox_message_id, name)
        VALUES (@OutboxMessageId, @Name)
        """;

    public const string OutboxConsumerMessagesExists =
        """
        SELECT EXISTS(
            SELECT 1
            FROM ticketing.outbox_message_consumers
            WHERE outbox_Message_id = @OutboxMessageId AND name = @Name)
        """;
}

