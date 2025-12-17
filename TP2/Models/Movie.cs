namespace TP2.Models;

public class Movie
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
    
    public ICollection<Customer>? Customers { get; set; }
    
    public string? ImageFile { get; set; }
    public DateTime? DateAjoutMovie { get; set; } = DateTime.Now;
    public int Stock { get; set; }
}