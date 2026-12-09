using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class ManufacturerConfiguration : IEntityTypeConfiguration<Manufacturer>
{
    public void Configure(EntityTypeBuilder<Manufacturer> builder)
    {
        builder.ToTable("manufacturer");
        builder.Property(mf => mf.Id)
            .HasColumnName("id");
        builder.Property(mf => mf.ManufacturerName)
            .HasColumnName("manufacturerName")
            .IsRequired()
            .HasMaxLength(30)
            .IsUnicode(false);
        builder.HasIndex(mf => mf.ManufacturerName).IsUnique();
        builder
                    .HasMany(m => m.Models)
                    .WithOne(a => a.Manufacturer)
                    .HasForeignKey(f => f.ManufacturerId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
    }
}
