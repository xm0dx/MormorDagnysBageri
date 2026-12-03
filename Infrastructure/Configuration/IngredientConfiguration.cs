using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

// fluent api för ingredients
public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("ingredients");

        builder.Property(i => i.Id).HasColumnName("id");

        builder.Property(i => i.ItemNumber)
            .HasColumnName("itemnumber")
            .HasMaxLength(15)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(i => i.Name)
            .HasColumnName("ingredientname")
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(i => i.PricePerKg).HasColumnName("priceperkg");
        builder.Property(i => i.Stock).HasColumnName("stock");
        builder.Property(i => i.MinStock).HasColumnName("minstock");
        builder.Property(i => i.SupplierId).HasColumnName("supplier_id");

        builder.HasIndex(i => i.ItemNumber).IsUnique();

        // set null = tar man bort leverantören blir supplier_id null på råvaran
        builder.HasOne(i => i.Supplier)
            .WithMany(s => s.Ingredients)
            .HasForeignKey(i => i.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
