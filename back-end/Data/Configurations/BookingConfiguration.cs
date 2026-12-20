using BadmintonCourt.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonCourt.Data.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable($"{nameof(Booking)}s");

        builder.HasKey(x => x.Id);
        builder.HasQueryFilter(x => !x.IsDelete);

        builder.Property(x => x.BookingCode)
            .IsRequired()
            .HasMaxLength(32);

        builder.Property(x => x.TotalAmount)
            .HasPrecision(18, 2);

        builder.HasIndex(x => x.BookingCode)
            .IsUnique();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32);

        // Restrict: keeps booking history if a user is removed, and avoids
        // multiple cascade paths to UserBookings (User -> Booking -> UserBooking).
        builder.HasOne(x => x.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.BookingParent)
            .WithMany(x => x.BookingChildrens)
            .HasForeignKey(x => x.BookingParentId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
