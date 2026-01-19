// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedLogs;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string DataFeedLogsRelativeUrl = "api/dataFeedLogs";

        public async ValueTask<DataFeedLog> PostDataFeedLogAsync(DataFeedLog dataFeedLog) =>
            await this.PostAsync(DataFeedLogsRelativeUrl, dataFeedLog);

        public async ValueTask<List<DataFeedLog>> GetAllDataFeedLogsAsync() =>
            await this.GetAsync<List<DataFeedLog>>(DataFeedLogsRelativeUrl);

        public async ValueTask<DataFeedLog> GetDataFeedLogByIdAsync(Guid dataFeedLogId) =>
            await this.GetAsync<DataFeedLog>($"{DataFeedLogsRelativeUrl}/{dataFeedLogId}");

        public async ValueTask<DataFeedLog> PutDataFeedLogAsync(DataFeedLog dataFeedLog) =>
            await this.PutAsync(DataFeedLogsRelativeUrl, dataFeedLog);

        public async ValueTask<DataFeedLog> DeleteDataFeedLogByIdAsync(Guid dataFeedLogId) =>
            await this.DeleteAsync<DataFeedLog>($"{DataFeedLogsRelativeUrl}/{dataFeedLogId}");
    }
}
