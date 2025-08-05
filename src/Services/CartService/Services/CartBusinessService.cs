using CartService.Models;
using CartService.Repositories;
using System.Text.Json;

namespace CartService.Services;

public class CartBusinessService : ICartService
{
    private readonly ICartRepository _repository;
    private readonly HttpClient _httpClient;
    private readonly ILogger<CartBusinessService> _logger;

    public CartBusinessService(
        ICartRepository repository, 
        HttpClient httpClient, 
        ILogger<CartBusinessService> logger)
    {
        _repository = repository;
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<Cart> GetCartAsync(string userId)
    {
        return await _repository.GetCartAsync(userId);
    }

    public async Task<Cart> AddToCartAsync(string userId, AddToCartRequest request)
    {
        // Validate product exists and get details
        var product = await GetProductDetailsAsync(request.ProductId);
        if (product == null)
        {
            throw new ArgumentException($"Product with ID {request.ProductId} not found");
        }

        var existingItem = await _repository.GetCartItemAsync(userId, request.ProductId);
        
        if (existingItem != null)
        {
            // Update quantity if item already exists
            existingItem.Quantity += request.Quantity;
            await _repository.UpdateItemAsync(existingItem);
        }
        else
        {
            // Add new item
            var cartItem = new CartItem
            {
                UserId = userId,
                ProductId = request.ProductId,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = request.Quantity
            };
            
            await _repository.AddItemAsync(cartItem);
        }

        return await _repository.GetCartAsync(userId);
    }

    public async Task<Cart> UpdateCartItemAsync(string userId, int productId, int quantity)
    {
        if (quantity <= 0)
        {
            await _repository.RemoveItemAsync(userId, productId);
        }
        else
        {
            var existingItem = await _repository.GetCartItemAsync(userId, productId);
            if (existingItem == null)
            {
                throw new ArgumentException($"Cart item not found for product {productId}");
            }

            existingItem.Quantity = quantity;
            await _repository.UpdateItemAsync(existingItem);
        }

        return await _repository.GetCartAsync(userId);
    }

    public async Task<Cart> RemoveFromCartAsync(string userId, int productId)
    {
        await _repository.RemoveItemAsync(userId, productId);
        return await _repository.GetCartAsync(userId);
    }

    public async Task<bool> ClearCartAsync(string userId)
    {
        return await _repository.ClearCartAsync(userId);
    }

    private async Task<ProductDto?> GetProductDetailsAsync(int productId)
    {
        try
        {
            // Call CatalogService to get product details
            var response = await _httpClient.GetAsync($"http://catalogservice:8080/api/products/{productId}");
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to get product details for product {ProductId}. Status: {StatusCode}", 
                    productId, response.StatusCode);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<ProductDto>(json, options);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting product details for product {ProductId}", productId);
            return null;
        }
    }
}

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
}