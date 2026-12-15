using Microsoft.EntityFrameworkCore;
using ProductCatalog.Application;
using ProductCatalog.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicy = "DefaultCors";

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddScoped<ProductService>();
builder.Services.AddInfrastructure(builder.Configuration);
var app = builder.Build();

if (app.Environment.IsDevelopment()) 
{ 
    app.UseSwagger(); 
    app.UseSwaggerUI(); 
}

app.UseCors(CorsPolicy);
app.MapGet("/api/products", async (ProductService service, CancellationToken ct) =>
    Results.Ok(await service.GetAllAsync(ct)));
app.MapGet("/api/products/{id:int}", async (int id, ProductService service, CancellationToken ct) =>
    await service.GetAsync(id, ct) is { } product ? Results.Ok(product) : Results.NotFound());
app.MapPost("/api/products", async (ProductInput input, ProductService service, CancellationToken ct) =>
{
    try { var p = await service.CreateAsync(input, ct); return Results.Created($"/api/products/{p.Id}", p); }
    catch (ArgumentException ex) { return Results.BadRequest(new { error = ex.Message }); }
});
app.MapPut("/api/products/{id:int}", async (int id, ProductInput input, ProductService service, CancellationToken ct) =>
{
    try { return await service.UpdateAsync(id, input, ct) ? Results.NoContent() : Results.NotFound(); }
    catch (ArgumentException ex) { return Results.BadRequest(new { error = ex.Message }); }
});
app.MapDelete("/api/products/{id:int}", async (int id, ProductService service, CancellationToken ct) =>
    await service.DeleteAsync(id, ct) ? Results.NoContent() : Results.NotFound());
app.Run();
public partial class Program { }
