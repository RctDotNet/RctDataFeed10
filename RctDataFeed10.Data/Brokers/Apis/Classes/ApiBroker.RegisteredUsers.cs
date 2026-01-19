// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.RegisteredUsers;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string RegisteredUsersRelativeUrl = "api/registeredUsers";

        public async ValueTask<RegisteredUser> PostRegisteredUserAsync(RegisteredUser registeredUser) =>
            await this.PostAsync(RegisteredUsersRelativeUrl, registeredUser);

        public async ValueTask<List<RegisteredUser>> GetAllRegisteredUsersAsync() =>
            await this.GetAsync<List<RegisteredUser>>(RegisteredUsersRelativeUrl);

        public async ValueTask<RegisteredUser> GetRegisteredUserByIdAsync(Guid registeredUserId) =>
            await this.GetAsync<RegisteredUser>($"{RegisteredUsersRelativeUrl}/{registeredUserId}");

        public async ValueTask<RegisteredUser> PutRegisteredUserAsync(RegisteredUser registeredUser) =>
            await this.PutAsync(RegisteredUsersRelativeUrl, registeredUser);

        public async ValueTask<RegisteredUser> DeleteRegisteredUserByIdAsync(Guid registeredUserId) =>
            await this.DeleteAsync<RegisteredUser>($"{RegisteredUsersRelativeUrl}/{registeredUserId}");
    }
}
