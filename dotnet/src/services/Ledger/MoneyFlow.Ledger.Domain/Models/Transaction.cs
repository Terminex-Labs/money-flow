using Shared.Kernel.Primitives;
using Shared.Kernel.ValueObjects;
using MoneyFlow.Ledger.Domain.ValueObjects.Accounts;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;
using MoneyFlow.Ledger.Domain.ValueObjects.TransactionItems;

namespace MoneyFlow.Ledger.Domain.Models
{
    public sealed class Transaction : Aggregate<TransactionId>
    {
        public UserId UserId { get; private set; }
        public TypeTransactionId TypeTransactionId { get; private set; }
        public AccountId AccountId { get; private set; }
        public Amount Amount { get; private set; }
        public DateOnly CreateAt { get; private set; }

        private readonly List<TransactionItem> _transactionItems = [];
        public IReadOnlyCollection<TransactionItem> TransactionItems => _transactionItems.AsReadOnly();

        private Transaction() { }
        private Transaction(TypeTransactionId typeTransactionId, AccountId accountId, Amount amount, DateOnly createAt) : base(TransactionId.New)
        {
            TypeTransactionId = typeTransactionId;
            AccountId = accountId;
            Amount = amount;
            CreateAt = createAt;
        }

        public static Transaction Create(TypeTransactionId typeTransactionId, AccountId accountId, Amount amount, DateOnly createAt)
            => new (typeTransactionId, accountId, amount, createAt);

        public void AddTransaction(TransactionItemName name, Price price, Quantity quantity)
            => _transactionItems.Add(TransactionItem.Create(this.Id, name, price, quantity));
    }
}