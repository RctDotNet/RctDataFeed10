// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.CompanyCategories;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<CompanyCategory> PostCompanyCategoryAsync(CompanyCategory companyCategory);
        ValueTask<List<CompanyCategory>> GetAllCompanyCategoriesAsync();
        ValueTask<CompanyCategory> GetCompanyCategoryByIdAsync(Guid companyCategoryId);
        ValueTask<CompanyCategory> PutCompanyCategoryAsync(CompanyCategory companyCategory);
        ValueTask<CompanyCategory> DeleteCompanyCategoryByIdAsync(Guid companyCategoryId);
    }
}
