using Microsoft.AspNetCore.Identity;

namespace LeagueManager.Infrastructure.Identity
{
    public sealed class ApplicationUser : IdentityUser
    {
      
            public string FirstName { get; private set; } = string.Empty;
            public string LastName { get; private set; } = string.Empty;

            public ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();

            private ApplicationUser() { }

            public ApplicationUser(
                string firstName,
                string lastName,
                string userName,
                string email)
            {
                FirstName = firstName;
                LastName = lastName;

                UserName = userName;
                Email = email;
            }

            public string FullName => $"{FirstName} {LastName}";

            public void UpdateName(string firstName, string lastName)
            {
                FirstName = firstName;
                LastName = lastName;
            }
        }
}
