using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

// fluent api för postalcodes, samma namn som i inlämning 1
public class PostalCodeConfiguration : IEntityTypeConfiguration<PostalCode>
{
    public void Configure(EntityTypeBuilder<PostalCode> builder)
    {
        builder.ToTable("postalcodes");

        builder.Property(p => p.Id).HasColumnName("id");

        // svenska postnummer är fem siffror
        builder.Property(p => p.Code)
            .HasColumnName("postalcode")
            .HasMaxLength(5)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(p => p.City)
            .HasColumnName("city")
            .HasMaxLength(40)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(p => p.Code).IsUnique();
    }
}
