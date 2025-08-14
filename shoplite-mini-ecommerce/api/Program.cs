
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDb>(o => o.UseSqlite("Data Source=shoplite.db"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(p => p.AddDefaultPolicy(x => x.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();
app.UseCors();

app.MapGet("/api/products", async (AppDb db) => await db.Products.AsNoTracking().ToListAsync());
app.MapPost("/api/products", async (AppDb db, Product p) => { db.Products.Add(p); await db.SaveChangesAsync(); return Results.Created($"/api/products/{p.Id}", p); });

app.Run();

public class AppDb : DbContext { public AppDb(DbContextOptions<AppDb> o) : base(o) {} public DbSet<Product> Products => Set<Product>(); }
public record Product(int Id, string Name, decimal Price);
