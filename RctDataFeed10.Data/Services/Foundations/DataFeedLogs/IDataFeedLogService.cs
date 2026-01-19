// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedLogs;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedLogs;

public partial interface IDataFeedLogService
{
    ValueTask<DataFeedLog> AddDataFeedLogAsync(DataFeedLog dataFeedLog);
    ValueTask<DataFeedLog> GetDataFeedLogByIdAsync(Guid id);
    ValueTask<IQueryable<DataFeedLog>> GetAllDataFeedLogsAsync();
    ValueTask<DataFeedLog> ModifyDataFeedLogAsync(DataFeedLog dataFeedLog);
    ValueTask<DataFeedLog> RemoveDataFeedLogByIdAsync(Guid id);
}
