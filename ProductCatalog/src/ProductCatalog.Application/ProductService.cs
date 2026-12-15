using ProductCatalog.Domain;
namespace ProductCatalog.Application;

public record ProductInput(string Name, decimal Price, int Stock);
public record ProductDto(int Id, string Name, decimal Price, int Stock, int stock_price );


public sealed class ProductService(IProductRepository repository)
{
    private static ProductDto Map(Product p) => new(p.Id, p.Name, p.Price, p.Stock);


    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken ct) =>
        (await repository.GetAllAsync(ct)).Select(Map).ToList();
    
    
    public async Task<ProductDto?> GetAsync(int id, CancellationToken ct) =>
        (await repository.GetByIdAsync(id, ct)) is { } p ? Map(p) : null;
   
    
    public async Task<ProductDto> CreateAsync(ProductInput input, CancellationToken ct)
    {
        var product = new Product(input.Name, input.Price, input.Stock);
        await repository.AddAsync(product, ct);
        await repository.SaveChangesAsync(ct);
        return Map(product);
    }
   
    public async Task<bool> UpdateAsync(int id, ProductInput input, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(id, ct);
        if (product is null) return false;
        product.Update(input.Name, input.Price, input.Stock);
        await repository.SaveChangesAsync(ct);
        return true;
    }
    
    
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(id, ct);
        if (product is null) return false;
        await repository.DeleteAsync(product, ct);
        await repository.SaveChangesAsync(ct);
        return true;
    }
}
