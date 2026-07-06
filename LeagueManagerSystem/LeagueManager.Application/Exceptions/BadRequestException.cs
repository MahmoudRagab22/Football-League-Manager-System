using System.Net;

namespace LeagueManager.Application.Exceptions
{
    public sealed class BadRequestException(string message) : AppException(message, HttpStatusCode.BadRequest)
    {

    }
}
