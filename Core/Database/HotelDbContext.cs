using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Api.Core.Database;

public class HotelDbContext : DbContext
{
    public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options)
    {
    }

    public DbSet<Entitites.Hotel> Hotels { get; set; }
}
