using System.ComponentModel.DataAnnotations;

namespace BibliotekaApi.Dtos;

public record CopyReadDto(int id, int bookId);

public class CopyCreateUpdateDto
{
    [Required]
    public int bookId { get; set; }
}
