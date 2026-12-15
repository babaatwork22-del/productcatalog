namespace ProductCatalog.Domain;

public sealed class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; } = "";
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    private Product() { } // EF Core
    public Product(string name, decimal price, int stock)
    {
        Update(name, price, stock);
    }
    public void Update(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Le nom est obligatoire.", nameof(name));
        if (price <= 0) throw new ArgumentOutOfRangeException(nameof(price), "Le prix doit être positif.");
        if (stock < 0) throw new ArgumentOutOfRangeException(nameof(stock), "Le stock ne peut pas être négatif.");
        Name = name.Trim(); Price = price; Stock = stock;
    }
}
