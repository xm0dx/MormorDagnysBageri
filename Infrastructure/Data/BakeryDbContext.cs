using Core.Entities;
using Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

// options (anslutningen) kommer in via konstruktorn från App.axaml.cs
public class BakeryDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<PostalCode> PostalCodes { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // fluent api, inställningarna ligger i Configuration-mappen
        modelBuilder.ApplyConfiguration(new PostalCodeConfiguration());
        modelBuilder.ApplyConfiguration(new SupplierConfiguration());
        modelBuilder.ApplyConfiguration(new IngredientConfiguration());
    }
}
