// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.WarpCategories;
using RctDataFeed10.Data.Models.Foundations.WarpCategories.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.WarpCategories;

public partial class WarpCategoryService : IWarpCategoryService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public WarpCategoryService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<WarpCategory> AddWarpCategoryAsync(WarpCategory warpCategory) =>
        TryCatch(async () =>
        {
            await ValidateWarpCategoryOnAddAsync(warpCategory);
            return await this.apiBroker.PostWarpCategoryAsync(warpCategory);

        });

    public ValueTask<WarpCategory> GetWarpCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpCategory? maybeWarpCategory = await this.apiBroker
                .GetWarpCategoryByIdAsync(id);

            if (maybeWarpCategory is null)
            {
                throw new NotFoundWarpCategoryException(
                    $"WarpCategory with id {id} not found.");
            }

            await ValidateStorageWarpCategoryAsync(maybeWarpCategory, id);

            return maybeWarpCategory;
        });

    public ValueTask<IQueryable<WarpCategory>> GetAllWarpCategoriesAsync() =>
        TryCatch(async () =>
        {
            List<WarpCategory> warpCategories = await this.apiBroker.GetAllWarpCategoriesAsync();
            return warpCategories.AsQueryable();
        });

    public ValueTask<WarpCategory> ModifyWarpCategoryAsync(WarpCategory warpCategory) =>
        TryCatch(async () =>
        {
            await ValidateWarpCategoryOnModifyAsync(warpCategory);

            WarpCategory? maybeWarpCategory =
                await this.apiBroker.GetWarpCategoryByIdAsync(warpCategory.Id);

            if (maybeWarpCategory is null)
            {
                throw new NotFoundWarpCategoryException(
                    $"WarpCategory with id {warpCategory.Id} not found.");
            }

            await ValidateStorageWarpCategoryAsync(maybeWarpCategory, warpCategory.Id);

            await ValidateAgainstStorageWarpCategoryOnModifyAsync(
                inputWarpCategory: warpCategory,
                storageWarpCategory: maybeWarpCategory);

            return await this.apiBroker.PutWarpCategoryAsync(warpCategory);
        });

    public ValueTask<WarpCategory> RemoveWarpCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpCategory? maybeWarpCategory = await this.apiBroker
                .GetWarpCategoryByIdAsync(id);

            if (maybeWarpCategory is null)
            {
                throw new NotFoundWarpCategoryException(
                    $"WarpCategory with id {id} not found.");
            }

            await ValidateStorageWarpCategoryAsync(maybeWarpCategory, id);

            return await this.apiBroker
                .DeleteWarpCategoryByIdAsync(id);
        });
}

