namespace AgainExamShopBook.Dtos.Books;

public class BooksResponse
{
    public int Id { get; set; }
    public List<string> Images { get; set; }
    public string Page { get; set; } = string.Empty;
    public DateTime? ReleaseDate { get; set; } = null; 
    public decimal Price { get; set; } = 0;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
}