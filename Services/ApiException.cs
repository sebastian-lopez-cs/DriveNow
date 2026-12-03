using System.Net;

namespace DriveNow.Services;

public class ApiException(string message, HttpStatusCode? statusCode = null)
    : Exception(message)
{
    public HttpStatusCode? StatusCode { get; } = statusCode;

    public bool IsConflict => StatusCode == HttpStatusCode.Conflict;
}
