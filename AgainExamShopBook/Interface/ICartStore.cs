
using HomeSeller.CartService.Module;

namespace AgainExamShopBook.Interface;

public interface ICartStore
{


    public Task AddItemAsync(CartItem cartItem, int userId);
    public Task<bool> RemoveItemAsync(int productId, int userId);
    public Task<Cart?> GetCartByUserIdAsync(int userId);
    public Task ClearCartAsync(int userId);
}