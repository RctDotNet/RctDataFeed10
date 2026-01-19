// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ExclusionsPerCustomers;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<ExclusionsPerCustomer> PostExclusionsPerCustomerAsync(ExclusionsPerCustomer exclusionsPerExclusionsPerCustomer);
        ValueTask<List<ExclusionsPerCustomer>> GetAllExclusionsPerCustomersAsync();
        ValueTask<ExclusionsPerCustomer> GetExclusionsPerCustomerByIdAsync(int exclusionsPerExclusionsPerCustomerId);
        ValueTask<ExclusionsPerCustomer> PutExclusionsPerCustomerAsync(ExclusionsPerCustomer exclusionsPerExclusionsPerCustomer);
        ValueTask<ExclusionsPerCustomer> DeleteExclusionsPerCustomerByIdAsync(int exclusionsPerExclusionsPerCustomerId);
    }
}
