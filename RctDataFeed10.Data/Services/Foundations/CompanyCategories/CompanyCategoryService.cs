// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.CompanyCategories;

namespace RctDataFeed10.Data.Services.Foundations.CompanyCategories;

public partial class CompanyCategoryService : ICompanyCategoryService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public CompanyCategoryService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<CompanyCategory> AddCompanyCategoryAsync(CompanyCategory companyCategory) =>
        TryCatch(async () =>
        {
            await ValidateCompanyCategoryOnAddAsync(companyCategory);
            return await this.apiBroker.PostCompanyCategoryAsync(companyCategory);

        });

    public ValueTask<CompanyCategory> GetCompanyCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CompanyCategory? maybeCompanyCategory = await this.apiBroker
                .GetCompanyCategoryByIdAsync(id);

            await ValidateStorageCompanyCategoryAsync(maybeCompanyCategory, id);

            return maybeCompanyCategory!;
        });

    public ValueTask<IQueryable<CompanyCategory>> GetAllCompanyCategoriesAsync() =>
         TryCatch(async () =>
         {
             List<CompanyCategory> companyCategories = await this.apiBroker.GetAllCompanyCategoriesAsync();
             return companyCategories.AsQueryable();
         });

    public ValueTask<CompanyCategory> ModifyCompanyCategoryAsync(CompanyCategory companyCategory) =>
            TryCatch(async () =>
            {
                await ValidateCompanyCategoryOnModifyAsync(companyCategory);

                CompanyCategory? maybeCompanyCategory =
                    await this.apiBroker.GetCompanyCategoryByIdAsync(companyCategory.Id);

                await ValidateStorageCompanyCategoryAsync(maybeCompanyCategory, companyCategory.Id);
                await ValidateAgainstStorageCompanyCategoryOnModifyAsync(inputCompanyCategory: companyCategory, storageCompanyCategory: maybeCompanyCategory!);

                return await this.apiBroker.PutCompanyCategoryAsync(companyCategory);
            });

    public ValueTask<CompanyCategory> RemoveCompanyCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CompanyCategory? maybeCompanyCategory = await this.apiBroker
                .GetCompanyCategoryByIdAsync(id);

            await ValidateStorageCompanyCategoryAsync(maybeCompanyCategory, id);

            return await this.apiBroker.DeleteCompanyCategoryByIdAsync(id!);
        });
}

