using Microsoft.EntityFrameworkCore;
using RazorMySqlApp.Models;

namespace RazorMySqlApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Persona> Personas { get; set; } = null!;
    }
}