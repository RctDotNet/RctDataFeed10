// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductToExcludes;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<ProductToExclude> PostProductToExcludeAsync(ProductToExclude productToExclude);
        ValueTask<List<ProductToExclude>> GetAllProductToExcludesAsync();
        ValueTask<ProductToExclude> GetProductToExcludeByIdAsync(Guid productToExcludeId);
        ValueTask<ProductToExclude> PutProductToExcludeAsync(ProductToExclude productToExclude);
        ValueTask<ProductToExclude> DeleteProductToExcludeByIdAsync(Guid productToExcludeId);
    }
}
