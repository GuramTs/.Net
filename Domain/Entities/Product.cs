namespace Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string name { get; set; }
    public decimal price { get; set; }
    public int stock { get; set; }
    public int supplierid { get; set; }
    public Supplier supplier { get; set; }
}