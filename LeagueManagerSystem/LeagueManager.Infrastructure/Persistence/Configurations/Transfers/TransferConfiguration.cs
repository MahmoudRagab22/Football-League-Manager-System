using LeagueManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeagueManager.Infrastructure.Persistence.Configurations.Transfers
{
    public class TransferConfiguration : IEntityTypeConfiguration<Transfer>
    {
        public void Configure(EntityTypeBuilder<Transfer> builder)
        {
            // Table
            builder.ToTable("Transfers");

            // PK
            builder.HasKey(t => t.Id);

            // Properties
            builder.Property(t => t.PlayerId)
                   .IsRequired();

            builder.Property(t => t.FromClubId)
                   .IsRequired(false);

            builder.Property(t => t.ToClubId)
                   .IsRequired();

            builder.Property(t => t.TransferFee)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(t => t.Status)
                   .IsRequired()
                   .HasConversion<string>();

            builder.Property(t => t.RejectionReason)
                   .HasMaxLength(500);

            // Indexes
            builder.HasIndex(t => t.PlayerId);

            builder.HasIndex(t => new { t.PlayerId, t.Status });

            // Check Constraints
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Transfer_Fee",
                    $"[{nameof(Transfer.TransferFee)}] >= 0"
                );

                t.HasCheckConstraint(
                    "CK_Transfer_Clubs",
                    $"[{nameof(Transfer.FromClubId)}] IS NULL OR [{nameof(Transfer.FromClubId)}] <> [{nameof(Transfer.ToClubId)}]"
                );
            });

            //Relations
            builder.HasOne<Player>()
                .WithMany()
                .HasForeignKey(t => t.PlayerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Club>()
                .WithMany()
                .HasForeignKey(t => t.ToClubId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Club>()
                .WithMany()
                .HasForeignKey(t => t.FromClubId)
                .OnDelete(DeleteBehavior.SetNull);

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