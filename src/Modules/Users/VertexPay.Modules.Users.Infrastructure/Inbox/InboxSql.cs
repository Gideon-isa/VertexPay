using VertexPay.Modules.Users.Infrastructure.Database;

namespace VertexPay.Modules.Users.Infrastructure.Inbox;

internal static class InboxSql
{
    public const string GetInboxMessages =
        $"""
            SELECT
            id,
            content 
        FROM {Schemas.Users}.inbox_messages
        WHERE processed_on_utc IS NULL
        ORDER BY occurred_on_utc
        LIMIT @Batch
        FOR UPDATE SKIP LOCKED
        """;

    public const string InserInboxMessage =
            $"""
            INSERT INTO {Schemas.Users}.inbox_messages(id, type, content, occurred_on_utc)
            VALUES (@Id, @Type, @Content::json, @OccurredOnUtc)
            """;

    public const string UpdateInboxMessage =
        $"""
            UPDATE {Schemas.Users}.inbox_messages
        SET processed_on_utc = @ProcessedOnUtc,
            error = @Error
        WHERE id = @Id
        """;

    public const string InboxConsumerExists =
        $"""
        SELECT EXISTS(
            SELECT 1
            FROM {Schemas.Users}.inbox_message_consumers
            WHERE inbox_message_id = @InboxMessageId AND name = @Name)
        """;


    public const string InsertInboxConsumer =
        $"""
        INSERT INTO {Schemas.Users}.inbox_message_consumers(inbox_message_id, name)
        VALUES (@InboxMessageId, @Name)
        """;


}




