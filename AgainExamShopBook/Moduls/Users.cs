using HomeSeller.CartService.Module;

namespace AgainExamShopBook.Moduls;

public class Users
{
    public int Id { get; set; }
    public string Login{ get; set; }
    public string HashPassword { get; set; }
    public ICollection<Cart>  Cart { get; set; }
}