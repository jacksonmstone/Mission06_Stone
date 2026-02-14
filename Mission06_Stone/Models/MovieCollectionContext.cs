using Microsoft.EntityFrameworkCore;

namespace Mission06_Stone.Models;

public class MovieCollectionContext : DbContext
{
    public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>().HasData(
            new Movie
            {
                MovieId = 1,
                Category = "Action",
                Title = "The Dark Knight",
                Year = 2008,
                Director = "Christopher Nolan",
                Rating = "PG-13",
                Edited = false,
                LentTo = null,
                Notes = "All-time favorite"
            },
            new Movie
            {
                MovieId = 2,
                Category = "Sci-Fi",
                Title = "Interstellar",
                Year = 2014,
                Director = "Christopher Nolan",
                Rating = "PG-13",
                Edited = false,
                LentTo = null,
                Notes = "Great soundtrack"
            },
            new Movie
            {
                MovieId = 3,
                Category = "Drama",
                Title = "The Shawshank Redemption",
                Year = 1994,
                Director = "Frank Darabont",
                Rating = "R",
                Edited = null,
                LentTo = null,
                Notes = "Classic"
            }
        );
    }
}
