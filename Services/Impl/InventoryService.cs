using Domain.Entities;
using Data.Context;
using Microsoft.EntityFrameworkCore;
using Services.Abstract;
using Services.Dtos;

namespace Services.Impl;

public class InventoryService :IInventoryService
{
    private readonly AppDbContext _db;
    public InventoryService(AppDbContext dbContext)
    {
        _db = dbContext;
    }
    
    public List<ProductDto> GetProducts()
    {
        return _db.Set<Product>()
            .Include(p=>p.supplier)
            .Select(p=>new ProductDto(p.Id, p.name, p.price, p.stock, 
                new SupplierDto(p.supplier.Id, p.supplier.name, p.supplier.address)))
            .ToList();
    }

    public ProductDto? GetProduct(int id)
    {
        return _db.Set<Product>().Include(p => p.supplier).Where(p => p.Id == id).Select(p => new ProductDto(p.Id,
            p.name, p.price, p.stock,
            new SupplierDto(p.supplier.Id, p.supplier.name, p.supplier.address)))
            .FirstOrDefault();
    }

    public ProductDto addProduct(ProductInputDto product)
    {
        var product1 = new Product
        {
            name = product.Name,
            price = product.Price,
            stock = product.Stock,
            supplierid = product.SupplierId
        };
        _db.Set<Product>().Add(product1);
        _db.SaveChanges();
        
        return GetProduct(product1.Id) ?? throw new InvalidOperationException("Failed to retrieve created product");
    }

    public ProductDto UpdateProduct(int id, ProductInputDto product)
    {
        var product1 = _db.Set<Product>().Where(p => p.Id == id).FirstOrDefault();
        if (product1 != null)
        {
        product1.name = product.Name;}
            product1.price = product.Price;
            product1.stock = product.Stock;
            product1.supplierid = product.SupplierId;
            _db.SaveChanges();
            return GetProduct(id);
        }


    public bool DeleteProduct(int id)
    { 
        var product=_db.Set<Product>().Where(p=>p.Id==id).FirstOrDefault();
        
        if (product == null)
        {
            return false;
        }
        _db.Remove(product);
        _db.SaveChanges();
        return true;
    }

    public List<ProductDto> GetProductsAbovePrice(decimal price)
    {
        return _db.Set<Product>().Include(p=>p.supplier).
            Where(p=>p.price>price).
            Select(p=>new ProductDto(p.Id, p.name, p.price, p.stock, 
                new SupplierDto(p.supplier.Id, p.supplier.name, p.supplier.address))).
            ToList();
    }

    public List<ProductDto> SearchByName(string name)
    {
        return _db.Set<Product>().Include(p=>p.supplier).
            Where(p=>p.name.Equals(name)).
            Select(p=>new ProductDto(p.Id, p.name, p.price, p.stock,new SupplierDto(p.supplier.Id, p.supplier.name, p.supplier.address))).
            ToList();
    }

    public List<ProductDto> GetBySupplier(int supplierId)
    {
        return _db.Set<Product>().Include(p=>p.supplier).
            Where(p=>p.supplierid==supplierId).
            Select(p=>new ProductDto(p.Id, p.name, p.price, p.stock,new SupplierDto(p.supplier.Id, p.supplier.name, p.supplier.address))).
            ToList();
    }
}