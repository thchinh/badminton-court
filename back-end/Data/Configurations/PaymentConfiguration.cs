using BadmintonCourt.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonCourt.Data.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable($"{nameof(Payment)}s");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Method)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.Property(x => x.ProviderTxnId)
            .HasMaxLength(128);

        builder.HasIndex(x => x.ProviderTxnId);

        // Restrict: payment records are financial history and must not be cascade-deleted.
        builder.HasOne(x => x.Booking)
            .WithMany(b => b.Payments)
            .HasForeignKey(x => x.BookingId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
