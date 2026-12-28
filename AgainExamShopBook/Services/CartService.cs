using AgainExamShopBook.Dtos.Cart;
using AgainExamShopBook.Interface;
using HomeSeller.CartService.Module;

namespace AgainExamShopBook.Services;

public class CartService : ICartService
{
    private readonly ICartStore _cartstore;

    public CartService( ICartStore cartstore)
    {

        _cartstore = cartstore;
     
    }
    public async Task<CartResponse> GetCartByUserIdAsync(int userId)
    {
     
        var cartByUser = await _cartstore.GetCartByUserIdAsync(userId);
        var cartResponse = MapToResponse(cartByUser, userId);
     
        return cartResponse;
    }

    public async Task<CartResponse> AddItemAsync(int userId, CartRequest request)
    {
        var cartitem = new CartItem
        {
            BooksId = request.BookId,
            Quantity = request.Quantity
        };
     
        await _cartstore.AddItemAsync(cartitem, userId);
      
        var updatedCart = await _cartstore.GetCartByUserIdAsync(userId);
        return MapToResponse(updatedCart, userId);
    }

    public async Task<CartResponse> RemoveItemAsync(int userId, int booksId)
    {
        await _cartstore.RemoveItemAsync(booksId, userId);

        var updatedCart = await _cartstore.GetCartByUserIdAsync(userId);
      
        return MapToResponse(updatedCart, userId);
    }

    public async Task ClearCartAsync(int userId)
    {
     
        await _cartstore.ClearCartAsync(userId);
    }

    private static CartResponse MapToResponse(Cart? cart, int userId)
    {
        if (cart == null)
        {
            return new CartResponse
            {
             
                UserId = userId,
                CartItems = new List<CartItemResponse>()
            };
        }

        return new CartResponse
        {
            Id = cart.Id,
            UserId = cart.UserId,
            CartItems = cart.CartItems.Select(i => new CartItemResponse
            {
                Id = i.Id,
                BookId = i.BooksId,
                Quantity = i.Quantity
            }).ToList()
        };
    }
}