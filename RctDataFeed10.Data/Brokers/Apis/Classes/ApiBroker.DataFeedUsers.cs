// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedUsers;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string DataFeedUsersRelativeUrl = "api/DataFeedUsers";

        public async ValueTask<DataFeedUser> PostDataFeedUserAsync(DataFeedUser dataFeedUser) =>
            await this.PostAsync(DataFeedUsersRelativeUrl, dataFeedUser);

        public async ValueTask<List<DataFeedUser>> GetAllDataFeedUsersAsync() =>
            await this.GetAsync<List<DataFeedUser>>(DataFeedUsersRelativeUrl);

        public async ValueTask<DataFeedUser> GetDataFeedUserByIdAsync(Guid dataFeedUserId) =>
            await this.GetAsync<DataFeedUser>($"{DataFeedUsersRelativeUrl}/{dataFeedUserId}");

        public async ValueTask<DataFeedUser> PutDataFeedUserAsync(DataFeedUser dataFeedUser) =>
            await this.PutAsync(DataFeedUsersRelativeUrl, dataFeedUser);

        public async ValueTask<DataFeedUser> DeleteDataFeedUserByIdAsync(Guid dataFeedUserId) =>
            await this.DeleteAsync<DataFeedUser>($"{DataFeedUsersRelativeUrl}/{dataFeedUserId}");
    }
}
