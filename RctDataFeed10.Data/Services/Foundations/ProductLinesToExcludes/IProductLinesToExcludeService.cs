// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductLinesToExcludes;

namespace RctDataFeed10.Data.Services.Foundations.ProductLinesToExcludes;

public partial interface IProductLinesToExcludeService
{
    ValueTask<ProductLinesToExclude> AddProductLinesToExcludeAsync(ProductLinesToExclude rctDataFeedProductLinesToExclude);
    ValueTask<ProductLinesToExclude> GetProductLinesToExcludeByIdAsync(Guid id);
    ValueTask<IQueryable<ProductLinesToExclude>> GetAllProductLinesToExcludesAsync();
    ValueTask<ProductLinesToExclude> ModifyProductLinesToExcludeAsync(ProductLinesToExclude rctDataFeedProductLinesToExclude);
    ValueTask<ProductLinesToExclude> RemoveProductLinesToExcludeByIdAsync(Guid id);
}
