using System.ComponentModel.DataAnnotations;

namespace BibliotekaApi.Dtos;

public record BookReadDto(int id, string title, int year, AuthorReadDto author);

public class BookCreateUpdateDto
{
    [Required, MinLength(1)]
    public string title { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int year { get; set; }

    [Required]
    public int authorId { get; set; }
}
