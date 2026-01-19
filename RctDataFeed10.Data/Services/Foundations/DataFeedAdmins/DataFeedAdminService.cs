// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.DataFeedAdmins;
using RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedAdmins;

public partial class DataFeedAdminService : IDataFeedAdminService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public DataFeedAdminService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<DataFeedAdmin> AddDataFeedAdminAsync(DataFeedAdmin dataFeedAdmin) =>
        TryCatch(async () =>
        {
            await ValidateDataFeedAdminOnAddAsync(dataFeedAdmin);
            return await this.apiBroker.PostDataFeedAdminAsync(dataFeedAdmin);

        });

    public ValueTask<DataFeedAdmin> GetDataFeedAdminByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            DataFeedAdmin? maybeDataFeedAdmin = await this.apiBroker
                .GetDataFeedAdminByIdAsync(id);

            if (maybeDataFeedAdmin is null)
            {
                throw new NotFoundDataFeedAdminException($"DataFeedAdmin with id {id} not found.");
            }

            await ValidateStorageDataFeedAdminAsync(maybeDataFeedAdmin, id);

            return maybeDataFeedAdmin;
        });

    public ValueTask<IQueryable<DataFeedAdmin>> GetAllDataFeedAdminsAsync() =>
        TryCatch(async () =>
        {
            List<DataFeedAdmin> dataFeedAdmins = await this.apiBroker.GetAllDataFeedAdminsAsync();
            return dataFeedAdmins.AsQueryable();
        });

    public ValueTask<DataFeedAdmin> ModifyDataFeedAdminAsync(DataFeedAdmin dataFeedAdmin) =>
        TryCatch(async () =>
        {
            await ValidateDataFeedAdminOnModifyAsync(dataFeedAdmin);

            DataFeedAdmin? maybeDataFeedAdmin =
                await this.apiBroker.GetDataFeedAdminByIdAsync(dataFeedAdmin.Id);

            if (maybeDataFeedAdmin is null)
            {
                throw new NotFoundDataFeedAdminException($"DataFeedAdmin with id {dataFeedAdmin.Id} not found.");
            }

            await ValidateStorageDataFeedAdminAsync(maybeDataFeedAdmin, dataFeedAdmin.Id);
            await ValidateAgainstStorageDataFeedAdminOnModifyAsync(inputDataFeedAdmin: dataFeedAdmin, storageDataFeedAdmin: maybeDataFeedAdmin);

            return await this.apiBroker.PutDataFeedAdminAsync(dataFeedAdmin);
        });

    public ValueTask<DataFeedAdmin> RemoveDataFeedAdminByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            DataFeedAdmin? maybeDataFeedAdmin = await this.apiBroker
                .GetDataFeedAdminByIdAsync(id);

            if (maybeDataFeedAdmin is null)
            {
                throw new NotFoundDataFeedAdminException($"DataFeedAdmin with id {id} not found.");
            }

            await ValidateStorageDataFeedAdminAsync(maybeDataFeedAdmin, id);

            return await this.apiBroker
                .DeleteDataFeedAdminByIdAsync(id);
        });
}

