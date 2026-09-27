using Terminex.Common.Guard;
using Terminex.Common.Results;
using Shared.Kernel.Exceptions;

namespace MoneyFlow.Ledger.Domain.ValueObjects.Transactions
{
    public readonly record struct TransactionId
    {
        public Guid Value { get; }

        private TransactionId(Guid value) => Value = value;

        public static TransactionId New => new (Guid.CreateVersion7());

        public static TransactionId Create(Guid value)
        {
            Guard.Against.That(value == Guid.Empty, () => new InvalidIdentifierException(Error.Empty($"Был передан пустой Guid в {nameof(TransactionId)}!")));

            return new TransactionId(value);
        }

        public override string ToString() => Value.ToString();
        public static implicit operator Guid(TransactionId value) => value.Value;
        public static implicit operator string(TransactionId value) => value.ToString();
    }
}