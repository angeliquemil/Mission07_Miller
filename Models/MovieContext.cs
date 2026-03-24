using Microsoft.EntityFrameworkCore;

namespace Mission6.Models;
// Context File
public class MovieContext : DbContext
{
    public MovieContext(DbContextOptions<MovieContext> options) : base(options)
    {
    }
    // Movie and Category Dbs
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Category> Categories { get; set; }
}