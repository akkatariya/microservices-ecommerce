namespace CartService.Models;

public class Cart
{
    public string UserId { get; set; } = string.Empty;
    public List<CartItem> Items { get; set; } = new();
    public decimal TotalAmount => Items.Sum(x => x.Price * x.Quantity);
    public int TotalItems => Items.Sum(x => x.Quantity);
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}