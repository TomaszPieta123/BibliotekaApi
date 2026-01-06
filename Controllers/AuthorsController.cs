using BibliotekaApi.Data;
using BibliotekaApi.Dtos;
using BibliotekaApi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaApi.Controllers;

[ApiController]
[Route("authors")]
public class AuthorsController : ControllerBase
{
    private readonly AppDbContext _db;
    public AuthorsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorReadDto>>> GetAll()
        => Ok(await _db.Authors.AsNoTracking()
            .Select(a => new AuthorReadDto(a.Id, a.FirstName, a.LastName))
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorReadDto>> GetById(int id)
    {
        var a = await _db.Authors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return a is null ? NotFound() : Ok(new AuthorReadDto(a.Id, a.FirstName, a.LastName));
    }

    [HttpPost]
    public async Task<ActionResult<AuthorReadDto>> Create(AuthorCreateUpdateDto dto)
    {
        var a = new Author { FirstName = dto.first_name, LastName = dto.last_name };
        _db.Authors.Add(a);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = a.Id }, new AuthorReadDto(a.Id, a.FirstName, a.LastName));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AuthorCreateUpdateDto dto)
    {
        var a = await _db.Authors.FirstOrDefaultAsync(x => x.Id == id);
        if (a is null) return NotFound();
        a.FirstName = dto.first_name;
        a.LastName = dto.last_name;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _db.Authors.FirstOrDefaultAsync(x => x.Id == id);
        if (a is null) return NotFound();
        _db.Authors.Remove(a);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
