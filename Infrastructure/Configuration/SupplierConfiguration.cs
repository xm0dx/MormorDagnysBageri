using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

// fluent api för suppliers
public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");

        builder.Property(s => s.Id).HasColumnName("id");

        builder.Property(s => s.Name)
            .HasColumnName("suppliername")
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(s => s.ContactPerson)
            .HasColumnName("contactperson")
            .HasMaxLength(60)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(s => s.Phone)
            .HasColumnName("phone")
            .HasMaxLength(15)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(s => s.Email)
            .HasColumnName("email")
            .HasMaxLength(128)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(s => s.AddressLine)
            .HasColumnName("addressline")
            .HasMaxLength(60)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(s => s.PostalCodeId).HasColumnName("postalcode_id");

        // två leverantörer får inte ha samma namn eller e-post
        builder.HasIndex(s => s.Name).IsUnique();
        builder.HasIndex(s => s.Email).IsUnique();

        // ett postnummer har många leverantörer
        builder.HasOne(s => s.PostalCode)
            .WithMany(p => p.Suppliers)
            .HasForeignKey(s => s.PostalCodeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
