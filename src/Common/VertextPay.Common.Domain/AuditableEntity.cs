namespace VertexPay.Common.Domain;

public abstract class AuditableEntity<TKey> : Entity<TKey> where TKey : notnull
{
    protected AuditableEntity() { }

    protected AuditableEntity(TKey id)
    {
        Id = id;
        CreatedAt = DateTimeOffset.Now;
        ModifiedAt = DateTimeOffset.Now;

    }

    public DateTimeOffset CreatedAt { get; protected set; }
    public DateTimeOffset? ModifiedAt { get; protected set; }
    public TKey? CreatedBy { get; protected set; }
    public TKey? ModifiedBy { get; protected set; }
}
