// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.CustomerBalances;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string CustomerBalancesRelativeUrl = "api/customerBalances";

        public async ValueTask<CustomerBalance> PostCustomerBalanceAsync(CustomerBalance customerBalance) =>
            await this.PostAsync(CustomerBalancesRelativeUrl, customerBalance);

        public async ValueTask<List<CustomerBalance>> GetAllCustomerBalancesAsync() =>
            await this.GetAsync<List<CustomerBalance>>(CustomerBalancesRelativeUrl);

        public async ValueTask<CustomerBalance> GetCustomerBalanceByIdAsync(Guid customerBalanceId) =>
            await this.GetAsync<CustomerBalance>($"{CustomerBalancesRelativeUrl}/{customerBalanceId}");

        public async ValueTask<CustomerBalance> PutCustomerBalanceAsync(CustomerBalance customerBalance) =>
            await this.PutAsync(CustomerBalancesRelativeUrl, customerBalance);

        public async ValueTask<CustomerBalance> DeleteCustomerBalanceByIdAsync(Guid customerBalanceId) =>
            await this.DeleteAsync<CustomerBalance>($"{CustomerBalancesRelativeUrl}/{customerBalanceId}");
    }
}
