using VertexPay.Modules.Ledger.Infrastructure.Database;

namespace VertexPay.Modules.Wallets.Infrastructure.Outbox;

internal static class OutboxSql
{
    public const string GetPendingMessages =
        $"""
        SELECT
            id,   
            content
        FROM {Schemas.Wallet}.outbox_messages
        WHERE processed_on_utc IS NULL
        ORDER BY occurred_on_utc
        LIMIT @Batch
        FOR UPDATE SKIP LOCKED
        """;

    public const string UpdateMessages =
        $"""
        UPDATE {Schemas.Wallet}.outbox_messages
        SET processed_on_utc = @ProcessedOnUtc,
            error = @Error
        WHERE id = @Id
        """;

    public const string InsertOutboxConsumerMessages =
        $"""
        INSERT INTO {Schemas.Wallet}.outbox_message_consumers(outbox_message_id, name)
        VALUES (@OutboxMessageId, @Name)
        """;

    public const string OutboxConsumerMessagesExists =
        $"""
        SELECT EXISTS(
            SELECT 1
            FROM {Schemas.Wallet}.outbox_message_consumers
            WHERE outbox_Message_id = @OutboxMessageId AND name = @Name)
        """;
}

