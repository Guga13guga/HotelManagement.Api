using HotelManagement.Api.Core.Entitites;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Api.Core.Database;

public class HotelDbContext : DbContext
{
    public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options)
    {
    }

    public DbSet<Entitites.Hotel> Hotels { get; set; }

    public DbSet<Room> Rooms { get; set; }
    public DbSet<Attachments> Attachments { get; set; }

    public DbSet<RoomPictures> RoomPictures { get; set; }
}
