using BadmintonCourt.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonCourt.Data.Configurations;

public sealed class VenueAmenityConfiguration : IEntityTypeConfiguration<VenueAmenity>
{
    public void Configure(EntityTypeBuilder<VenueAmenity> builder)
    {
        builder.ToTable("VenueAmenities");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(x => x.Icon)
            .HasMaxLength(100);

        builder.HasOne(x => x.Club)
            .WithMany(c => c.Amenities)
            .HasForeignKey(x => x.ClubId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
