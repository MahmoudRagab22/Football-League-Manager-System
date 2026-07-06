using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeagueManager.Infrastructure.Identity
{
    [Owned]
    public sealed class RefreshToken
    {
        public string Token { get; private set; } = string.Empty;
    
        public DateTime ExpiresOn { get; private set; }
    
        public DateTime CreatedOn { get; private set; }
    
        public DateTime? RevokedOn { get; private set; }
    
        public bool IsExpired =>
            DateTime.UtcNow >= ExpiresOn;
    
        public bool IsActive =>
            RevokedOn is null && !IsExpired;
    
        private RefreshToken() { }
    
        public RefreshToken(string token, DateTime expiresOn)
        {
            Token = token;
            ExpiresOn = expiresOn;
            CreatedOn = DateTime.UtcNow;
        }
    
        public void Revoke()
        {
            RevokedOn = DateTime.UtcNow;
        }
    }

}
