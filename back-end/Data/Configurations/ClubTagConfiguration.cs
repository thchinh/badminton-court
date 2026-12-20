using BadmintonCourt.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonCourt.Data.Configurations;

public sealed class ClubTagConfiguration : IEntityTypeConfiguration<ClubTag>
{
    public void Configure(EntityTypeBuilder<ClubTag> builder)
    {
        builder.ToTable($"{nameof(ClubTag)}s");

        builder.HasKey(x => new { x.ClubId, x.TagId });

        builder.HasOne(x => x.Club)
            .WithMany(c => c.ClubTags)
            .HasForeignKey(x => x.ClubId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Tag)
            .WithMany(t => t.ClubTags)
            .HasForeignKey(x => x.TagId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
