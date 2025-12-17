namespace TP2.Models;

public class Genre
{
    public int Id { get; set; }
    public string GenreName { get; set; } = string.Empty;

    // One Genre → Many Movies
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}