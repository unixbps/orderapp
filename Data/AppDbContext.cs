using Microsoft.EntityFrameworkCore;
using DotnetPostgresApp.Models;

namespace DotnetPostgresApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Items removed; only Orders are used now
        public DbSet<DotnetPostgresApp.Models.Order> Orders { get; set; }
    }
}