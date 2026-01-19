// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.Statuses;
using RctDataFeed10.Data.Models.Foundations.Statuses.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.Statuses;

public partial class StatusService : IStatusService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public StatusService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Status> AddStatusAsync(Status status) =>
        TryCatch(async () =>
        {
            await ValidateStatusOnAddAsync(status);
            return await this.apiBroker.PostStatusAsync(status);

        });

    public ValueTask<Status> GetStatusByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Status? maybeStatus = await this.apiBroker
                .GetStatusByIdAsync(id);

            if (maybeStatus is null)
            {
                throw new NotFoundStatusException($"Status with id {id} not found.");
            }

            await ValidateStorageStatusAsync(maybeStatus, id);

            return maybeStatus;
        });

    public ValueTask<IQueryable<Status>> GetAllStatusesAsync() =>
        TryCatch(async () =>
        {
            List<Status> statuses = await this.apiBroker.GetAllStatusesAsync();
            return statuses.AsQueryable();
        });

    public ValueTask<Status> ModifyStatusAsync(Status status) =>
        TryCatch(async () =>
        {
            await ValidateStatusOnModifyAsync(status);

            Status? maybeStatus =
                await this.apiBroker.GetStatusByIdAsync(status.Id);

            if (maybeStatus is null)
            {
                throw new NotFoundStatusException($"Status with id {status.Id} not found.");
            }

            await ValidateStorageStatusAsync(maybeStatus, status.Id);
            await ValidateAgainstStorageStatusOnModifyAsync(inputStatus: status, storageStatus: maybeStatus);

            return await this.apiBroker.PutStatusAsync(status);
        });

    public ValueTask<Status> RemoveStatusByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Status? maybeStatus = await this.apiBroker
                .GetStatusByIdAsync(id);

            if (maybeStatus is null)
            {
                throw new NotFoundStatusException($"Status with id {id} not found.");
            }

            await ValidateStorageStatusAsync(maybeStatus, id);

            return await this.apiBroker
                .DeleteStatusByIdAsync(id);
        });
}

