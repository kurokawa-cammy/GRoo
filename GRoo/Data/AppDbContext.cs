using Microsoft.EntityFrameworkCore;
using GRoo.Models;

namespace GRoo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Recruit> Recruits { get; set; }
    }
}
