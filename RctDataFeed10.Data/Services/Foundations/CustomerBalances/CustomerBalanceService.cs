// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.CustomerBalances;
using RctDataFeed10.Data.Models.Foundations.CustomerBalances.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.CustomerBalances;

public partial class CustomerBalanceService : ICustomerBalanceService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public CustomerBalanceService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<CustomerBalance> AddCustomerBalanceAsync(CustomerBalance customerBalance) =>
        TryCatch(async () =>
        {
            await ValidateCustomerBalanceOnAddAsync(customerBalance);
            return await this.apiBroker.PostCustomerBalanceAsync(customerBalance);

        });

    public ValueTask<CustomerBalance> GetCustomerBalanceByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CustomerBalance? maybeCustomerBalance = await this.apiBroker
                .GetCustomerBalanceByIdAsync(id) ??
                    throw new NotFoundCustomerBalanceException(
                        message: $"Customer Balance not found with Id: {id}");

            await ValidateStorageCustomerBalanceAsync(maybeCustomerBalance, id);

            return maybeCustomerBalance;
        });

    public ValueTask<IQueryable<CustomerBalance>> GetAllCustomerBalancesAsync() =>
        TryCatch(async () =>
        {
            List<CustomerBalance> customerBalances = await this.apiBroker.GetAllCustomerBalancesAsync();
            return customerBalances.AsQueryable();
        });

    public ValueTask<CustomerBalance> ModifyCustomerBalanceAsync(CustomerBalance customerBalance) =>
        TryCatch(async () =>
        {
            await ValidateCustomerBalanceOnModifyAsync(customerBalance);

            CustomerBalance? maybeCustomerBalance =
                await this.apiBroker.GetCustomerBalanceByIdAsync(customerBalance.Id) ?? throw new NotFoundCustomerBalanceException(
                    message: $"Customer Balance not found with Id: {customerBalance.Id}");

            await ValidateStorageCustomerBalanceAsync(maybeCustomerBalance, customerBalance.Id);

            await ValidateAgainstStorageCustomerBalanceOnModifyAsync(
                inputCustomerBalance: customerBalance,
                storageCustomerBalance: maybeCustomerBalance);

            return await this.apiBroker.PutCustomerBalanceAsync(customerBalance);
        });

    public ValueTask<CustomerBalance> RemoveCustomerBalanceByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CustomerBalance? maybeCustomerBalance = await this.apiBroker
                .GetCustomerBalanceByIdAsync(id) ??
                    throw new NotFoundCustomerBalanceException(
                        message: $"Customer Balance not found with Id: {id}");

            await ValidateStorageCustomerBalanceAsync(maybeCustomerBalance, id);

            return await this.apiBroker
                .DeleteCustomerBalanceByIdAsync(id);
        });
}

