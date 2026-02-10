using Sprint2.Data;
using Sprint2.Models;
using Microsoft.EntityFrameworkCore;

using var db = new MarvelDbContext();
db.Database.EnsureCreated();

while (true)
{
    Console.WriteLine("\n=== MARVEL DATABASE ===");
    Console.WriteLine("1. Add Character");
    Console.WriteLine("2. Add Movie");
    Console.WriteLine("3. Assign Character to Movie");
    Console.WriteLine("4. List Characters with Movies");
    Console.WriteLine("5. Compare Comics vs MCU");
    Console.WriteLine("6. Exit");

    Console.Write("Choose an option: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1": AddCharacter(db); break;
        case "2": AddMovie(db); break;
        case "3": AssignCharacterToMovie(db); break;
        case "4": ListCharacters(db); break;
        case "5": CompareCharacters(db); break;
        case "6": return;
        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}

static void AddCharacter(MarvelDbContext db)
{
  
  while (true)
  {
      Console.Write("Name: ");
      var name = Console.ReadLine()!;

      Console.Write("Universe (1 = Comics, 2 = MCU): ");
      var universe = (Universe)int.Parse(Console.ReadLine()!);

      Console.Write("First Appearance ( MM DD, yyyy or yyyy-MM-dd): ");
      var inputDate = Console.ReadLine()!;
      DateTime firstAppearance;

      while (!DateTime.TryParse(inputDate, out firstAppearance))
    {
      Console.WriteLine("Invalid date. Please enter a valid date (e.g., May 3, 2008 or 2008-05-03): ");
      inputDate = Console.ReadLine();
    }


      Console.Write("Actor (MCU only, press Enter to skip): ");
      var actor = Console.ReadLine();

      var character = new Character
      {
          Name = name,
          Universe = universe,
          FirstAppearance = firstAppearance,
          ActorName = string.IsNullOrWhiteSpace(actor) ? null : actor
      };

      db.Characters.Add(character);
      db.SaveChanges();

      Console.WriteLine("✅ Character added!");

      Console.Write("Add another character? (Y/N): ");
      var again = Console.ReadLine()!;
      if (!again.Equals("Y", StringComparison.OrdinalIgnoreCase))
        break;
  }
  }

  static void AddMovie(MarvelDbContext db)
  {

    while (true)
    {
      
    
      Console.Write("Movie title: ");
      var title = Console.ReadLine()!;

      Console.Write("Release year: ");
      var year = int.Parse(Console.ReadLine()!);

      db.Movies.Add(new Movie { Title = title, ReleaseYear = year });
      db.SaveChanges();

      Console.WriteLine("🎬 Movie added");

      Console.Write("Add another movie? (Y/N): ");
      var again = Console.ReadLine()!;
      if (!again.Equals("Y", StringComparison.OrdinalIgnoreCase))
              break;

    }
  }

  static void AssignCharacterToMovie(MarvelDbContext db)
  {
    while (true)
    {
      
    
      var characters = db.Characters.OrderBy(c => c.Name).ToList();
      var movies = db.Movies.OrderBy(m => m.ReleaseYear).ToList();

      if (!characters.Any() || !movies.Any())
      {
          Console.WriteLine("Need characters AND movies first.");
          return;
      }

      Console.WriteLine("\nCharacters:");
  int index = 1;
  foreach (var c in characters)
  {
      Console.WriteLine($"{index}. {c.Name} ({c.Universe})");
      index++;
  }
  Console.Write("Character number: ");
  int charChoice = int.Parse(Console.ReadLine()!);
  int charId = characters[charChoice - 1].Id;


      Console.WriteLine("\nMovies (sorted by release year):");
  index = 1;
  foreach (var m in movies)
  {
      Console.WriteLine($"{index}. {m.Title} ({m.ReleaseYear})");
      index++;
  }
  Console.Write("Movie number: ");
  int movieChoice = int.Parse(Console.ReadLine()!);
  int movieId = movies[movieChoice - 1].Id;

      if (!db.CharacterMovies.Any(cm => cm.CharacterId == charId && cm.MovieId == movieId))
    {
      
    

      db.CharacterMovies.Add(new CharacterMovie
      {
          CharacterId = charId,
          MovieId = movieId
      });

      db.SaveChanges();
      Console.WriteLine("🔗 Linked!");
    }
    else
    {
      Console.WriteLine("⚠️ This character is already linked to this movie!");
    }

    Console.Write("Link another character to a movie? (Y/N): ");
    var again = Console.ReadLine()!;
    if (!again.Equals("Y", StringComparison.OrdinalIgnoreCase))
    break;
  }
}

static void ListCharacters(MarvelDbContext db)
{
    var characters = db.Characters
        .Include(c => c.CharacterMovies)
        .ThenInclude(cm => cm.Movie)
        .ToList();

    foreach (var c in characters)
    {
        Console.WriteLine(
            $"{c.Name} [{c.Universe}] - {c.FirstAppearance}" +
            (c.ActorName != null ? $" (Actor: {c.ActorName})" : ""));

        var moviesSorted = c.CharacterMovies
          .Select(cm => cm.Movie)
          .OrderBy(m => m.ReleaseYear);

        foreach (var m in moviesSorted)
          Console.WriteLine($" 🎬 {m.Title} ({m.ReleaseYear})");
          Console.WriteLine("");

    }
}

static void CompareCharacters(MarvelDbContext db)
{
    Console.Write("Enter character name: ");
    var name = Console.ReadLine()!;

    var versions = db.Characters
        .Where(c => c.Name == name)
        .ToList();

    if (!versions.Any())
    {
        Console.WriteLine("No character found.");
        return;
    }

    foreach (var v in versions)
    {
        Console.WriteLine($"\n--- {v.Universe} ---");
        Console.WriteLine($"First Appearance: {v.FirstAppearance}");
        if (v.ActorName != null)
            Console.WriteLine($"Actor: {v.ActorName}");
    }
    
}
