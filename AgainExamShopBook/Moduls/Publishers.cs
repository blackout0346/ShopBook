namespace AgainExamShopBook.Moduls;

public class Publishers
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } =string.Empty;
    public string City { get; set; }= string.Empty;
    public DateTime? Founded { get; set; } = null!;
    public ICollection<Books> Books { get; set; } = new List<Books>();
}