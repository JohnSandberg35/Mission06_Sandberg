using Microsoft.EntityFrameworkCore;

namespace Mission06_Sandberg.Models
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {
            // Leave this empty intentionally
        }
        public DbSet<Movie> Movies { get; set; }
    }
}
