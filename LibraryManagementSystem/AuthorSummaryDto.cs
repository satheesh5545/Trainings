using Microsoft.EntityFrameworkCore;
public class AuthorSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<BookSummaryDto> Books { get; set; }
}

public class BookSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public List<string> Genres { get; set; }
}
