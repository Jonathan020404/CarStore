using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class ModelConfiguration : IEntityTypeConfiguration<Model>
{
    public void Configure(EntityTypeBuilder<Model> builder)
    {
       builder.ToTable("model");
        builder.Property(m => m.Id)
            .HasColumnName("id");
        builder.Property(m => m.ModelName)
            .HasColumnName("modelName")
            .IsRequired()
            .HasMaxLength(30)
            .IsUnicode(false);
        builder
        .Property(m => m.ManufacturerId)
        .HasColumnName("manufacturerId");
        builder.HasIndex(m => m.ModelName).IsUnique();
        builder
                    .HasMany(c => c.Cars)
                    .WithOne(a => a.Model)
                    .HasForeignKey(f => f.ModelId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
    }
}
