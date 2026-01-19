// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.WarpSubCategories;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<WarpSubCategory> PostWarpSubCategoryAsync(WarpSubCategory warpSubCategory);
        ValueTask<List<WarpSubCategory>> GetAllWarpSubCategoriesAsync();
        ValueTask<WarpSubCategory> GetWarpSubCategoryByIdAsync(Guid warpSubCategoryId);
        ValueTask<WarpSubCategory> PutWarpSubCategoryAsync(WarpSubCategory warpSubCategory);
        ValueTask<WarpSubCategory> DeleteWarpSubCategoryByIdAsync(Guid warpSubCategoryId);
    }
}
