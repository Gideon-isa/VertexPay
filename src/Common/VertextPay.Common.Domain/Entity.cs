using System.Diagnostics.CodeAnalysis;

namespace VertextPay.Common.Domain;

public abstract class Entity<TKey> where TKey : notnull
{
    protected Entity() {}
    protected Entity(TKey id)
    {
        Id = id;
    }
    public TKey Id { get;  init; }
    public bool IsDeleted { get; set; }


    public override bool Equals(object? obj)
    {
        return obj is Entity<TKey> other
            && EqualityComparer<TKey>.Default.Equals(Id, other.Id);
    }

    public override int GetHashCode()
    {
        return EqualityComparer<TKey>.Default.GetHashCode(Id);
    }
}

