
using BookCatalog.WebApi.DTO;
using BooksAccounting.WebApi.Data;
using BooksAccounting.WebApi.DTO;
using BooksAccounting.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BooksAccounting.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BooksController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET:
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
    {
        var books = await _context.Books
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                IsAvailable = b.IsAvailable,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.Name,
                CategoryId = b.CategoryId,
                CategoryName = b.Category.Name
            })
            .ToListAsync();

        return Ok(books);
    }

    // GET:
    [HttpGet("{id}")]
    public async Task<ActionResult<BookDto>> GetBook(int id)
    {
        var book = await _context.Books
            .Where(b => b.Id == id)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                IsAvailable = b.IsAvailable,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.Name,
                CategoryId = b.CategoryId,
                CategoryName = b.Category.Name
            })
            .FirstOrDefaultAsync();

        if (book == null)
            return NotFound();

        return Ok(book);
    }

    // POST:
    [HttpPost]
    public async Task<ActionResult<BookDto>> CreateBook(
        CreateBookDto dto)
    {
        var authorExists = await _context.Authors
            .AnyAsync(a => a.Id == dto.AuthorId);

        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == dto.CategoryId);

        if (!authorExists || !categoryExists)
            return BadRequest("Указанный автор или категория не найдены.");

        var book = new Book
        {
            Title = dto.Title,
            Year = dto.Year,
            IsAvailable = dto.IsAvailable,
            AuthorId = dto.AuthorId,
            CategoryId = dto.CategoryId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        var result = await _context.Books
            .Where(b => b.Id == book.Id)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                IsAvailable = b.IsAvailable,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.Name,
                CategoryId = b.CategoryId,
                CategoryName = b.Category.Name
            })
            .FirstAsync();

        return CreatedAtAction(
            nameof(GetBook),
            new { id = book.Id },
            result);
    }

    // PUT:
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(
        int id,
        UpdateBookDto dto)
    {
        var book = await _context.Books.FindAsync(id);

        if (book == null)
            return NotFound();

        var authorExists = await _context.Authors
            .AnyAsync(a => a.Id == dto.AuthorId);

        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == dto.CategoryId);

        if (!authorExists || !categoryExists)
            return BadRequest("Указанный автор или категория не найдены.");

        book.Title = dto.Title;
        book.Year = dto.Year;
        book.IsAvailable = dto.IsAvailable;
        book.AuthorId = dto.AuthorId;
        book.CategoryId = dto.CategoryId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE:
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _context.Books.FindAsync(id);

        if (book == null)
            return NotFound();

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
