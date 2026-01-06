using BibliotekaApi.Data;
using BibliotekaApi.Dtos;
using BibliotekaApi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaApi.Controllers;

[ApiController]
[Route("copies")]
public class CopiesController : ControllerBase
{
    private readonly AppDbContext _db;
    public CopiesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CopyReadDto>>> GetAll()
        => Ok(await _db.Copies.AsNoTracking()
            .Select(c => new CopyReadDto(c.Id, c.BookId))
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CopyReadDto>> GetById(int id)
    {
        var c = await _db.Copies.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return c is null ? NotFound() : Ok(new CopyReadDto(c.Id, c.BookId));
    }

    [HttpPost]
    public async Task<ActionResult<CopyReadDto>> Create(CopyCreateUpdateDto dto)
    {
        var bookExists = await _db.Books.AnyAsync(b => b.Id == dto.bookId);
        if (!bookExists) return BadRequest(new { error = "Book not found" });

        var c = new Copy { BookId = dto.bookId };
        _db.Copies.Add(c);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = c.Id }, new CopyReadDto(c.Id, c.BookId));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CopyCreateUpdateDto dto)
    {
        var c = await _db.Copies.FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return NotFound();

        var bookExists = await _db.Books.AnyAsync(b => b.Id == dto.bookId);
        if (!bookExists) return BadRequest(new { error = "Book not found" });

        c.BookId = dto.bookId;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Copies.FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return NotFound();

        _db.Copies.Remove(c);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
