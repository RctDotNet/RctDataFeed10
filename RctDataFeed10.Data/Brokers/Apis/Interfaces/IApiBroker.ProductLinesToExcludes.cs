// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductLinesToExcludes;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<ProductLinesToExclude> PostProductLinesToExcludeAsync(ProductLinesToExclude productLinesToExclude);
        ValueTask<List<ProductLinesToExclude>> GetAllProductLinesToExcludesAsync();
        ValueTask<ProductLinesToExclude> GetProductLinesToExcludeByIdAsync(Guid productLinesToExcludeId);
        ValueTask<ProductLinesToExclude> PutProductLinesToExcludeAsync(ProductLinesToExclude productLinesToExclude);
        ValueTask<ProductLinesToExclude> DeleteProductLinesToExcludeByIdAsync(Guid productLinesToExcludeId);
    }
}
