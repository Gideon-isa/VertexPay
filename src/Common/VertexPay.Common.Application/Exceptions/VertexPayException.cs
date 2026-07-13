using VertexPay.Common.Domain;

namespace VertexPay.Common.Application.Exceptions;

public class VertexPayException : Exception
{
    public VertexPayException(string requestName, DomainError? error = default, Exception? innerException = default) : base("Application exception", innerException )
    {
        RequestName = requestName;
        Error = error;
    }

    public string RequestName { get; set; }
    public DomainError? Error { get; private set; }
}
