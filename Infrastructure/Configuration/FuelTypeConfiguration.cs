using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class FuelTypeConfiguration : IEntityTypeConfiguration<FuelType>
{
    public void Configure(EntityTypeBuilder<FuelType> builder)
    {
        builder.ToTable("fuelType");
        builder.Property(ft => ft.Id)
            .HasColumnName("id");
        builder.Property(ft => ft.Name)
            .HasColumnName("fuelTypeName")
            .IsRequired()
            .HasMaxLength(15)
            .IsUnicode(false);
        builder
                    .HasMany(c => c.Cars)
                    .WithOne(a => a.FuelType)
                    .HasForeignKey(f => f.FuelTypeId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
    }
}
