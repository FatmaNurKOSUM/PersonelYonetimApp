using Microsoft.EntityFrameworkCore;
using PersonelYonetim.Models;

namespace PersonelYonetim.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Personel> Personeller { get; set; }
    public DbSet<User> Users { get; set; }
}