using AgainExamShopBook.Moduls;

namespace HomeSeller.CartService.Module;

public class Cart
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public Users User { get; set; }
    public ICollection<CartItem> CartItems { get; set; }
}