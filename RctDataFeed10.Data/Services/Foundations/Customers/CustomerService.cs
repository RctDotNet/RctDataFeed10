// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.Customers;
using RctDataFeed10.Data.Models.Foundations.Customers.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.Customers;

public partial class CustomerService(
    IApiBroker apiBroker,
    IDateTimeBroker dateTimeBroker,
    ILoggingBroker loggingBroker) : ICustomerService
{
    private readonly IApiBroker apiBroker = apiBroker;
    private readonly IDateTimeBroker dateTimeBroker = dateTimeBroker;
    private readonly ILoggingBroker loggingBroker = loggingBroker;

    public ValueTask<Customer> AddCustomerAsync(Customer customer) =>
        TryCatch(async () =>
        {
            await ValidateCustomerOnAddAsync(customer);
            return await this.apiBroker.PostCustomerAsync(customer);

        });

    public ValueTask<Customer> GetCustomerByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Customer? maybeCustomer = await this.apiBroker
                .GetCustomerByIdAsync(id) ?? throw new NotFoundCustomerException(
                    message: $"Customer not found with Id: {id}");

            await ValidateStorageCustomerAsync(maybeCustomer, id);

            return maybeCustomer;
        });

    public ValueTask<List<Customer>> GetAllCustomersAsync() =>
        TryCatch(async () =>
        {
            List<Customer> customers = await this.apiBroker.GetAllCustomersAsync();

            return customers;
        });

    public ValueTask<Customer> ModifyCustomerAsync(Customer customer) =>
        TryCatch(async () =>
        {
            await ValidateCustomerOnModifyAsync(customer);

            Customer? maybeCustomer =
                await this.apiBroker
                    .GetCustomerByIdAsync(customer.Id) ??
                        throw new NotFoundCustomerException(
                        message: $"Customer not found with Id: {customer.Id}");

            await ValidateStorageCustomerAsync(maybeCustomer, customer.Id);

            await ValidateAgainstStorageCustomerOnModifyAsync(
                inputCustomer: customer,
                storageCustomer: maybeCustomer);

            return await this.apiBroker.PutCustomerAsync(customer);
        });

    public ValueTask<Customer> RemoveCustomerByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Customer? maybeCustomer = await this.apiBroker
                .GetCustomerByIdAsync(id) ??
                    throw new NotFoundCustomerException(
                    message: $"Customer not found with Id: {id}");

            await ValidateStorageCustomerAsync(maybeCustomer, id);

            return await this.apiBroker
                .DeleteCustomerByIdAsync(id);
        });

    public ValueTask<List<Customer>> GetCustomersByNameAsync(string name) =>
         TryCatch(async () => await this.apiBroker.GetCustomersByNameAsync(name));

}

