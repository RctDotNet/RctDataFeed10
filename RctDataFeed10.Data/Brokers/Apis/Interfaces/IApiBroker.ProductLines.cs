// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductLines;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<ProductLine> PostProductLineAsync(ProductLine productLine);
        ValueTask<List<ProductLine>> GetAllProductLinesAsync();
        ValueTask<ProductLine> GetProductLineByIdAsync(Guid productLineId);
        ValueTask<ProductLine> PutProductLineAsync(ProductLine productLine);
        ValueTask<ProductLine> DeleteProductLineByIdAsync(Guid productLineId);
    }
}
