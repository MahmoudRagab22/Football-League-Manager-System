using System.Net;

namespace LeagueManager.Application.Exceptions
{
    public sealed class ForbiddenException(string message) : AppException(message, HttpStatusCode.Forbidden)
    {

    }
}
