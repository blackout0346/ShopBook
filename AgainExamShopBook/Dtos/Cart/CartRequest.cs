namespace AgainExamShopBook.Dtos.Cart;

public class CartRequest
{
    
    public int BookId { get; set; }
    public int Quantity { get; set; } = 1;
}