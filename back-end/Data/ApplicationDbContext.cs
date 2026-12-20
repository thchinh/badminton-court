using BadmintonCourt.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadmintonCourt.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<ClubTag> ClubTags => Set<ClubTag>();
    public DbSet<ClubPricing> ClubPricings => Set<ClubPricing>();
    public DbSet<VenueAmenity> VenueAmenities => Set<VenueAmenity>();
    public DbSet<ClubImage> ClubImages => Set<ClubImage>();
    public DbSet<Court> Courts => Set<Court>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<UserBooking> UserBookings => Set<UserBooking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }
}
