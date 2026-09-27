using Shared.Kernel.Errors;
using Terminex.Common.Guard;
using Terminex.Common.Results;
using Shared.Kernel.Primitives;
using Shared.Kernel.Exceptions;
using Shared.Kernel.ValueObjects;
using MoneyFlow.Ledger.Domain.Enums;
using MoneyFlow.Ledger.Domain.ValueObjects.Accounts;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;

namespace MoneyFlow.Ledger.Domain.Models
{
    public sealed class Account : Aggregate<AccountId>
    {
        public UserId UserId { get; private set; }
        public AccountName Name { get; private set; }
        public TypeAccountId TypeAccountId { get; private set; }
        public CurrencyId CurrencyId { get; private set; }
        public Money Balance { get; private set; }
        public bool IsActive { get; private set; }

        private Account() { }
        private Account(UserId userId, AccountName name, TypeAccountId typeAccountId, CurrencyId currencyId, Money balance, bool isActive) : base(AccountId.New)
        {
            UserId = userId;
            Name = name;
            TypeAccountId = typeAccountId;
            CurrencyId = currencyId;
            Balance = balance;
            IsActive = isActive;
        }

        public static Account Create(UserId userId, AccountName name, TypeAccountId typeAccountId, CurrencyId currencyId, Money balance, bool isActive)
            => new (userId, name, typeAccountId, currencyId, balance, isActive);

        public void UpdateName(AccountName name)
        {
            Guard.Against.That(!IsActive, () => new DomainException(Error.New(AppErrors.IncorrectOperation, "Невозможно обновить не активный счет!")));

            Name = name;
        }

        public void UpdateTypeAccountId(TypeAccountId typeAccountId)
        {
            Guard.Against.That(!IsActive, () => new DomainException(Error.New(AppErrors.IncorrectOperation, "Невозможно обновить не активный счет!")));

            TypeAccountId = typeAccountId;
        }

        public void UpdateCurrencyId(CurrencyId currencyId)
        {
            Guard.Against.That(!IsActive, () => new DomainException(Error.New(AppErrors.IncorrectOperation, "Невозможно обновить не активный счет!")));

            CurrencyId = currencyId;
        }

        /// <summary>
        /// Увеличить баланс
        /// </summary>
        /// <param name="amount"></param>
        public void IncreaseBalance(Amount amount)
        {
            Guard.Against.That(!IsActive, () => new DomainException(Error.New(AppErrors.IncorrectOperation, "Невозможно обновить не активный счет!")));

            decimal newBalance = Balance + amount.Value;

            Balance = Money.Create(newBalance);
        }

        /// <summary>
        /// 
        /// Уменьшить баланс
        /// </summary>
        /// <param name="amount"></param>
        public void ReduceBalance(Amount amount)
        {
            Guard.Against.That(!IsActive, () => new DomainException(Error.New(AppErrors.IncorrectOperation, "Невозможно обновить не активный счет!")));

            decimal newBalance = Balance - amount.Value;

            Guard.Against.That(newBalance < 0 && TypeAccountId != TypeAccountEnum.Credit.Value, () => new DomainException(Error.New(AppErrors.IncorrectOperation, "Невозможно произвести транзакцию при которой баланс становится меньше нуля!")));

            Balance = Money.Create(newBalance);
        }

        public void UpdateIsActive(bool isActive)
            => IsActive = isActive;

        public void Freeze() => IsActive = false;
        public void Unfreeze() => IsActive = true;
    }
}