using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");

        builder
            .Property(c => c.CustomerId)
            .HasColumnName("customer_id");

        builder
            .Property(c => c.CarId)
            .HasColumnName("car_id");

        builder
            .Property(c => c.Date)
            .HasColumnName("transactiondate")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder
            .Property(c => c.TransactionTypeId)
            .HasColumnName("transactiontype_id");

        builder.HasOne(t => t.TransactionType)
            .WithMany(a => a.Transactions)
            .HasForeignKey(f => f.TransactionTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .Property(c => c.Price)
            .HasColumnName("price")
            .HasPrecision(18, 2);
    
        builder.ToTable(c => c.HasCheckConstraint(
            "CK_Transaction_Price_NonNegative",
            "price >= 0"));

        builder.HasKey(c => new { c.CustomerId, c.CarId });
        builder.HasOne(c => c.Customer)
                .WithMany(o => o.Transactions)
                .HasForeignKey(f => f.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(c => c.Car)
                .WithMany(o => o.Transactions)
                .HasForeignKey(f => f.CarId)
                .OnDelete(DeleteBehavior.Restrict);
    }
}
