using Terminex.Common.Guard;
using Terminex.Common.Results;
using Shared.Kernel.Exceptions;

namespace MoneyFlow.Ledger.Domain.ValueObjects.TransactionItems
{
    public readonly record struct TransactionItemId
    {
        public Guid Value { get; }

        private TransactionItemId(Guid value) => Value = value;

        public static TransactionItemId New => new (Guid.CreateVersion7());

        public static TransactionItemId Create(Guid value)
        {
            Guard.Against.That(value == Guid.Empty, () => new InvalidIdentifierException(Error.Empty($"Был передан пустой Guid в {nameof(TransactionItemId)}!")));

            return new TransactionItemId(value);
        }

        public override string ToString() => Value.ToString();
        public static implicit operator Guid(TransactionItemId value) => value.Value;
        public static implicit operator string(TransactionItemId value) => value.ToString();
    }
}