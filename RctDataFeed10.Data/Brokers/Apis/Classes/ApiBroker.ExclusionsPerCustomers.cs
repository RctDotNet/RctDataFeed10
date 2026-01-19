// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ExclusionsPerCustomers;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string ExclusionsPerCustomersRelativeUrl = "api/exclusionsPerCustomers";

        public async ValueTask<ExclusionsPerCustomer> PostExclusionsPerCustomerAsync(ExclusionsPerCustomer exclusionsPerCustomer) =>
            await this.PostAsync(ExclusionsPerCustomersRelativeUrl, exclusionsPerCustomer);

        public async ValueTask<List<ExclusionsPerCustomer>> GetAllExclusionsPerCustomersAsync() =>
            await this.GetAsync<List<ExclusionsPerCustomer>>(ExclusionsPerCustomersRelativeUrl);

        public async ValueTask<ExclusionsPerCustomer> GetExclusionsPerCustomerByIdAsync(int exclusionsPerCustomerId) =>
            await this.GetAsync<ExclusionsPerCustomer>($"{ExclusionsPerCustomersRelativeUrl}/{exclusionsPerCustomerId}");

        public async ValueTask<ExclusionsPerCustomer> PutExclusionsPerCustomerAsync(ExclusionsPerCustomer exclusionsPerCustomer) =>
            await this.PutAsync(ExclusionsPerCustomersRelativeUrl, exclusionsPerCustomer);

        public async ValueTask<ExclusionsPerCustomer> DeleteExclusionsPerCustomerByIdAsync(int exclusionsPerCustomerId) =>
            await this.DeleteAsync<ExclusionsPerCustomer>($"{ExclusionsPerCustomersRelativeUrl}/{exclusionsPerCustomerId}");
    }
}
