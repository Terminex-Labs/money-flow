using Shared.Kernel.Primitives;
using Shared.Kernel.ValueObjects;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;
using MoneyFlow.Ledger.Domain.ValueObjects.TransactionItems;

namespace MoneyFlow.Ledger.Domain.Models
{
    public abstract class Transaction : Aggregate<TransactionId>
    {
        public UserId UserId { get; private set; }
        public TypeTransactionId TypeTransactionId { get; private set; }
        public Amount Amount { get; private set; }
        public DateOnly CreateAt { get; private set; }
        public Comment? Comment { get; private set; }

        private readonly List<TransactionItem> _transactionItems = [];
        public IReadOnlyCollection<TransactionItem> TransactionItems => _transactionItems.AsReadOnly();

        protected Transaction() { }
        protected Transaction(UserId userId, TypeTransactionId typeTransactionId, Amount amount, DateOnly createAt, Comment? comment) : base(TransactionId.New)
        {
            UserId = userId;
            TypeTransactionId = typeTransactionId;
            Amount = amount;
            CreateAt = createAt;
            Comment = comment;
        }

        public void AddTransaction(TransactionItemName name, Quantity quantity, Price price, Total total)
            => _transactionItems.Add(TransactionItem.Create(this.Id, name, quantity, price, total));
    }
}