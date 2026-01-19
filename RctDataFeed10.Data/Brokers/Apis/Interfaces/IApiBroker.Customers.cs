// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Customers;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<Customer> PostCustomerAsync(Customer customer);
        ValueTask<List<Customer>> GetAllCustomersAsync();
        ValueTask<Customer> GetCustomerByIdAsync(Guid customerId);
        ValueTask<List<Customer>> GetCustomersByNameAsync(string name);
        ValueTask<Customer> PutCustomerAsync(Customer customer);
        ValueTask<Customer> DeleteCustomerByIdAsync(Guid customerId);
    }
}
