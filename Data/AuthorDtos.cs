using System.ComponentModel.DataAnnotations;

namespace BibliotekaApi.Dtos;

public record AuthorReadDto(int id, string first_name, string last_name);

public class AuthorCreateUpdateDto
{
    [Required, MinLength(1)]
    public string first_name { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public string last_name { get; set; } = string.Empty;
}
