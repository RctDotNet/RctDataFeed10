// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.WarpCategories;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string WarpCategoriesRelativeUrl = "api/warpCategories";

        public async ValueTask<WarpCategory> PostWarpCategoryAsync(WarpCategory warpCategory) =>
            await this.PostAsync(WarpCategoriesRelativeUrl, warpCategory);

        public async ValueTask<List<WarpCategory>> GetAllWarpCategoriesAsync() =>
            await this.GetAsync<List<WarpCategory>>(WarpCategoriesRelativeUrl);

        public async ValueTask<WarpCategory> GetWarpCategoryByIdAsync(Guid warpCategoryId) =>
            await this.GetAsync<WarpCategory>($"{WarpCategoriesRelativeUrl}/{warpCategoryId}");

        public async ValueTask<WarpCategory> PutWarpCategoryAsync(WarpCategory warpCategory) =>
            await this.PutAsync(WarpCategoriesRelativeUrl, warpCategory);

        public async ValueTask<WarpCategory> DeleteWarpCategoryByIdAsync(Guid warpCategoryId) =>
            await this.DeleteAsync<WarpCategory>($"{WarpCategoriesRelativeUrl}/{warpCategoryId}");
    }
}
