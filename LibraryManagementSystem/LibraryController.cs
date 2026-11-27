using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc; // Add this using directive

[ApiController]
[Route("api/[controller]")]
public class LibraryController : ControllerBase
{
    private readonly LibraryContext _context;
    public LibraryController(LibraryContext context) => _context = context;

    // Insert Author with Books and existing Genres
    [HttpPost("add-author-with-books")]
    public async Task<IActionResult> AddAuthorWithBooks()
    {
        // Assume genres already exist with Ids 1 and 2
        var genres = await _context.Genres.Where(g => g.Id == 1 || g.Id == 2).ToListAsync();

        var author = new Author
        {
            Name = "Jane Austen",
            Bio = "Famous novelist",
            Books = new List<Book>
            {
                new Book { Title = "Pride and Prejudice", ISBN = "1111", PublishedYear = 1813, Genres = genres },
                new Book { Title = "Sense and Sensibility", ISBN = "2222", PublishedYear = 1811, Genres = genres }
            }
        };

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return Ok(author);
    }

    // Eager loading with Include/ThenInclude
    [HttpGet("author-with-books-genres/{id}")]
    public async Task<ActionResult<Author>> GetAuthorWithBooksGenres(int id)
    {
        var author = await _context.Authors
            .Include(a => a.Books)
                .ThenInclude(b => b.Genres)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author == null) return NotFound();
        return author;
    }

    // Projection to DTO
    [HttpGet("author-summary/{id}")]
    public async Task<ActionResult<AuthorSummaryDto>> GetAuthorSummary(int id)
    {
        var authorDto = await _context.Authors
            .Where(a => a.Id == id)
            .Select(a => new AuthorSummaryDto
            {
                Id = a.Id,
                Name = a.Name,
                Books = a.Books.Select(b => new BookSummaryDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Genres = b.Genres.Select(g => g.Name).ToList()
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (authorDto == null) return NotFound();
        return authorDto;
    }
}
