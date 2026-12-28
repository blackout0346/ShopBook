using AgainExamShopBook.Moduls;

namespace HomeSeller.CartService.Module;

public class CartItem
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public Cart Cart { get; set; } = null!;
    public int BooksId { get; set; }
    public Books Books { get; set; }
    public int Quantity { get; set; }
}