using System.Net;

namespace vivestone.bff.Application.Exceptions;

public sealed class BackendErrorException(
    HttpStatusCode statusCode,
    string? backendResponse) : Exception("Erro retornado pelo backend")
{
    public HttpStatusCode StatusCode { get; } = statusCode;
    public string? BackendResponse { get; } = backendResponse;    
}