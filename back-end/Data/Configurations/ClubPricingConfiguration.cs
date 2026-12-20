using BadmintonCourt.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonCourt.Data.Configurations;

public sealed class ClubPricingConfiguration : IEntityTypeConfiguration<ClubPricing>
{
    public void Configure(EntityTypeBuilder<ClubPricing> builder)
    {
        builder.ToTable($"{nameof(ClubPricing)}s");

        builder.HasKey(x => x.Id);

        // Stored as int: 0 = Sunday ... 6 = Saturday.
        builder.Property(x => x.DayOfWeek)
            .IsRequired();

        builder.Property(x => x.HourRate)
            .HasPrecision(18, 2);

        builder.Property(x => x.MemberRate)
            .HasPrecision(18, 2);

        //builder.HasIndex(x => new { x.ClubId, x.DayOfWeek, x.StartTime });

        builder.HasOne(x => x.Club)
            .WithMany(c => c.Pricings)
            .HasForeignKey(x => x.ClubId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
