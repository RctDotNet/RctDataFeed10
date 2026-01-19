// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.WarpSubCategories;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string WarpSubCategoriesRelativeUrl = "api/warpSubCategories";

        public async ValueTask<WarpSubCategory> PostWarpSubCategoryAsync(WarpSubCategory warpSubCategory) =>
            await this.PostAsync(WarpSubCategoriesRelativeUrl, warpSubCategory);

        public async ValueTask<List<WarpSubCategory>> GetAllWarpSubCategoriesAsync() =>
            await this.GetAsync<List<WarpSubCategory>>(WarpSubCategoriesRelativeUrl);

        public async ValueTask<WarpSubCategory> GetWarpSubCategoryByIdAsync(Guid warpSubCategoryId) =>
            await this.GetAsync<WarpSubCategory>($"{WarpSubCategoriesRelativeUrl}/{warpSubCategoryId}");

        public async ValueTask<WarpSubCategory> PutWarpSubCategoryAsync(WarpSubCategory warpSubCategory) =>
            await this.PutAsync(WarpSubCategoriesRelativeUrl, warpSubCategory);

        public async ValueTask<WarpSubCategory> DeleteWarpSubCategoryByIdAsync(Guid warpSubCategoryId) =>
            await this.DeleteAsync<WarpSubCategory>($"{WarpSubCategoriesRelativeUrl}/{warpSubCategoryId}");
    }
}
