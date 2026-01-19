// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Customers;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string CustomersRelativeUrl = "api/customers";

        public async ValueTask<Customer> PostCustomerAsync(Customer customer) =>
            await this.PostAsync(CustomersRelativeUrl, customer);

        public async ValueTask<List<Customer>> GetAllCustomersAsync() =>
            await this.GetAsync<List<Customer>>(CustomersRelativeUrl);

        public async ValueTask<Customer> GetCustomerByIdAsync(Guid customerId) =>
            await this.GetAsync<Customer>($"{CustomersRelativeUrl}/{customerId}");

        public async ValueTask<List<Customer>> GetCustomersByNameAsync(string name) =>
            await this.GetAsync<List<Customer>>(
                $"{CustomersRelativeUrl}?$filter=AccountNumber eq '{name}' or contains(RegisteredName, '{name}')");

        public async ValueTask<Customer> PutCustomerAsync(Customer customer) =>
            await this.PutAsync(CustomersRelativeUrl, customer);

        public async ValueTask<Customer> DeleteCustomerByIdAsync(Guid customerId) =>
            await this.DeleteAsync<Customer>($"{CustomersRelativeUrl}/{customerId}");
    }
}

