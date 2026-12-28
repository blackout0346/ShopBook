namespace AgainExamShopBook.Moduls;

public class Books
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public Author Author { get; set; }
    public string Description { get; set; } = string.Empty;
    public int PublisherId { get; set; }
    public Publishers Publisher { get; set; }
    public ICollection<ImagesItem> Images { get; set; }
    public string Page { get; set; } = string.Empty;
    public DateTime? ReleaseDate { get; set; } = null; 
    public decimal Price { get; set; } = 0;
    
    
}