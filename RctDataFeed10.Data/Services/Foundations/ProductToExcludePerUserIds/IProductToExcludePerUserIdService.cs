// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductToExcludePerUserIds;

namespace RctDataFeed10.Data.Services.Foundations.ProductToExcludePerUserIds;

public partial interface IProductToExcludePerUserIdService
{
    ValueTask<ProductToExcludePerUserId> AddProductToExcludePerUserIdAsync(ProductToExcludePerUserId productToExcludePerUserId);
    ValueTask<ProductToExcludePerUserId> GetProductToExcludePerUserIdByIdAsync(Guid id);
    ValueTask<IQueryable<ProductToExcludePerUserId>> GetAllProductToExcludePerUserIdsAsync();
    ValueTask<ProductToExcludePerUserId> ModifyProductToExcludePerUserIdAsync(ProductToExcludePerUserId productToExcludePerUserId);
    ValueTask<ProductToExcludePerUserId> RemoveProductToExcludePerUserIdByIdAsync(Guid id);
}
