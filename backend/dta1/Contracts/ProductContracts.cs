namespace dta1.Contracts;

public record ProductCreateRequest(string Barcode, decimal Price, string Color, string Size, int ProductTypeId, int Quantity);

public record ProductResponse(int Id, string Barcode, decimal Price, string Color, string Size, int ProductTypeId, string ProductTypeName, int Quantity);

public record ProductTypeCreateRequest(string Name);

public record ProductTypeResponse(int Id, string Name);

public record PurchaseFromCarRequest(string CustomerId);

public record StockReportItemDto(int Id, string Barcode, string Type, string Size, string Color, decimal Price, int Quantity);

public record StockReportDto(IReadOnlyList<StockReportItemDto> Items);
