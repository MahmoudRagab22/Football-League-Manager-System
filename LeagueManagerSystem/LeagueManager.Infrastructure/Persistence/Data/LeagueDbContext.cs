using LeagueManager.Domain.Entities;
using LeagueManager.Domain.Entities.Common;
using LeagueManager.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Infrastructure.Persistence.Data
{
    public sealed class LeagueDbContext(DbContextOptions<LeagueDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Player> Players => Set<Player>();
        public DbSet<Club> Clubs => Set<Club>();
        public DbSet<League> Leagues => Set<League>();
        public DbSet<Match> Matches => Set<Match>();
        public DbSet<Transfer> Transfers => Set<Transfer>();
        public DbSet<Stadium> Stadiums => Set<Stadium>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LeagueDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
        public override int SaveChanges()
        {
            var entries = ChangeTracker.Entries<AuditableEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }

            return base.SaveChanges();
        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<AuditableEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
