// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.DataFeedUsers;
using RctDataFeed10.Data.Models.Foundations.DataFeedUsers.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedUsers;

public partial class DataFeedUserService : IDataFeedUserService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public DataFeedUserService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<DataFeedUser> AddDataFeedUserAsync(DataFeedUser dataFeedUser) =>
        TryCatch(async () =>
        {
            await ValidateDataFeedUserOnAddAsync(dataFeedUser);
            return await this.apiBroker.PostDataFeedUserAsync(dataFeedUser);

        });

    public ValueTask<DataFeedUser> GetDataFeedUserByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            DataFeedUser? maybeDataFeedUser = await this.apiBroker
                .GetDataFeedUserByIdAsync(id);

            if (maybeDataFeedUser is null)
            {
                throw new NotFoundDataFeedUserException($"DataFeedUser with id {id} not found.");
            }

            await ValidateStorageDataFeedUserAsync(maybeDataFeedUser, id);

            return maybeDataFeedUser;
        });

    public ValueTask<IQueryable<DataFeedUser>> GetAllDataFeedUsersAsync() =>
        TryCatch(async () =>
        {
            List<DataFeedUser> dataFeedUsers = await this.apiBroker.GetAllDataFeedUsersAsync();
            return dataFeedUsers.AsQueryable();
        });

    public ValueTask<DataFeedUser> ModifyDataFeedUserAsync(DataFeedUser dataFeedUser) =>
        TryCatch(async () =>
        {
            await ValidateDataFeedUserOnModifyAsync(dataFeedUser);

            DataFeedUser? maybeDataFeedUser =
                await this.apiBroker.GetDataFeedUserByIdAsync(dataFeedUser.Id);

            if (maybeDataFeedUser is null)
            {
                throw new NotFoundDataFeedUserException($"DataFeedUser with id {dataFeedUser.Id} not found.");
            }

            await ValidateStorageDataFeedUserAsync(maybeDataFeedUser, dataFeedUser.Id);

            await ValidateAgainstStorageDataFeedUserOnModifyAsync(
                inputDataFeedUser: dataFeedUser,
                storageDataFeedUser: maybeDataFeedUser);

            return await this.apiBroker.PutDataFeedUserAsync(dataFeedUser);
        });

    public ValueTask<DataFeedUser> RemoveDataFeedUserByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            DataFeedUser? maybeDataFeedUser = await this.apiBroker
                .GetDataFeedUserByIdAsync(id);

            if (maybeDataFeedUser is null)
            {
                throw new NotFoundDataFeedUserException($"DataFeedUser with id {id} not found.");
            }

            await ValidateStorageDataFeedUserAsync(maybeDataFeedUser, id);

            return await this.apiBroker
                .DeleteDataFeedUserByIdAsync(id);
        });
}

