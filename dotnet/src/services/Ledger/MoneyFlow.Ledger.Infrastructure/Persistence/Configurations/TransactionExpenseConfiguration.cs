using Microsoft.EntityFrameworkCore;
using MoneyFlow.Ledger.Domain.Models;
using MoneyFlow.Ledger.Domain.ValueObjects.Accounts;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MoneyFlow.Ledger.Infrastructure.Persistence.Configurations
{
    internal sealed class TransactionExpenseConfiguration : IEntityTypeConfiguration<TransactionExpense>
    {
        public void Configure(EntityTypeBuilder<TransactionExpense> builder)
        {
            builder.Property(x => x.AccountId)
                .HasColumnName("account_id")
                .IsRequired(false)
                .HasConversion
                (
                    inDB => inDB.HasValue ? (Guid?)inDB.Value.Value : null, 
                    outDB => outDB == null ? null : AccountId.Create(outDB.Value)
                );

            builder.HasOne<Account>()
                .WithMany()
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}