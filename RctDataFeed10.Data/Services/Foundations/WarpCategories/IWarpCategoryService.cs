// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.WarpCategories;

namespace RctDataFeed10.Data.Services.Foundations.WarpCategories;

public partial interface IWarpCategoryService
{
    ValueTask<WarpCategory> AddWarpCategoryAsync(WarpCategory warpCategory);
    ValueTask<WarpCategory> GetWarpCategoryByIdAsync(Guid id);
    ValueTask<IQueryable<WarpCategory>> GetAllWarpCategoriesAsync();
    ValueTask<WarpCategory> ModifyWarpCategoryAsync(WarpCategory warpCategory);
    ValueTask<WarpCategory> RemoveWarpCategoryByIdAsync(Guid id);
}
