// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.SubCategories;

namespace RctDataFeed10.Data.Services.Foundations.SubCategories;

public partial interface ISubCategoryService
{
    ValueTask<SubCategory> AddSubCategoryAsync(SubCategory subCategory);
    ValueTask<SubCategory> GetSubCategoryByIdAsync(Guid id);
    ValueTask<IQueryable<SubCategory>> GetAllSubCategoriesAsync();
    ValueTask<SubCategory> ModifySubCategoryAsync(SubCategory subCategory);
    ValueTask<SubCategory> RemoveSubCategoryByIdAsync(Guid id);
}
