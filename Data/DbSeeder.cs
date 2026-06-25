using Domain.Entities;
 
namespace Data.Context;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Use the DbSet<Supplier> property (fixed typo and accessibility below)
        if (db.Suppliers.Any()) return;

        var acme   = new Supplier { name = "Acme",   address = "Tbilisi" };
        var globex = new Supplier { name = "Globex", address = "Batumi"  };
        // Use the strongly-typed DbSet property for clarity
        db.Suppliers.AddRange(acme, globex);

        db.Set<Product>().AddRange(
            new Product { name = "Keyboard", price = 80m,  stock = 10, supplier = acme   },
            new Product { name = "Mouse",    price = 40m,  stock = 25, supplier = acme   },
            new Product { name = "Monitor",  price = 300m, stock = 5,  supplier = globex }
        );

        db.SaveChanges();
    }
}