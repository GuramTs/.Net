using Domain.Entities;
using Services.Dtos;

namespace Services.Abstract;

public interface IInventoryService
{
    List<ProductDto> GetProducts();
    ProductDto? GetProduct(int id);
    ProductDto addProduct(ProductInputDto product);
    ProductDto UpdateProduct(int id ,ProductInputDto product); 
    bool DeleteProduct(int id);
    
    List<ProductDto> GetProductsAbovePrice(decimal price);

    List<ProductDto> SearchByName(string name);
    List<ProductDto> GetBySupplier(int supplierId);
}