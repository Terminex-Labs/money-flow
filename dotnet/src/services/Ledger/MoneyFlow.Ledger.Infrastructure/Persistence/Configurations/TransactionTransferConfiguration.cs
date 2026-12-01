using Microsoft.EntityFrameworkCore;
using MoneyFlow.Ledger.Domain.Models;
using MoneyFlow.Ledger.Domain.ValueObjects.Accounts;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MoneyFlow.Ledger.Infrastructure.Persistence.Configurations
{
    internal sealed class TransactionTransferConfiguration : IEntityTypeConfiguration<TransactionTransfer>
    {
        public void Configure(EntityTypeBuilder<TransactionTransfer> builder)
        {
            builder.Property(x => x.FromAccountId)
                .HasColumnName("from_account_id")
                .IsRequired(false)
                .HasConversion
                (
                    inDB => inDB.HasValue ? (Guid?)inDB.Value.Value : null, 
                    outDB => outDB == null ? null : AccountId.Create(outDB.Value)
                );
                    
            builder.Property(x => x.ToAccountId)
                .HasColumnName("to_account_id")
                .IsRequired(false)
                .HasConversion
                (
                    inDB => inDB.HasValue ? (Guid?)inDB.Value.Value : null, 
                    outDB => outDB == null ? null : AccountId.Create(outDB.Value)
                );

            builder.HasOne<Account>()
                .WithMany()
                .HasForeignKey(x => x.FromAccountId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne<Account>()
                .WithMany()
                .HasForeignKey(x => x.ToAccountId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}