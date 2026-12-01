using Shared.Kernel.Errors;
using Terminex.Common.Guard;
using Terminex.Common.Results;
using Shared.Kernel.Exceptions;
using System.Text.RegularExpressions;

namespace MoneyFlow.Ledger.Domain.ValueObjects.Transactions
{
    public readonly record struct Comment
    {
        public string Value { get; }

        private readonly static string pattern = @"^[a-zA-Zа-яА-ЯёЁ ]+$";

        private Comment(string value) => Value = value;

        public static Comment Create(string value)
        {
            Guard.Against.That(string.IsNullOrWhiteSpace(value), () => new StringEmptyException(Error.Empty($"Был передан пустой string в {nameof(Comment)}!")));
            Guard.Against.That(!Regex.IsMatch(value, pattern), () => new IncorrectNameException(Error.New(AppErrors.IncorrectName, "Используйте только буквы русского или латинского алфавита!")));

            return new Comment(value);
        }

        public override string ToString() => Value;
        public static implicit operator string(Comment value) => value.Value;
    }
}