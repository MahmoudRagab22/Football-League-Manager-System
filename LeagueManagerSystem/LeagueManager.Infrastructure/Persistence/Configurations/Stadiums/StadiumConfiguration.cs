using LeagueManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeagueManager.Infrastructure.Persistence.Configurations.Stadiums
{
    public class StadiumConfiguration : IEntityTypeConfiguration<Stadium>
    {
        public void Configure(EntityTypeBuilder<Stadium> builder)
        {
            //Table
            builder.ToTable("Stadiums");

            //PK
            builder.HasKey(s => s.Id);

            //Properties
            builder.Property(s=>s.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.Capacity)
                .IsRequired();

            builder.Property(s => s.PitchLength)
                .IsRequired();

            builder.Property(s => s.PitchWidth)
                .IsRequired();

            builder.Property(s => s.PhotoUrl)
                .HasMaxLength(500);

            builder.Property(s => s.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            //Query Filter (Soft Delete)
            builder.HasQueryFilter(s => !s.IsDeleted);

            //Check Constraints
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Stadium_Capacity", $"[{nameof(Stadium.Capacity)}] >= 3000");
                t.HasCheckConstraint("CK_Stadium_PitchLength", $"[{nameof(Stadium.PitchLength)}] BETWEEN 90 AND 120");
                t.HasCheckConstraint("CK_Stadium_PitchWidth", $"[{nameof(Stadium.PitchWidth)}] BETWEEN 45 AND 90");
                t.HasCheckConstraint("CK_Stadium_Dimensions", $"[{nameof(Stadium.PitchLength)}] > [{nameof(Stadium.PitchWidth)}]");
            });

            //Value Objects
            builder.OwnsOne(c => c.Address, address =>
            {
                address.Property(a => a.Country)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("Country");

                address.Property(a => a.City)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("City");

                address.Property(a => a.Street)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("Street");

                address.Property(a => a.Zipcode)
                    .HasMaxLength(20)
                    .HasColumnName("Zipcode");

            }).Navigation(s => s.Address).IsRequired();

            //Audit
            builder.Property(e => e.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(e => e.CreatedBy)
               .HasMaxLength(100);

            builder.Property(e => e.UpdatedBy)
               .HasMaxLength(100);

            //Index
            builder.HasIndex(s => s.Name)
               .IsUnique()
               .HasFilter("[IsDeleted] = 0");
        }
    }
}
