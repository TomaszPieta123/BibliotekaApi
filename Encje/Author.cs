using System.ComponentModel.DataAnnotations;

namespace BibliotekaApi.Entities;

public class Author
{
    public int Id { get; set; }

    [Required, MinLength(1)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public string LastName { get; set; } = string.Empty;

    public List<Book> Books { get; set; } = new();
}
