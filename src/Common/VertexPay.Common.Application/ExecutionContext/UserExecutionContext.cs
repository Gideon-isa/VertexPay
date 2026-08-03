using VertexPay.Common.Domain.Authorization;

namespace VertexPay.Common.Application.ExecutionContext;

public static class UserExecutionContext
{
    public static Guid GetLoginUserId(VertexExecutionContext executionContext)
    {
        return executionContext switch
        {
            UserContext usContext => usContext.UserId,
            AdminContext adminContext => adminContext.AdminId,
            _ => Guid.Empty,
        };
    }
}
