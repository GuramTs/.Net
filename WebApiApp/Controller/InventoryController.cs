using Microsoft.AspNetCore.Mvc;
using Services.Abstract;
using Services.Dtos;

namespace WebApiApp.Controller;

[ApiController]
[Route("[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }
    
    [HttpGet]
    public IActionResult GetProducts()
    {
        var products = _inventoryService.GetProducts();
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public IActionResult getProductById(int id)
    {
        return Ok(_inventoryService.GetProduct(id));
    }

    [HttpPost]
    public IActionResult AddProduct(ProductInputDto product)
    {
        var product1=_inventoryService.addProduct(product);
        return CreatedAtAction(nameof(getProductById), new { id = product1.Id }, product1);
    }

    [HttpPut ("{id:int}")]
    public IActionResult UpdateProduct(ProductInputDto product, int id)
    {
        var updated = _inventoryService.UpdateProduct(id, product);
        if (updated == null) return NotFound();
        return Ok(updated);
        
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteProduct(int id)
    {
        bool deleted = _inventoryService.DeleteProduct(id);
        return deleted ? NoContent() : NotFound();
    }
    
    [HttpGet("above-price/{price:decimal}")]
    public IActionResult AbovePrice(decimal price)
    {
        return Ok(_inventoryService.GetProductsAbovePrice(price));
    }

    // GET /api/inventory/search?name=mouse
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string name)
    {
        return Ok(_inventoryService.SearchByName(name ?? string.Empty));
    }

    // GET /api/inventory/by-supplier/1
    [HttpGet("by-supplier/{id:int}")]
    public IActionResult BySupplier(int id)
    {
        return Ok(_inventoryService.GetBySupplier(id));
    }
}