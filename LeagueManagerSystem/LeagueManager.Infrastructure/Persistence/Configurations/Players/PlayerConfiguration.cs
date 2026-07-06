using LeagueManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeagueManager.Infrastructure.Persistence.Configurations.Players
{
    public class PlayerConfiguration : IEntityTypeConfiguration<Player>
    {
        public void Configure(EntityTypeBuilder<Player> builder)
        {
            //Table
            builder.ToTable("Players");

            //Pk
            builder.HasKey(p => p.Id);

            //Properties
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.PhotoUrl)
                .HasMaxLength(500);

            builder.Property(p => p.Nationality)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Position)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(p => p.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(p => p.ClubId)
                .IsRequired(false);

            //Query Filter (Soft Delete)
            builder.HasQueryFilter(p => !p.IsDeleted);

            //Check Constraints
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Player_ShirtNo", $"[{nameof(Player.ShirtNo)}] IS NULL OR ([{nameof(Player.ShirtNo)}] BETWEEN 1 AND 99)");
                t.HasCheckConstraint("CK_Player_Height", $"[{nameof(Player.HeightInCm)}] IS NULL OR ([{nameof(Player.HeightInCm)}] >= 145)");
                t.HasCheckConstraint("CK_Player_Weight", $"[{nameof(Player.WeightInKg)}] IS NULL OR ([{nameof(Player.WeightInKg)}] > 40)");
            });

            builder.OwnsOne(p => p.Stats, stats =>
            {
                stats.Property(s => s.Appearances)
                     .HasColumnName("Appearances");

                stats.Property(s => s.Goals)
                     .HasColumnName("Goals");

                stats.Property(s => s.Assists)
                     .HasColumnName("Assists");
            }).Navigation(p => p.Stats).IsRequired(false);

            builder.OwnsOne(p => p.Contract, contract =>
            {
                contract.Property(c => c.StartDate)
                        .HasColumnName("ContractStartDate");

                contract.Property(c => c.EndDate)
                        .HasColumnName("ContractEndDate");

                contract.Property(c => c.SalaryPerMonth)
                        .HasColumnName("SalaryPerMonth")
                        .HasColumnType("decimal(18,2)");
            }).Navigation(p => p.Contract).IsRequired(false);

            builder.HasOne<Club>()
               .WithMany()
               .HasForeignKey(p => p.ClubId)
               .OnDelete(DeleteBehavior.SetNull);

            //Audit
            builder.Property(e => e.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(e => e.CreatedBy)
               .HasMaxLength(100);

            builder.Property(e => e.UpdatedBy)
               .HasMaxLength(100);

            //Index
            builder.HasIndex(p => new { p.Name, p.BirthDate, p.ClubId });

        }
    }
}
