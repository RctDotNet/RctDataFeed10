// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductToExcludes;

namespace RctDataFeed10.Data.Services.Foundations.ProductToExcludes;

public partial interface IProductToExcludeService
{
    ValueTask<ProductToExclude> AddProductToExcludeAsync(ProductToExclude productToExclude);
    ValueTask<ProductToExclude> GetProductToExcludeByIdAsync(Guid id);
    ValueTask<IQueryable<ProductToExclude>> GetAllProductToExcludesAsync();
    ValueTask<ProductToExclude> ModifyProductToExcludeAsync(ProductToExclude productToExclude);
    ValueTask<ProductToExclude> RemoveProductToExcludeByIdAsync(Guid id);
}
