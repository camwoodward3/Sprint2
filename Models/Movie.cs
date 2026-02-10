namespace Sprint2.Models;

public class Movie
{
  public int Id { get; set; }
  public string Title { get; set; } = null!;
  public int ReleaseYear { get; set; }

  public ICollection<CharacterMovie> CharacterMovies { get; set; } = new List <CharacterMovie>();
}