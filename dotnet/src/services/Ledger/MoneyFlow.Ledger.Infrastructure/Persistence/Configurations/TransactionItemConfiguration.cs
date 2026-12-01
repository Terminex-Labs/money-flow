using Microsoft.EntityFrameworkCore;
using MoneyFlow.Ledger.Domain.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;
using MoneyFlow.Ledger.Domain.ValueObjects.TransactionItems;

namespace MoneyFlow.Ledger.Infrastructure.Persistence.Configurations
{
    internal sealed class TransactionItemConfiguration : IEntityTypeConfiguration<TransactionItem>
    {
        public void Configure(EntityTypeBuilder<TransactionItem> builder)
        {
            builder.ToTable("transaction_items");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedNever()
                .HasConversion(inDB => inDB.Value, outDB => TransactionItemId.Create(outDB));

            builder.Property(x => x.TransactionId)
                .HasColumnName("transaction_id")
                .HasConversion(inDB => inDB.Value, outDB => TransactionId.Create(outDB));

            builder.Property(x => x.Name)
                .HasColumnName("name")
                .HasConversion(inDB => inDB.Value, outDB => TransactionItemName.Create(outDB));

            builder.Property(x => x.Quantity)
                .HasColumnName("quantity")
                .HasConversion(inDB => inDB.Value, outDB => Quantity.Create(outDB));

            builder.Property(x => x.Price)
                .HasColumnName("price")
                .HasConversion(inDB => inDB.Value, outDB => Price.Create(outDB));

            builder.Property(x => x.Total)
                .HasColumnName("total")
                .HasConversion(inDB => inDB.Value, outDB => Total.Create(outDB));
        }
    }
}