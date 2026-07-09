using System.Data.Common;

namespace VertexPay.Common.Domain.Data;

public interface IDbConnectionFactory
{
    ValueTask<DbConnection> OpenConnectionAsync();
}
