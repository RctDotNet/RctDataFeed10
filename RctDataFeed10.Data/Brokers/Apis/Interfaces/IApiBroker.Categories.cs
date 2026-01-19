// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Categories;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<Category> PostCategoryAsync(Category category);
        ValueTask<List<Category>> GetAllCategoriesAsync();
        ValueTask<Category> GetCategoryByIdAsync(Guid categoryId);
        ValueTask<Category> PutCategoryAsync(Category category);
        ValueTask<Category> DeleteCategoryByIdAsync(Guid categoryId);
    }
}
