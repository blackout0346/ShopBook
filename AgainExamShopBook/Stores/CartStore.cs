using AgainExamShopBook.Interface;
using AgainExamShopBook.Moduls;
using HomeSeller.CartService.Module;
using Microsoft.EntityFrameworkCore;

namespace AgainExamShopBook.Stores;

public class CartStore : ICartStore
{
    private AppDbContext _cartDbContext;


    public CartStore(AppDbContext context)
    {

        _cartDbContext = context;
    }

    public async Task AddItemAsync(CartItem cartItem, int userId)
    {
        var cart = await _cartDbContext.Cart
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null)
        {
            cart = new Cart
            {
                
                UserId = userId,
                CartItems = new List<CartItem>()
            };

            await _cartDbContext.Cart.AddAsync(cart);
        }

        var existingItem = cart.CartItems
            .FirstOrDefault(i => i.BooksId == cartItem.BooksId);
        if (existingItem != null)
        {
            existingItem.Quantity += cartItem.Quantity;
        }
        else
        {
            var newItem = new CartItem
            {
                
                CartId = cart.Id,
                BooksId = cartItem.BooksId,
                Quantity = cartItem.Quantity
            };
            await _cartDbContext.CartItem.AddAsync(newItem);
        }

        await _cartDbContext.SaveChangesAsync();
    }

    public async Task<bool> RemoveItemAsync(int productId, int userId)
    {
        var cart = await _cartDbContext.Cart.Include(c => c.CartItems).FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            return false;
        }

        var item =  cart.CartItems.FirstOrDefault(c => c.BooksId == productId);
        if (item != null)
        {
            cart.CartItems.Remove(item);
            await _cartDbContext.SaveChangesAsync();
          
            return true;
        }

        return false;
    }


    public async Task<Cart?> GetCartByUserIdAsync(int userId)
    {
     
        var cart = await _cartDbContext.Cart.Include(c => c.CartItems).FirstOrDefaultAsync(c => c.UserId == userId);
      

        return cart;
    }

    public async Task ClearCartAsync(int userId)
    {
        var cart = await _cartDbContext.Cart.Include(c => c.CartItems).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null || !cart.CartItems.Any())
        {
            return;
        }

        _cartDbContext.RemoveRange(cart.CartItems);

        await _cartDbContext.SaveChangesAsync();
      
    }
}