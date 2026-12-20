using BadmintonCourt.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonCourt.Data.Configurations;

public sealed class CourtConfiguration : IEntityTypeConfiguration<Court>
{
    public void Configure(EntityTypeBuilder<Court> builder)
    {
        builder.ToTable($"{nameof(Court)}s");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.HasQueryFilter(x => !x.IsDelete);

        // Restrict: courts carry booking history, so a club must not hard-delete them.
        builder.HasOne(x => x.Club)
            .WithMany(c => c.Courts)
            .HasForeignKey(x => x.ClubId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
