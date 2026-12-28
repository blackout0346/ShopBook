namespace AgainExamShopBook.Moduls;

public class ImagesItem
{
    public int Id { get; set; }
    
    public string Url { get; set; }
    public int BookId { get; set; }
    public Books Book { get; set; }
}