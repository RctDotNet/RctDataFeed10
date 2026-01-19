// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.WarpSubCategories;
using RctDataFeed10.Data.Models.Foundations.WarpSubCategories.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.WarpSubCategories;

public partial class WarpSubCategoryService : IWarpSubCategoryService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public WarpSubCategoryService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<WarpSubCategory> AddWarpSubCategoryAsync(WarpSubCategory warpSubCategory) =>
        TryCatch(async () =>
        {
            await ValidateWarpSubCategoryOnAddAsync(warpSubCategory);
            return await this.apiBroker.PostWarpSubCategoryAsync(warpSubCategory);

        });

    public ValueTask<WarpSubCategory> GetWarpSubCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpSubCategory? maybeWarpSubCategory = await this.apiBroker
                .GetWarpSubCategoryByIdAsync(id);

            if (maybeWarpSubCategory is null)
            {
                throw new NotFoundWarpSubCategoryException($"WarpSubCategory with id {id} not found.");
            }

            await ValidateStorageWarpSubCategoryAsync(maybeWarpSubCategory, id);

            return maybeWarpSubCategory;
        });

    public ValueTask<IQueryable<WarpSubCategory>> GetAllWarpSubCategoriesAsync() =>
        TryCatch(async () =>
        {
            List<WarpSubCategory> warpSubCategories = await this.apiBroker.GetAllWarpSubCategoriesAsync();
            return warpSubCategories.AsQueryable();
        });

    public ValueTask<WarpSubCategory> ModifyWarpSubCategoryAsync(WarpSubCategory warpSubCategory) =>
        TryCatch(async () =>
        {
            await ValidateWarpSubCategoryOnModifyAsync(warpSubCategory);

            WarpSubCategory? maybeWarpSubCategory =
                await this.apiBroker.GetWarpSubCategoryByIdAsync(warpSubCategory.Id);

            if (maybeWarpSubCategory is null)
            {
                throw new NotFoundWarpSubCategoryException(
                    $"WarpSubCategory with id {warpSubCategory.Id} not found.");
            }

            await ValidateStorageWarpSubCategoryAsync(maybeWarpSubCategory, warpSubCategory.Id);

            await ValidateAgainstStorageWarpSubCategoryOnModifyAsync(inputWarpSubCategory: warpSubCategory, storageWarpSubCategory: maybeWarpSubCategory);

            return await this.apiBroker.PutWarpSubCategoryAsync(warpSubCategory);
        });

    public ValueTask<WarpSubCategory> RemoveWarpSubCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpSubCategory? maybeWarpSubCategory = await this.apiBroker
                .GetWarpSubCategoryByIdAsync(id);

            if (maybeWarpSubCategory is null)
            {
                throw new NotFoundWarpSubCategoryException($"WarpSubCategory with id {id} not found.");
            }

            await ValidateStorageWarpSubCategoryAsync(maybeWarpSubCategory, id);

            return await this.apiBroker
                .DeleteWarpSubCategoryByIdAsync(id);
        });
}

