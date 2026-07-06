using System.Net;

namespace LeagueManager.Application.Exceptions
{
    public sealed class NotFoundException(string message, object key) : AppException($"{message} with identifier '{key}' was not found", HttpStatusCode.NotFound)
    {

    }
}
