// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.CompanyTypes;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<CompanyType> PostCompanyTypeAsync(CompanyType companyType);
        ValueTask<List<CompanyType>> GetAllCompanyTypesAsync();
        ValueTask<CompanyType> GetCompanyTypeByIdAsync(Guid companyTypeId);
        ValueTask<CompanyType> PutCompanyTypeAsync(CompanyType companyType);
        ValueTask<CompanyType> DeleteCompanyTypeByIdAsync(Guid companyTypeId);
    }
}
