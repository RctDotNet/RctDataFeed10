// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedAdmins;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string DataFeedAdminsRelativeUrl = "api/dataFeedAdmins";

        public async ValueTask<DataFeedAdmin> PostDataFeedAdminAsync(DataFeedAdmin dataFeedAdmin) =>
            await this.PostAsync(DataFeedAdminsRelativeUrl, dataFeedAdmin);

        public async ValueTask<List<DataFeedAdmin>> GetAllDataFeedAdminsAsync() =>
            await this.GetAsync<List<DataFeedAdmin>>(DataFeedAdminsRelativeUrl);

        public async ValueTask<DataFeedAdmin> GetDataFeedAdminByIdAsync(Guid dataFeedAdminId) =>
            await this.GetAsync<DataFeedAdmin>($"{DataFeedAdminsRelativeUrl}/{dataFeedAdminId}");

        public async ValueTask<DataFeedAdmin> PutDataFeedAdminAsync(DataFeedAdmin dataFeedAdmin) =>
            await this.PutAsync(DataFeedAdminsRelativeUrl, dataFeedAdmin);

        public async ValueTask<DataFeedAdmin> DeleteDataFeedAdminByIdAsync(Guid dataFeedAdminId) =>
            await this.DeleteAsync<DataFeedAdmin>($"{DataFeedAdminsRelativeUrl}/{dataFeedAdminId}");
    }
}
