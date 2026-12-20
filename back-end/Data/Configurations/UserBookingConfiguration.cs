using BadmintonCourt.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonCourt.Data.Configurations;

public sealed class UserBookingConfiguration : IEntityTypeConfiguration<UserBooking>
{
    public void Configure(EntityTypeBuilder<UserBooking> builder)
    {
        builder.ToTable($"{nameof(UserBooking)}s");

        builder.HasKey(x => new { x.UserId, x.BookingId });

        builder.HasOne(x => x.User)
            .WithMany(u => u.UserBookings)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Booking)
            .WithMany(b => b.UserBookings)
            .HasForeignKey(x => x.BookingId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
