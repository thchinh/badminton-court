using BadmintonCourt.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonCourt.Data.Configurations;

public sealed class ClubImageConfiguration : IEntityTypeConfiguration<ClubImage>
{
    public void Configure(EntityTypeBuilder<ClubImage> builder)
    {
        builder.ToTable($"{nameof(ClubImage)}s");

        builder.HasKey( x => x.Id );

        builder.Property(x => x.ImageUrl)
            .IsRequired();

        builder.HasOne(x => x.Club)
            .WithMany(x => x.ClubImages)
            .HasForeignKey(x => x.ClubId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
