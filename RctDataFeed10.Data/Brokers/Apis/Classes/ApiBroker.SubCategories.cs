// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.SubCategories;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string SubCategoriesRelativeUrl = "api/categories";

        public async ValueTask<SubCategory> PostSubCategoryAsync(SubCategory subCategory) =>
            await this.PostAsync(SubCategoriesRelativeUrl, subCategory);

        public async ValueTask<List<SubCategory>> GetAllSubCategoriesAsync() =>
            await this.GetAsync<List<SubCategory>>(SubCategoriesRelativeUrl);

        public async ValueTask<SubCategory> GetSubCategoryByIdAsync(Guid subCategoryId) =>
            await this.GetAsync<SubCategory>($"{SubCategoriesRelativeUrl}/{subCategoryId}");

        public async ValueTask<SubCategory> PutSubCategoryAsync(SubCategory subCategory) =>
            await this.PutAsync(SubCategoriesRelativeUrl, subCategory);

        public async ValueTask<SubCategory> DeleteSubCategoryByIdAsync(Guid subCategoryId) =>
            await this.DeleteAsync<SubCategory>($"{SubCategoriesRelativeUrl}/{subCategoryId}");
    }
}
