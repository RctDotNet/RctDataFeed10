// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Customers;

namespace RctDataFeed10.Data.Services.Foundations.Customers;

public partial interface ICustomerService
{
    ValueTask<Customer> AddCustomerAsync(Customer customer);
    ValueTask<Customer> GetCustomerByIdAsync(Guid id);
    ValueTask<List<Customer>> GetAllCustomersAsync();
    ValueTask<Customer> ModifyCustomerAsync(Customer customer);
    ValueTask<Customer> RemoveCustomerByIdAsync(Guid id);
    ValueTask<List<Customer>> GetCustomersByNameAsync(string name);
}
