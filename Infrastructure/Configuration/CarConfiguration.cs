using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class CarConfiguration : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.ToTable("cars");

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder
            .Property(c => c.RegNumber)
            .HasColumnName("regnumber")
            .IsRequired()
            .HasMaxLength(15)
            .IsUnicode(false);

        builder.HasIndex(c => c.RegNumber).IsUnique();

        builder
            .Property(c => c.Year)
            .HasColumnName("year");

        builder.Property(c => c.Color)
            .HasColumnName("color")
            .HasMaxLength(20)
            .IsUnicode(false);

        builder
            .Property(c => c.SalesPrice)
            .HasColumnName("salesprice")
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
            .HasColumnName("wintertyres");

        builder
            .Property(c => c.ModelId)
            .HasColumnName("model_id");

        builder
            .Property(c => c.FuelTypeId)
            .HasColumnName("fueltype_id");
        
        builder
            .Property(c => c.CarTypeId)
            .HasColumnName("cartype_id");
        
        builder.ToTable(c => c.HasCheckConstraint(
            "CK_Car_Salesprice_NonNegative",
            "salesprice >= 0"));

    }
}
