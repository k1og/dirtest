namespace dta1.Contracts;

public record CartAddRequest(string CustomerId, string Barcode, int Quantity);

public record CartRemoveRequest(string CustomerId, string Barcode, int Quantity);

public record CartItemResponse(int Id, string Barcode, string Type, string Size, string Color, decimal Price, int Quantity);

public record CartResponse(string CustomerId, IReadOnlyList<CartItemResponse> Items);
