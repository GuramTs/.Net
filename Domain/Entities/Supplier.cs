namespace Domain.Entities;

public class Supplier
{
    public int Id { get; set; }
    public string name { get; set; }
    public string address { get; set; }
    public ICollection<Product> products { get; set; }
}