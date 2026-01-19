// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedLogs;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<DataFeedLog> PostDataFeedLogAsync(DataFeedLog dataFeedLog);
        ValueTask<List<DataFeedLog>> GetAllDataFeedLogsAsync();
        ValueTask<DataFeedLog> GetDataFeedLogByIdAsync(Guid dataFeedLogId);
        ValueTask<DataFeedLog> PutDataFeedLogAsync(DataFeedLog dataFeedLog);
        ValueTask<DataFeedLog> DeleteDataFeedLogByIdAsync(Guid dataFeedLogId);
    }
}
