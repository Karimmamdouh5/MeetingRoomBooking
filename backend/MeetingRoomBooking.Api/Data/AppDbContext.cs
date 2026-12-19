using MeetingRoomBooking.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>(entity =>
        {
            entity.Property(r => r.Name).HasMaxLength(80).IsRequired();
            entity.HasData(
                new Room { Id = 1, Name = "Atlas", Capacity = 4, Floor = 1 },
                new Room { Id = 2, Name = "Nile", Capacity = 6, Floor = 1 },
                new Room { Id = 3, Name = "Oasis", Capacity = 8, Floor = 2 },
                new Room { Id = 4, Name = "Horizon", Capacity = 12, Floor = 2 },
                new Room { Id = 5, Name = "Summit", Capacity = 16, Floor = 3 });
        });
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.Property(b => b.Title).HasMaxLength(120).IsRequired();
            entity.Property(b => b.BookedBy).HasMaxLength(120).IsRequired();
            entity.HasOne(b => b.Room).WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(b => new { b.RoomId, b.StartTime, b.EndTime });
        });
    }
}
