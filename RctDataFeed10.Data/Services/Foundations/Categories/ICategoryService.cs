// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Categories;

namespace RctDataFeed10.Data.Services.Foundations.Categories;

public partial interface ICategoryService
{
    ValueTask<Category> AddCategoryAsync(Category category);
    ValueTask<Category> GetCategoryByIdAsync(Guid id);
    ValueTask<IQueryable<Category>> GetAllCategoriesAsync();
    ValueTask<Category> ModifyCategoryAsync(Category category);
    ValueTask<Category> RemoveCategoryByIdAsync(Guid id);
}
