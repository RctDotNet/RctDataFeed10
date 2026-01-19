// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.CompanyTypes;

namespace RctDataFeed10.Data.Services.Foundations.CompanyTypes;

public partial interface ICompanyTypeService
{
    ValueTask<CompanyType> AddCompanyTypeAsync(CompanyType companyType);
    ValueTask<CompanyType> GetCompanyTypeByIdAsync(Guid id);
    ValueTask<IQueryable<CompanyType>> GetAllCompanyTypesAsync();
    ValueTask<CompanyType> ModifyCompanyTypeAsync(CompanyType companyType);
    ValueTask<CompanyType> RemoveCompanyTypeByIdAsync(Guid id);
}
