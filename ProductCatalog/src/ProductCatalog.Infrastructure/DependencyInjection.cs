using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductCatalog.Application;
namespace ProductCatalog.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ProductDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("Products") ?? throw new InvalidOperationException("ConnectionStrings:Products manquante")));
        services.AddScoped<IProductRepository, EfProductRepository>();
        return services;
    }
}
