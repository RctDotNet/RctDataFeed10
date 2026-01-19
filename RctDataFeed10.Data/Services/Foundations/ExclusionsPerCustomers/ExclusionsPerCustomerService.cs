// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.ExclusionsPerCustomers;
using RctDataFeed10.Data.Models.Foundations.ExclusionsPerCustomers.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.ExclusionsPerCustomers;

public partial class ExclusionsPerCustomerService : IExclusionsPerCustomerService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ExclusionsPerCustomerService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<ExclusionsPerCustomer> AddExclusionsPerCustomerAsync(ExclusionsPerCustomer exclusionsPerCustomer) =>
        TryCatch(async () =>
        {
            await ValidateExclusionsPerCustomerOnAddAsync(exclusionsPerCustomer);
            return await this.apiBroker.PostExclusionsPerCustomerAsync(exclusionsPerCustomer);

        });

    public ValueTask<ExclusionsPerCustomer> GetExclusionsPerCustomerByIdAsync(int id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ExclusionsPerCustomer maybeExclusionsPerCustomer = await this.apiBroker
                .GetExclusionsPerCustomerByIdAsync(id) ?? throw new NotFoundExclusionsPerCustomerException(
                    $"ExclusionsPerCustomer with id {id} not found.");

            await ValidateStorageExclusionsPerCustomerAsync(maybeExclusionsPerCustomer, id);

            return maybeExclusionsPerCustomer;
        });

    public ValueTask<IQueryable<ExclusionsPerCustomer>> GetAllExclusionsPerCustomersAsync() =>
        TryCatch(async () =>
        {
            List<ExclusionsPerCustomer> exclusionsPerCustomers = await this.apiBroker.GetAllExclusionsPerCustomersAsync();
            return exclusionsPerCustomers.AsQueryable();
        });

    public ValueTask<ExclusionsPerCustomer> ModifyExclusionsPerCustomerAsync(ExclusionsPerCustomer exclusionsPerCustomer) =>
       TryCatch(async () =>
       {
           await ValidateExclusionsPerCustomerOnModifyAsync(exclusionsPerCustomer);

           ExclusionsPerCustomer maybeExclusionsPerCustomer =
               await this.apiBroker.GetExclusionsPerCustomerByIdAsync(exclusionsPerCustomer.Id) ??
                    throw new NotFoundExclusionsPerCustomerException(
                        $"ExclusionsPerCustomer with id {exclusionsPerCustomer.Id} not found.");

           await ValidateStorageExclusionsPerCustomerAsync(maybeExclusionsPerCustomer, exclusionsPerCustomer.Id);
           await ValidateAgainstStorageExclusionsPerCustomerOnModifyAsync(inputExclusionsPerCustomer: exclusionsPerCustomer, storageExclusionsPerCustomer: maybeExclusionsPerCustomer);

           return await this.apiBroker.PutExclusionsPerCustomerAsync(exclusionsPerCustomer);
       });

    public ValueTask<ExclusionsPerCustomer> RemoveExclusionsPerCustomerByIdAsync(int id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ExclusionsPerCustomer maybeExclusionsPerCustomer = await this.apiBroker
                .GetExclusionsPerCustomerByIdAsync(id) ??
                    throw new NotFoundExclusionsPerCustomerException(
                        $"ExclusionsPerCustomer with id {id} not found.");

            await ValidateStorageExclusionsPerCustomerAsync(maybeExclusionsPerCustomer, id);

            return await this.apiBroker
                .DeleteExclusionsPerCustomerByIdAsync(id);
        });
}

