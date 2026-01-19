// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.WarpSubCategories;

namespace RctDataFeed10.Data.Services.Foundations.WarpSubCategories;

public partial interface IWarpSubCategoryService
{
    ValueTask<WarpSubCategory> AddWarpSubCategoryAsync(WarpSubCategory warpSubCategory);
    ValueTask<WarpSubCategory> GetWarpSubCategoryByIdAsync(Guid id);
    ValueTask<IQueryable<WarpSubCategory>> GetAllWarpSubCategoriesAsync();
    ValueTask<WarpSubCategory> ModifyWarpSubCategoryAsync(WarpSubCategory warpSubCategory);
    ValueTask<WarpSubCategory> RemoveWarpSubCategoryByIdAsync(Guid id);
}
