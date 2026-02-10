namespace Sprint2.Models;

public class Character
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public Universe Universe { get; set; }
    public DateTime FirstAppearance { get; set; }
    public string? ActorName { get; set; }

    public ICollection<CharacterMovie> CharacterMovies { get; set; } = new List<CharacterMovie>();
}
