using System.ComponentModel.DataAnnotations;

namespace BibliotekaApi.Entities;

public class Book
{
    public int Id { get; set; }

    [Required, MinLength(1)]
    public string Title { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Year { get; set; }

    [Required]
    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    public List<Copy> Copies { get; set; } = new();
}
