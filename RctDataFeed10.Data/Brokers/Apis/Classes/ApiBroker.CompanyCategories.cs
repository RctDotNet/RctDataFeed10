// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.CompanyCategories;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string CompanyCategoriesRelativeUrl = "api/categories";

        public async ValueTask<CompanyCategory> PostCompanyCategoryAsync(CompanyCategory companyCategory) =>
            await this.PostAsync(CompanyCategoriesRelativeUrl, companyCategory);

        public async ValueTask<List<CompanyCategory>> GetAllCompanyCategoriesAsync() =>
            await this.GetAsync<List<CompanyCategory>>(CompanyCategoriesRelativeUrl);

        public async ValueTask<CompanyCategory> GetCompanyCategoryByIdAsync(Guid companyCategoryId) =>
            await this.GetAsync<CompanyCategory>($"{CompanyCategoriesRelativeUrl}/{companyCategoryId}");

        public async ValueTask<CompanyCategory> PutCompanyCategoryAsync(CompanyCategory companyCategory) =>
            await this.PutAsync(CompanyCategoriesRelativeUrl, companyCategory);

        public async ValueTask<CompanyCategory> DeleteCompanyCategoryByIdAsync(Guid companyCategoryId) =>
            await this.DeleteAsync<CompanyCategory>($"{CompanyCategoriesRelativeUrl}/{companyCategoryId}");
    }
}
