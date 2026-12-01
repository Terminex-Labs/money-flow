using Microsoft.Extensions.DependencyInjection;
using MoneyFlow.Ledger.Application.Abstractions.Repositories.Accounts;
using MoneyFlow.Ledger.Infrastructure.Persistence.Repositories.Accounts;
using MoneyFlow.Ledger.Application.Abstractions.Repositories.Transactions;
using MoneyFlow.Ledger.Infrastructure.Persistence.Repositories.Transactions;

namespace MoneyFlow.Ledger.Infrastructure.Extensions
{
    public static class RepositoryServiceCollectionExtension
    {
        public static IServiceCollection UseRepository(this IServiceCollection services)
        {
            services.AddScoped<IAccountReadOnlyRepository, AccountReadOnlyRepository>();
            services.AddScoped<IAccountRepository, AccountRepository>();

            services.AddScoped<ITransactionReadOnlyRepository, TransactionReadOnlyRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();

            return services;
        }
    }
}