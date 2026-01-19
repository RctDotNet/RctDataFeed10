// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.CompanyTypes;
using RctDataFeed10.Data.Models.Foundations.CompanyTypes.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.CompanyTypes;

public partial class CompanyTypeService : ICompanyTypeService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public CompanyTypeService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<CompanyType> AddCompanyTypeAsync(CompanyType companyType) =>
        TryCatch(async () =>
        {
            await ValidateCompanyTypeOnAddAsync(companyType);
            return await this.apiBroker.PostCompanyTypeAsync(companyType);

        });

    public ValueTask<CompanyType> GetCompanyTypeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CompanyType maybeCompanyType = await this.apiBroker
                .GetCompanyTypeByIdAsync(id) ??
                    throw new NotFoundCompanyTypeException($"CompanyType with id {id} not found.");

            await ValidateStorageCompanyTypeAsync(maybeCompanyType, id);

            return maybeCompanyType;
        });

    public ValueTask<IQueryable<CompanyType>> GetAllCompanyTypesAsync() =>
        TryCatch(async () =>
        {
            List<CompanyType> companyTypes = await this.apiBroker.GetAllCompanyTypesAsync();
            return companyTypes.AsQueryable();
        });

    public ValueTask<CompanyType> ModifyCompanyTypeAsync(CompanyType companyType) =>
        TryCatch(async () =>
        {
            await ValidateCompanyTypeOnModifyAsync(companyType);

            CompanyType maybeCompanyType =
                await this.apiBroker
                .GetCompanyTypeByIdAsync(companyType.Id) ??
                    throw new NotFoundCompanyTypeException($"CompanyType with id {companyType.Id} not found.");

            await ValidateStorageCompanyTypeAsync(maybeCompanyType, companyType.Id);

            await ValidateAgainstStorageCompanyTypeOnModifyAsync(
                inputCompanyType: companyType,
                storageCompanyType: maybeCompanyType);

            return await this.apiBroker.PutCompanyTypeAsync(companyType);
        });

    public ValueTask<CompanyType> RemoveCompanyTypeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CompanyType maybeCompanyType = await this.apiBroker
                .GetCompanyTypeByIdAsync(id) ??
                    throw new NotFoundCompanyTypeException($"CompanyType with id {id} not found.");

            await ValidateStorageCompanyTypeAsync(maybeCompanyType, id);

            return await this.apiBroker
                .DeleteCompanyTypeByIdAsync(id);
        });
}

