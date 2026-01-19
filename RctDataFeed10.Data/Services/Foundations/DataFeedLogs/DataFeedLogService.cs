// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.DataFeedLogs;
using RctDataFeed10.Data.Models.Foundations.DataFeedLogs.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedLogs;

public partial class DataFeedLogService : IDataFeedLogService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public DataFeedLogService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<DataFeedLog> AddDataFeedLogAsync(DataFeedLog dataFeedLog) =>
        TryCatch(async () =>
        {
            await ValidateDataFeedLogOnAddAsync(dataFeedLog);
            return await this.apiBroker.PostDataFeedLogAsync(dataFeedLog);

        });

    public ValueTask<DataFeedLog> GetDataFeedLogByIdAsync(Guid id)
    {
        return TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            DataFeedLog? maybeDataFeedLog = await this.apiBroker
                .GetDataFeedLogByIdAsync(id);

            if (maybeDataFeedLog is null)
            {
                throw new NotFoundDataFeedLogException($"DataFeedLog with id {id} not found.");
            }

            await ValidateStorageDataFeedLogAsync(maybeDataFeedLog, id);

            return maybeDataFeedLog;
        });
    }

    public ValueTask<IQueryable<DataFeedLog>> GetAllDataFeedLogsAsync() =>
        TryCatch(async () =>
        {
            List<DataFeedLog> dataFeedLogs = await this.apiBroker.GetAllDataFeedLogsAsync();
            return dataFeedLogs.AsQueryable();
        });

    public ValueTask<DataFeedLog> ModifyDataFeedLogAsync(DataFeedLog dataFeedLog) =>
        TryCatch(async () =>
        {
            await ValidateDataFeedLogOnModifyAsync(dataFeedLog);

            DataFeedLog? maybeDataFeedLog =
                await this.apiBroker.GetDataFeedLogByIdAsync(dataFeedLog.Id);

            if (maybeDataFeedLog is null)
            {
                throw new NotFoundDataFeedLogException($"DataFeedLog with id {dataFeedLog.Id} not found.");
            }

            await ValidateStorageDataFeedLogAsync(maybeDataFeedLog, dataFeedLog.Id);

            await ValidateAgainstStorageDataFeedLogOnModifyAsync(
                inputDataFeedLog: dataFeedLog,
                storageDataFeedLog: maybeDataFeedLog);

            return await this.apiBroker.PutDataFeedLogAsync(dataFeedLog);
        });

    public ValueTask<DataFeedLog> RemoveDataFeedLogByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            DataFeedLog? maybeDataFeedLog = await this.apiBroker
                .GetDataFeedLogByIdAsync(id);

            if (maybeDataFeedLog is null)
            {
                throw new NotFoundDataFeedLogException($"DataFeedLog with id {id} not found.");
            }

            await ValidateStorageDataFeedLogAsync(maybeDataFeedLog, id);

            return await this.apiBroker
                .DeleteDataFeedLogByIdAsync(id);
        });
}

