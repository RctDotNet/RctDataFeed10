// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.CompanyTypes;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string CompanyTypesRelativeUrl = "api/companytypes";

        public async ValueTask<CompanyType> PostCompanyTypeAsync(CompanyType companyType) =>
            await this.PostAsync(CompanyTypesRelativeUrl, companyType);

        public async ValueTask<List<CompanyType>> GetAllCompanyTypesAsync() =>
            await this.GetAsync<List<CompanyType>>(CompanyTypesRelativeUrl);

        public async ValueTask<CompanyType> GetCompanyTypeByIdAsync(Guid companyTypeId) =>
            await this.GetAsync<CompanyType>($"{CompanyTypesRelativeUrl}/{companyTypeId}");

        public async ValueTask<CompanyType> PutCompanyTypeAsync(CompanyType companyType) =>
            await this.PutAsync(CompanyTypesRelativeUrl, companyType);

        public async ValueTask<CompanyType> DeleteCompanyTypeByIdAsync(Guid companyTypeId) =>
            await this.DeleteAsync<CompanyType>($"{CompanyTypesRelativeUrl}/{companyTypeId}");
    }
}
