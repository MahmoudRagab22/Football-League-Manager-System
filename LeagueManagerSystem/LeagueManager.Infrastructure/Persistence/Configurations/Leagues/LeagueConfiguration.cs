using LeagueManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeagueManager.Infrastructure.Persistence.Configurations.Leagues
{
    public class LeagueConfiguration : IEntityTypeConfiguration<League>
    {
        public void Configure(EntityTypeBuilder<League> builder)
        {
            //Table
            builder.ToTable("Leagues");

            //PK
            builder.HasKey(l => l.Id);

            //Proprties
            builder.Property(l => l.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.SeasonYear)
                .IsRequired();

            builder.Property(l=>l.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            //Query Filter (Soft Delete)
            builder.HasQueryFilter(l => !l.IsDeleted);

            // Index (unique name + season)
            builder.HasIndex(l => new { l.Name, l.SeasonYear })
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0");

            // Check Constraint
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_League_SeasonYear",
                    $"[{nameof(League.SeasonYear)}] >= 1950"
                );
            });

            //Audit
            builder.Property(e => e.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        }
    }
}
