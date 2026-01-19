// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.CustomerBalances;

namespace RctDataFeed10.Data.Services.Foundations.CustomerBalances;

public partial interface ICustomerBalanceService
{
    ValueTask<CustomerBalance> AddCustomerBalanceAsync(CustomerBalance customerBalance);
    ValueTask<CustomerBalance> GetCustomerBalanceByIdAsync(Guid id);
    ValueTask<IQueryable<CustomerBalance>> GetAllCustomerBalancesAsync();
    ValueTask<CustomerBalance> ModifyCustomerBalanceAsync(CustomerBalance customerBalance);
    ValueTask<CustomerBalance> RemoveCustomerBalanceByIdAsync(Guid id);
}
