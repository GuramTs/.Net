namespace Services.Dtos;

public record SupplierDto(int Id, string Name, string Address);

public record ProductDto(int Id, string Name, decimal Price, int Stock, SupplierDto Supplier);

public record ProductInputDto(string Name, decimal Price, int Stock, int SupplierId);