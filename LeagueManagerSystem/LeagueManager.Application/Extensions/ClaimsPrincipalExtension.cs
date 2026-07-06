using System.Security.Claims;

namespace LeagueManager.Application.Extensions
{
    public static class ClaimsPrincipalExtension
    {
        public static string GetUserId(this ClaimsPrincipal user)
        {
            return user.FindFirst("uid")?.Value
                ?? throw new UnauthorizedAccessException("User is not authenticated.");
        }
    }
}

