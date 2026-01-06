using BibliotekaApi.Data;
using BibliotekaApi.Dtos;
using BibliotekaApi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaApi.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _db;
    public BooksController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookReadDto>>> GetAll([FromQuery] int? authorId)
    {
        var q = _db.Books.AsNoTracking().Include(b => b.Author).AsQueryable();
        if (authorId.HasValue) q = q.Where(b => b.AuthorId == authorId.Value);

        var books = await q.ToListAsync();
        return Ok(books.Select(b => new BookReadDto(
            b.Id, b.Title, b.Year,
            new AuthorReadDto(b.Author!.Id, b.Author.FirstName, b.Author.LastName)
        )));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookReadDto>> GetById(int id)
    {
        var b = await _db.Books.AsNoTracking().Include(x => x.Author).FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NotFound();

        return Ok(new BookReadDto(
            b.Id, b.Title, b.Year,
            new AuthorReadDto(b.Author!.Id, b.Author.FirstName, b.Author.LastName)
        ));
    }

    [HttpPost]
    public async Task<ActionResult<BookReadDto>> Create(BookCreateUpdateDto dto)
    {
        var author = await _db.Authors.FirstOrDefaultAsync(a => a.Id == dto.authorId);
        if (author is null) return BadRequest(new { error = "Author not found" });

        var b = new Book { Title = dto.title, Year = dto.year, AuthorId = dto.authorId };
        _db.Books.Add(b);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = b.Id }, new BookReadDto(
            b.Id, b.Title, b.Year,
            new AuthorReadDto(author.Id, author.FirstName, author.LastName)
        ));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BookCreateUpdateDto dto)
    {
        var b = await _db.Books.FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NotFound();

        var authorExists = await _db.Authors.AnyAsync(a => a.Id == dto.authorId);
        if (!authorExists) return BadRequest(new { error = "Author not found" });

        b.Title = dto.title;
        b.Year = dto.year;
        b.AuthorId = dto.authorId;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var b = await _db.Books.FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NotFound();

        _db.Books.Remove(b);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
