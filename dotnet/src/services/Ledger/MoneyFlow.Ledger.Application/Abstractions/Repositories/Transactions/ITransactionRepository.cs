using Shared.Kernel.Abstractions;
using MoneyFlow.Ledger.Domain.Models;

namespace MoneyFlow.Ledger.Application.Abstractions.Repositories.Transactions
{
    public interface ITransactionRepository : IRepository<Transaction>
    {
        
    }
}