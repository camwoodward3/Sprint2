using Microsoft.EntityFrameworkCore;
using Sprint2.Models;

namespace Sprint2.Data;

public class MarvelDbContext : DbContext
{
    public DbSet<Character> Characters => Set<Character>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<CharacterMovie> CharacterMovies => Set<CharacterMovie>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=marvel.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CharacterMovie>()
            .HasKey(cm => new { cm.CharacterId, cm.MovieId });
    }
}
