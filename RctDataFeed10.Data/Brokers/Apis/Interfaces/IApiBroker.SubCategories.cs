// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.SubCategories;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<SubCategory> PostSubCategoryAsync(SubCategory subCategory);
        ValueTask<List<SubCategory>> GetAllSubCategoriesAsync();
        ValueTask<SubCategory> GetSubCategoryByIdAsync(Guid subCategoryId);
        ValueTask<SubCategory> PutSubCategoryAsync(SubCategory subCategory);
        ValueTask<SubCategory> DeleteSubCategoryByIdAsync(Guid subCategoryId);
    }
}
