namespace Sprint2.Models;

public class CharacterMovie
{
  public int CharacterId { get; set; }
  public Character Character { get; set; } = null!;

  public int MovieId { get; set; }
  public Movie Movie { get; set; } = null!;
}