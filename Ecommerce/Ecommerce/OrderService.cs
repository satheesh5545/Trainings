using Microsoft.EntityFrameworkCore;

public class OrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string Message)> CheckoutAsync(int productId, int quantity)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null || product.IsDeleted)
                return (false, "Product not found.");

            if (product.StockQuantity < quantity)
                return (false, "Insufficient stock.");

            product.StockQuantity -= quantity;

            var order = new Order
            {
                ProductId = productId,
                Quantity = quantity,
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "Order placed successfully.");
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            return (false, "Sorry, the product was just purchased by someone else. Please try again.");
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
