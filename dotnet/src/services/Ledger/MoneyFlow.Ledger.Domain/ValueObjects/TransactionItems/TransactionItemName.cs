using Shared.Kernel.Errors;
using Terminex.Common.Guard;
using Terminex.Common.Results;
using Shared.Kernel.Exceptions;
using System.Text.RegularExpressions;

namespace MoneyFlow.Ledger.Domain.ValueObjects.TransactionItems
{
    public readonly record struct TransactionItemName
    {
        public string Value { get; }

        private readonly static string pattern = @"^[a-zA-Zа-яА-ЯёЁ ]+$";

        private TransactionItemName(string value) => Value = value;

        public static TransactionItemName Create(string value)
        {
            Guard.Against.That(string.IsNullOrWhiteSpace(value), () => new StringEmptyException(Error.Empty($"Был передан пустой string в {nameof(TransactionItemName)}!")));
            Guard.Against.That(!Regex.IsMatch(value, pattern), () => new IncorrectNameException(Error.New(AppErrors.IncorrectName, "Используйте только буквы русского или латинского алфавита!")));

            return new TransactionItemName(value);
        }

        public override string ToString() => Value;
        public static implicit operator string(TransactionItemName value) => value.Value;
    }
}