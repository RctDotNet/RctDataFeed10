// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ExclusionsPerCustomers;

namespace RctDataFeed10.Data.Services.Foundations.ExclusionsPerCustomers;

public partial interface IExclusionsPerCustomerService
{
    ValueTask<ExclusionsPerCustomer> AddExclusionsPerCustomerAsync(ExclusionsPerCustomer exclusionsPerCustomer);
    ValueTask<ExclusionsPerCustomer> GetExclusionsPerCustomerByIdAsync(int id);
    ValueTask<IQueryable<ExclusionsPerCustomer>> GetAllExclusionsPerCustomersAsync();
    ValueTask<ExclusionsPerCustomer> ModifyExclusionsPerCustomerAsync(ExclusionsPerCustomer exclusionsPerCustomer);
    ValueTask<ExclusionsPerCustomer> RemoveExclusionsPerCustomerByIdAsync(int id);
}
