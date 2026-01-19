// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.WarpCategories;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<WarpCategory> PostWarpCategoryAsync(WarpCategory warpCategory);
        ValueTask<List<WarpCategory>> GetAllWarpCategoriesAsync();
        ValueTask<WarpCategory> GetWarpCategoryByIdAsync(Guid warpCategoryId);
        ValueTask<WarpCategory> PutWarpCategoryAsync(WarpCategory warpCategory);
        ValueTask<WarpCategory> DeleteWarpCategoryByIdAsync(Guid warpCategoryId);
    }
}
