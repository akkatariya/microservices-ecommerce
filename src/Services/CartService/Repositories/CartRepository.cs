using CartService.Data;
using CartService.Models;
using Microsoft.EntityFrameworkCore;

namespace CartService.Repositories;

public class CartRepository : ICartRepository
{
    private readonly CartDbContext _context;

    public CartRepository(CartDbContext context)
    {
        _context = context;
    }

    public async Task<Cart> GetCartAsync(string userId)
    {
        var items = await _context.CartItems
            .Where(x => x.UserId == userId)
            .ToListAsync();

        return new Cart
        {
            UserId = userId,
            Items = items,
            LastUpdated = items.Any() ? items.Max(x => x.UpdatedAt) : DateTime.UtcNow
        };
    }

    public async Task<CartItem?> GetCartItemAsync(string userId, int productId)
    {
        return await _context.CartItems
            .FirstOrDefaultAsync(x => x.UserId == userId && x.ProductId == productId);
    }

    public async Task<CartItem> AddItemAsync(CartItem item)
    {
        _context.CartItems.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<CartItem> UpdateItemAsync(CartItem item)
    {
        item.UpdatedAt = DateTime.UtcNow;
        _context.CartItems.Update(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<bool> RemoveItemAsync(string userId, int productId)
    {
        var item = await GetCartItemAsync(userId, productId);
        if (item == null) return false;

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ClearCartAsync(string userId)
    {
        var items = await _context.CartItems
            .Where(x => x.UserId == userId)
            .ToListAsync();

        if (!items.Any()) return false;

        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();
        return true;
    }
}