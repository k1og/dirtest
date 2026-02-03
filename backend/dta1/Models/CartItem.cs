namespace dta1.Models;

public class CartItem
{
    public int Id { get; set; }
    public string CustomerId { get; set; } = string.Empty; // идентификатор покупателя (сессия/токен)
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public Product? Product { get; set; }
}
