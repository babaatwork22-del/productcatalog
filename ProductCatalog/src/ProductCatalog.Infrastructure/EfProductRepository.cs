using Microsoft.EntityFrameworkCore;
using ProductCatalog.Application;
using ProductCatalog.Domain;
namespace ProductCatalog.Infrastructure;
public sealed class EfProductRepository(ProductDbContext db) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct) =>
        await db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct);
    public Task<Product?> GetByIdAsync(int id, CancellationToken ct) => db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
    public async Task AddAsync(Product product, CancellationToken ct) => await db.Products.AddAsync(product, ct);
    public Task DeleteAsync(Product product, CancellationToken ct) { db.Products.Remove(product); return Task.CompletedTask; }
    public async Task SaveChangesAsync(CancellationToken ct) => await db.SaveChangesAsync(ct);
}
