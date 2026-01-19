// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.SubCategories;
using RctDataFeed10.Data.Models.Foundations.SubCategories.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.SubCategories;

public partial class SubCategoryService : ISubCategoryService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public SubCategoryService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<SubCategory> AddSubCategoryAsync(SubCategory subCategory) =>
        TryCatch(async () =>
        {
            await ValidateSubCategoryOnAddAsync(subCategory);
            return await this.apiBroker.PostSubCategoryAsync(subCategory);

        });

    public ValueTask<SubCategory> GetSubCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            SubCategory? maybeSubCategory = await this.apiBroker
                .GetSubCategoryByIdAsync(id);

            if (maybeSubCategory is null)
            {
                throw new NotFoundSubCategoryException($"SubCategory with id {id} not found.");
            }

            await ValidateStorageSubCategoryAsync(maybeSubCategory, id);

            return maybeSubCategory;
        });

    public ValueTask<IQueryable<SubCategory>> GetAllSubCategoriesAsync() =>
        TryCatch(async () =>
        {
            List<SubCategory> subCategories = await this.apiBroker.GetAllSubCategoriesAsync();
            return subCategories.AsQueryable();
        });

    public ValueTask<SubCategory> ModifySubCategoryAsync(SubCategory subCategory) =>
        TryCatch(async () =>
        {
            await ValidateSubCategoryOnModifyAsync(subCategory);

            SubCategory? maybeSubCategory =
                await this.apiBroker.GetSubCategoryByIdAsync(subCategory.Id);

            if (maybeSubCategory is null)
            {
                throw new NotFoundSubCategoryException($"SubCategory with id {subCategory.Id} not found.");
            }

            await ValidateStorageSubCategoryAsync(maybeSubCategory, subCategory.Id);

            await ValidateAgainstStorageSubCategoryOnModifyAsync(
                inputSubCategory: subCategory,
                storageSubCategory: maybeSubCategory);

            return await this.apiBroker.PutSubCategoryAsync(subCategory);
        });

    public ValueTask<SubCategory> RemoveSubCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            SubCategory? maybeSubCategory = await this.apiBroker
                .GetSubCategoryByIdAsync(id);

            if (maybeSubCategory is null)
            {
                throw new NotFoundSubCategoryException($"SubCategory with id {id} not found.");
            }

            await ValidateStorageSubCategoryAsync(maybeSubCategory, id);

            return await this.apiBroker
                .DeleteSubCategoryByIdAsync(id);
        });
}

