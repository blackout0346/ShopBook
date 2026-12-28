using AgainExamShopBook.Dtos.Cart;

namespace AgainExamShopBook.Interface;

public interface ICartService
{
    
    public Task<CartResponse> GetCartByUserIdAsync(int userId);
    public Task<CartResponse> AddItemAsync(int userId, CartRequest request);
    public Task<CartResponse> RemoveItemAsync(int userId, int booksId);
    public Task ClearCartAsync(int userId);
}