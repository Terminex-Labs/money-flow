using Shared.EntityFramework;
using MoneyFlow.Ledger.Domain.Models;
using MoneyFlow.Ledger.Infrastructure.Persistence.Contexts;
using MoneyFlow.Ledger.Application.Abstractions.Repositories.Transactions;

namespace MoneyFlow.Ledger.Infrastructure.Persistence.Repositories.Transactions
{
    internal sealed class TransactionRepository(LedgerContext context) : Repository<Transaction, LedgerContext>(context), ITransactionRepository
    {
        
    }
}