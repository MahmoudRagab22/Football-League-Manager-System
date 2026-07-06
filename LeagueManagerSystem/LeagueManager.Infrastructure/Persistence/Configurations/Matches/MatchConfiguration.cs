using LeagueManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeagueManager.Infrastructure.Persistence.Configurations.Matches
{
    public class MatchConfiguration : IEntityTypeConfiguration<Match>
    {
        public void Configure(EntityTypeBuilder<Match> builder)
        {
            // Table
            builder.ToTable("Matches");

            // PK
            builder.HasKey(m => m.Id);

            // Properties
            builder.Property(m => m.HomeClubId)
                   .IsRequired();

            builder.Property(m => m.AwayClubId)
                   .IsRequired();

            builder.Property(m => m.StadiumId)
                   .IsRequired();

            builder.Property(m => m.LeagueId)
                   .IsRequired();

            builder.Property(m => m.MatchDate)
                   .IsRequired();

            builder.Property(m => m.Status)
                   .IsRequired()
                   .HasConversion<string>();

            builder.Property(p => p.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            //Query Filter (Soft Delete)
            builder.HasQueryFilter(p => !p.IsDeleted);

            // Value Object (Score)
            builder.OwnsOne(m => m.Score, score =>
            {
                score.Property(s => s.HomeGoals)
                     .HasColumnName("HomeGoals");

                score.Property(s => s.AwayGoals)
                     .HasColumnName("AwayGoals");

            }).Navigation(m => m.Score).IsRequired(false);

            //Relations
            // Home Club
            builder.HasOne<Club>()
                .WithMany()
                .HasForeignKey(x => x.HomeClubId)
                .OnDelete(DeleteBehavior.Restrict);

            // Away Club
            builder.HasOne<Club>()
                .WithMany()
                .HasForeignKey(x => x.AwayClubId)
                .OnDelete(DeleteBehavior.Restrict);

            // Stadium
            builder.HasOne<Stadium>()
                .WithMany()
                .HasForeignKey(x => x.StadiumId)
                .OnDelete(DeleteBehavior.Restrict);

            // League
            builder.HasOne<League>()
                .WithMany()
                .HasForeignKey(x => x.LeagueId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(m => m.MatchDate);

            builder.HasIndex(m => new { m.HomeClubId, m.AwayClubId, m.MatchDate });

            // Check Constraints
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Match_Clubs",
                    $"[{nameof(Match.HomeClubId)}] <> [{nameof(Match.AwayClubId)}]"
                );
            });

            // Audit
            builder.Property(e => e.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(e => e.CreatedBy)
               .HasMaxLength(100);

            builder.Property(e => e.UpdatedBy)
               .HasMaxLength(100);
        }
    }
}