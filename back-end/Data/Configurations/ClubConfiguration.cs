using BadmintonCourt.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonCourt.Data.Configurations;

public sealed class ClubConfiguration : IEntityTypeConfiguration<Club>
{
    public void Configure(EntityTypeBuilder<Club> builder)
    {
        builder.ToTable($"{nameof(Club)}s");

        builder.HasKey( x => x.Id );

        builder.Property( x => x.Name )
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(x => x.ShortDescription)
            .HasMaxLength(200);

        builder.Property(x => x.LocationText)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.LocationLink)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Rating)
            .HasPrecision(3, 2);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.HasIndex(x => x.Slug)
            .IsUnique();

        builder.HasQueryFilter(x => !x.IsDelete);

        // Relationships to Courts, Pricings, Amenities and ClubTags are configured
        // on the dependent side (the entity that holds the ClubId foreign key).
    }
}
