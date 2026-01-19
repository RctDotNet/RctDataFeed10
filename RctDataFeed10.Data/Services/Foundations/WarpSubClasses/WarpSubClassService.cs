// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.WarpSubClasses;
using RctDataFeed10.Data.Models.Foundations.WarpSubClasses.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.WarpSubClasses;

public partial class WarpSubClassService : IWarpSubClassService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public WarpSubClassService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<WarpSubClass> AddWarpSubClassAsync(WarpSubClass warpSubClass) =>
        TryCatch(async () =>
        {
            await ValidateWarpSubClassOnAddAsync(warpSubClass);
            return await this.apiBroker.PostWarpSubClassAsync(warpSubClass);

        });

    public ValueTask<WarpSubClass> GetWarpSubClassByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpSubClass? maybeWarpSubClass = await this.apiBroker
                .GetWarpSubClassByIdAsync(id);

            if (maybeWarpSubClass is null)
            {
                throw new NotFoundWarpSubClassException($"WarpSubClass with id {id} not found.");
            }

            await ValidateStorageWarpSubClassAsync(maybeWarpSubClass, id);

            return maybeWarpSubClass;
        });

    public ValueTask<IQueryable<WarpSubClass>> GetAllWarpSubClassesAsync() =>
        TryCatch(async () =>
        {
            List<WarpSubClass> warpSubClasses = await this.apiBroker.GetAllWarpSubClassesAsync();
            return warpSubClasses.AsQueryable();
        });

    public ValueTask<WarpSubClass> ModifyWarpSubClassAsync(WarpSubClass warpSubClass) =>
        TryCatch(async () =>
        {
            await ValidateWarpSubClassOnModifyAsync(warpSubClass);

            WarpSubClass maybeWarpSubClass =
                await this.apiBroker.GetWarpSubClassByIdAsync(warpSubClass.Id)
                ?? throw new NotFoundWarpSubClassException(
                    $"WarpSubClass with id {warpSubClass.Id} not found.");

            await ValidateStorageWarpSubClassAsync(maybeWarpSubClass, warpSubClass.Id);

            await ValidateAgainstStorageWarpSubClassOnModifyAsync(inputWarpSubClass: warpSubClass, storageWarpSubClass: maybeWarpSubClass);

            return await this.apiBroker.PutWarpSubClassAsync(warpSubClass);
        });

    public ValueTask<WarpSubClass> RemoveWarpSubClassByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpSubClass? maybeWarpSubClass = await this.apiBroker
                .GetWarpSubClassByIdAsync(id);

            if (maybeWarpSubClass is null)
            {
                throw new NotFoundWarpSubClassException($"WarpSubClass with id {id} not found.");
            }

            await ValidateStorageWarpSubClassAsync(maybeWarpSubClass, id);

            return await this.apiBroker
                .DeleteWarpSubClassByIdAsync(id);
        });
}

