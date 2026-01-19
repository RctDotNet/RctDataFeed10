// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.CompanyCategories;

namespace RctDataFeed10.Data.Services.Foundations.CompanyCategories;

public partial interface ICompanyCategoryService
{
    ValueTask<CompanyCategory> AddCompanyCategoryAsync(CompanyCategory companyCategory);
    ValueTask<CompanyCategory> GetCompanyCategoryByIdAsync(Guid id);
    ValueTask<IQueryable<CompanyCategory>> GetAllCompanyCategoriesAsync();
    ValueTask<CompanyCategory> ModifyCompanyCategoryAsync(CompanyCategory companyCategory);
    ValueTask<CompanyCategory> RemoveCompanyCategoryByIdAsync(Guid id);
}
