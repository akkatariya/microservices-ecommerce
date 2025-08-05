using CartService.Models;

namespace CartService.Repositories;

public interface ICartRepository
{
    Task<Cart> GetCartAsync(string userId);
    Task<CartItem?> GetCartItemAsync(string userId, int productId);
    Task<CartItem> AddItemAsync(CartItem item);
    Task<CartItem> UpdateItemAsync(CartItem item);
    Task<bool> RemoveItemAsync(string userId, int productId);
    Task<bool> ClearCartAsync(string userId);
}