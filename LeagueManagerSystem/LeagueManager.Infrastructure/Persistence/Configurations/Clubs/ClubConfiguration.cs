using LeagueManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeagueManager.Infrastructure.Persistence.Configurations.Clubs
{
    public class ClubConfiguration : IEntityTypeConfiguration<Club>
    {
        public void Configure(EntityTypeBuilder<Club> builder)
        {
            //Table Name
            builder.ToTable("Clubs");

            //Primary Key
            builder.HasKey(c => c.Id);

            //Properties
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.PhotoUrl)
                .HasMaxLength(500);

            builder.Property(c => c.WebsiteUrl)
                .HasMaxLength(500);

            builder.Property(c => c.StadiumId)
                .IsRequired();

            builder.Property(c => c.LeagueId)
                .IsRequired();

            builder.Property(c => c.IsDeleted)
                .HasDefaultValue(false);

            builder.Property(c => c.FoundedYear)
                .IsRequired();

            //Check Constraint
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Club_FoundedYear", $"[{nameof(Club.FoundedYear)}] >= 1857 AND [{nameof(Club.FoundedYear)}] <= YEAR(GETUTCDATE())");
            });


            //Query Filter (Soft Delete)
            builder.HasQueryFilter(c => !c.IsDeleted);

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

            builder.OwnsOne(c => c.Links, links =>
            {
                links.Property(l => l.FacebookUrl)
                    .HasMaxLength(300)
                    .HasColumnName("FacebookUrl");

                links.Property(l => l.TwitterUrl)
                    .HasMaxLength(300)
                    .HasColumnName("TwitterUrl");

                links.Property(l => l.InstagramUrl)
                    .HasMaxLength(300)
                    .HasColumnName("InstagramUrl");

                links.Property(l => l.YoutubeUrl)
                    .HasMaxLength(300)
                    .HasColumnName("YoutubeUrl");

            }).Navigation(c => c.Links).IsRequired(false);

            //StaffMembers (Owned Collection)
            builder.OwnsMany(c => c.StaffMembers, staff =>
            {
                staff.ToTable("ClubStaff");

                staff.WithOwner().HasForeignKey("ClubId");

                staff.HasKey("Id");

                staff.Property(s => s.FullName)
                     .IsRequired()
                     .HasMaxLength(200);

                staff.Property(s => s.Role)
                     .IsRequired()
                     .HasConversion<string>();

                staff.Property<Guid>("Id");
            });

            //Relations
            builder.HasOne<League>()
                   .WithMany()
                   .HasForeignKey(c => c.LeagueId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Stadium>()
                   .WithMany()
                   .HasForeignKey(c => c.StadiumId)
                   .OnDelete(DeleteBehavior.Restrict);

            //Index
            builder.HasIndex(c => c.Name)
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0");


            //Audit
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
