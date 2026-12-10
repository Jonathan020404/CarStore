using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class CarTypeConfiguration : IEntityTypeConfiguration<CarType>
{
    public void Configure(EntityTypeBuilder<CarType> builder)
    {
         builder.ToTable("carType");
        builder.Property(ct => ct.Id)
            .HasColumnName("id");
        builder.Property(ct => ct.Name)
            .HasColumnName("carTypeName")
            .IsRequired()
            .HasMaxLength(10)
            .IsUnicode(false);
          builder
                    .HasMany(c => c.Cars)
                    .WithOne(a => a.CarType)
                    .HasForeignKey(f => f.CarTypeId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
    }
}
