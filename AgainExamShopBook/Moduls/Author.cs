namespace AgainExamShopBook.Moduls;

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime DateOfBirth { get; set; }
    public DateTime DeathDate { get; set; }
    public ICollection<Books>  Books { get; set; }
}