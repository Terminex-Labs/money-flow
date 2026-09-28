using Microsoft.EntityFrameworkCore;
using MoneyFlow.Ledger.Domain.Models;
using MoneyFlow.Ledger.Domain.ValueObjects.Accounts;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MoneyFlow.Ledger.Infrastructure.Persistence.Configurations
{
    public sealed class TransactionIncomeConfiguration : IEntityTypeConfiguration<TransactionIncome>
    {
        public void Configure(EntityTypeBuilder<TransactionIncome> builder)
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