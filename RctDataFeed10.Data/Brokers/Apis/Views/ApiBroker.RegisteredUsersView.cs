// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Views;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string Url = "api/RegisteredUserView";

        public async ValueTask<List<RegisteredUserView>> GetAllRegisteredUsersViewAsync() =>
            await this.GetAsync<List<RegisteredUserView>>(Url);

        public async ValueTask<RegisteredUserView> GetRegisteredUserViewByIdAsync(Guid registeredUserId) =>
            await this.GetAsync<RegisteredUserView>($"{Url}/{registeredUserId}");

        public async ValueTask<RegisteredUserView> GetRegisteredUserViewByAccountNumberAsync(string accountNumber) =>
            await this.GetAsync<RegisteredUserView>($"{Url}/{accountNumber}");
    }
}
