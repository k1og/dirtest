using dta1.Enums;

namespace dta1.Models;

public class Product
{
    public int Id { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Color { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public int ProductTypeId { get; set; }
    public ProductType ProductType { get; set; } = null!;
    public int Quantity { get; set; }
}
