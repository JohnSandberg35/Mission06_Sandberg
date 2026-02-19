using Microsoft.EntityFrameworkCore;

namespace Mission06_Sandberg.Models
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; } = null!;

        // Add this DbSet so your controller can call _context.Categories
        public DbSet<Category> Categories { get; set; } = null!;
    }
}
