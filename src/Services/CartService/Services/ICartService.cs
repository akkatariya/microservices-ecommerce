using CartService.Models;

namespace CartService.Services;

public interface ICartService
{
    Task<Cart> GetCartAsync(string userId);
    Task<Cart> AddToCartAsync(string userId, AddToCartRequest request);
    Task<Cart> UpdateCartItemAsync(string userId, int productId, int quantity);
    Task<Cart> RemoveFromCartAsync(string userId, int productId);
    Task<bool> ClearCartAsync(string userId);
}