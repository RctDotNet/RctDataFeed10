// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductLines;

namespace RctDataFeed10.Data.Services.Foundations.ProductLines;

public partial interface IProductLineService
{
    ValueTask<ProductLine> AddProductLineAsync(ProductLine productLine);
    ValueTask<ProductLine> GetProductLineByIdAsync(Guid id);
    ValueTask<IQueryable<ProductLine>> GetAllProductLinesAsync();
    ValueTask<ProductLine> ModifyProductLineAsync(ProductLine productLine);
    ValueTask<ProductLine> RemoveProductLineByIdAsync(Guid id);
}
