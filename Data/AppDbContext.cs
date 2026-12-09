using Microsoft.EntityFrameworkCore;
using PlatformWellSync.Models;

namespace PlatformWellSync.Data;

public class AppDbContext : DbContext
{
    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<Well> Wells => Set<Well>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=PlatformWellDb;Trusted_Connection=True;TrustServerCertificate=True");
    }
}