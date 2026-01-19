// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.CustomerBalances;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<CustomerBalance> PostCustomerBalanceAsync(CustomerBalance customerBalance);
        ValueTask<List<CustomerBalance>> GetAllCustomerBalancesAsync();
        ValueTask<CustomerBalance> GetCustomerBalanceByIdAsync(Guid customerBalanceId);
        ValueTask<CustomerBalance> PutCustomerBalanceAsync(CustomerBalance customerBalance);
        ValueTask<CustomerBalance> DeleteCustomerBalanceByIdAsync(Guid customerBalanceId);
    }
}
