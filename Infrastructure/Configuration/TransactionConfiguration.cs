using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("addresses");

        builder.Property(a => a.Id).HasColumnName("id");

        builder.Property(a => a.AddressLine)
            .HasColumnName("addressline")
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(a => a.PostalCodeId)
            .HasColumnName("postalcode_id");
    }
}
