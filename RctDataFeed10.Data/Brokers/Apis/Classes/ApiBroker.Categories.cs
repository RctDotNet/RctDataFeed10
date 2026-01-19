// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Categories;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string CategoriesRelativeUrl = "api/categories";

        public async ValueTask<Category> PostCategoryAsync(Category category) =>
            await this.PostAsync(CategoriesRelativeUrl, category);

        public async ValueTask<List<Category>> GetAllCategoriesAsync() =>
            await this.GetAsync<List<Category>>(CategoriesRelativeUrl);

        public async ValueTask<Category> GetCategoryByIdAsync(Guid categoryId) =>
            await this.GetAsync<Category>($"{CategoriesRelativeUrl}/{categoryId}");

        public async ValueTask<Category> PutCategoryAsync(Category category) =>
            await this.PutAsync(CategoriesRelativeUrl, category);

        public async ValueTask<Category> DeleteCategoryByIdAsync(Guid categoryId) =>
            await this.DeleteAsync<Category>($"{CategoriesRelativeUrl}/{categoryId}");
    }
}
