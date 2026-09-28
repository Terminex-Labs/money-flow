using Shared.Kernel.ValueObjects;
using Microsoft.EntityFrameworkCore;
using MoneyFlow.Ledger.Domain.Enums;
using MoneyFlow.Ledger.Domain.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;

namespace MoneyFlow.Ledger.Infrastructure.Persistence.Configurations
{
    internal sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("transactions");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedNever()
                .HasConversion(inDB => inDB.Value, outDB => TransactionId.Create(outDB));

            builder.Property(x => x.UserId)
                .HasColumnName("user_id")
                .HasConversion(inDB => inDB.Value, outDB => UserId.Create(outDB));

            builder.Property(x => x.TypeTransactionId)
                .HasColumnName("type_transaction_id")
                .HasConversion(inDB => inDB.Value, outDB => TypeTransactionId.Create(outDB));

            builder.HasDiscriminator<Guid>("transaction_type")
                .HasValue<TransactionIncome>(TypeTransactionEnum.Income.Value)
                .HasValue<TransactionExpense>(TypeTransactionEnum.Expense.Value)
                .HasValue<TransactionTransfer>(TypeTransactionEnum.Transfer.Value);

            builder.Property(x => x.Amount)
                .HasColumnName("amount")
                .HasConversion(inDB => inDB.Value, outDB => Amount.Create(outDB));

            builder.Property(x => x.CreateAt)
                .HasColumnName("create_at");

            builder.Property(x => x.Comment)
                .HasColumnName("comment")
                .IsRequired(false)
                .HasConversion
                (
                    inDB => inDB.HasValue ? inDB.Value.Value : null, 
                    outDB => string.IsNullOrWhiteSpace(outDB) ? null : Comment.Create(outDB)
                );

            builder.HasMany(transaction => transaction.TransactionItems)
                .WithOne()
                .HasForeignKey(transactionItem => transactionItem.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(transaction => transaction.TransactionItems).HasField("_transactionItems").UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}