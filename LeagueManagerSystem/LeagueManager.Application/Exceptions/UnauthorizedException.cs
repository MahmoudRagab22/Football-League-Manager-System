
using System.Net;

namespace LeagueManager.Application.Exceptions
{
    public sealed class UnauthorizedException(string message) : AppException(message, HttpStatusCode.Unauthorized)
    {

    }
}
