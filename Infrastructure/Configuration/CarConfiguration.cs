using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class CarConfiguration
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.ToTable("cars");
        builder.Property(c => c.Id)
            .HasColumnName("id");
        builder
        .Property(c => c.RegNumber)
        .HasColumnName("regNumber")
        .IsRequired()
            .HasMaxLength(15)
            .IsUnicode(false);
        builder.HasIndex(c => c.RegNumber).IsUnique();¨
         builder
            .Property(c => c.Year)
            .HasColumnName("year");
        builder.Property(c => c.Color)
        .HasColumnName("color")
        .HasMaxLength(10)
        .IsUnicode(false);
        builder
        .Property(c => c.SalesPrice)
        .HasColumnName("salesPrice")
        .HasPrecision(18, 2)
        .IsRequired();
        builder
        .Property(c => c.Mileage)
        .HasColumnName("mileage");
        builder
        .Property(c => c.Doors)
        .HasColumnName("doors");

        builder
        .Property(c => c.WinterTyres)
        .HasColumnName("winterTyres")
        .HasColumnType("bit");
        builder
      .Property(c => c.ModelId)
      .HasColumnName("modelId");

        builder
       .Property(c => c.FuelTypeId)
       .HasColumnName("fuelId");
        builder
        .Property(c => c.CarTypeId)
        .HasColumnName("carTypeId");
        builder.ToTable(c => c.HasCheckConstraint(
            "CK_Car_SalesPrice_NonNegative",
            "salesPrice >= 0"));
        builder
                   .HasMany(t => t.Transaction)
                   .WithOne(a => a.Car)
                   .HasForeignKey(f => f.CarId)//check this
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

    }
}
