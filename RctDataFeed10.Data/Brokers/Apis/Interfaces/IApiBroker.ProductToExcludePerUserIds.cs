// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductToExcludePerUserIds;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<ProductToExcludePerUserId> PostProductToExcludePerUserIdAsync(ProductToExcludePerUserId productToExcludePerUserId);
        ValueTask<List<ProductToExcludePerUserId>> GetAllProductToExcludePerUserIdsAsync();
        ValueTask<ProductToExcludePerUserId> GetProductToExcludePerUserIdByIdAsync(Guid productToExcludePerUserIdId);
        ValueTask<ProductToExcludePerUserId> PutProductToExcludePerUserIdAsync(ProductToExcludePerUserId productToExcludePerUserId);
        ValueTask<ProductToExcludePerUserId> DeleteProductToExcludePerUserIdByIdAsync(Guid productToExcludePerUserIdId);
    }
}
