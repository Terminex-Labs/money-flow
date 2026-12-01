using MoneyFlow.Ledger.Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using MoneyFlow.Ledger.Domain.Abstractions.Services;

namespace MoneyFlow.Ledger.Application.Extensions
{
    public static class DomainServiceCollectionExtensions
    {
        public static IServiceCollection UseDomainService(this IServiceCollection services)
        {
            services.AddScoped<ITransferAccountService, TransferAccountService>();

            return services;
        }
    }
}