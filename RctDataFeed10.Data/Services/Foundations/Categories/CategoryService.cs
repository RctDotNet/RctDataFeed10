// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.Categories;
using RctDataFeed10.Data.Models.Foundations.Categories.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.Categories;

public partial class CategoryService : ICategoryService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public CategoryService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Category> AddCategoryAsync(Category category) =>
        TryCatch(async () =>
        {
            await ValidateCategoryOnAddAsync(category);
            return await this.apiBroker.PostCategoryAsync(category);

        });

    public ValueTask<Category> GetCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Category? maybeCategory = await this.apiBroker
                .GetCategoryByIdAsync(id) ??
                    throw new NotFoundCategoryException(
                    message: $"Category not found with Id: {id}");

            await ValidateStorageCategoryAsync(maybeCategory, id);

            return maybeCategory;
        });

    public ValueTask<IQueryable<Category>> GetAllCategoriesAsync() =>
        TryCatch(async () =>
        {
            List<Category> categories = await this.apiBroker.GetAllCategoriesAsync();
            return categories.AsQueryable();
        });

    public ValueTask<Category> ModifyCategoryAsync(Category category) =>
                TryCatch(async () =>
                {
                    await ValidateCategoryOnModifyAsync(category);

                    Category? maybeCategory =
                        await this.apiBroker.GetCategoryByIdAsync(category.Id) ??
                            throw new NotFoundCategoryException(
                            message: $"Category not found with Id: {category.Id}");

                    await ValidateStorageCategoryAsync(maybeCategory, category.Id);

                    await ValidateAgainstStorageCategoryOnModifyAsync(
                        inputCategory: category,
                        storageCategory: maybeCategory);

                    return await this.apiBroker.PutCategoryAsync(category);
                });

    public ValueTask<Category> RemoveCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Category? maybeCategory = await this.apiBroker
                .GetCategoryByIdAsync(id) ??
                    throw new NotFoundCategoryException(
                    message: $"Category not found with Id: {id}");

            await ValidateStorageCategoryAsync(maybeCategory, id);

            return await this.apiBroker
                .DeleteCategoryByIdAsync(id);
        });
}

