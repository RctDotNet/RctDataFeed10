// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Manufacturers;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string ManufacturersRelativeUrl = "api/manufacturers";

        public async ValueTask<Manufacturer> PostManufacturerAsync(Manufacturer manufacturer) =>
            await this.PostAsync(ManufacturersRelativeUrl, manufacturer);

        public async ValueTask<List<Manufacturer>> GetAllManufacturersAsync() =>
            await this.GetAsync<List<Manufacturer>>(ManufacturersRelativeUrl);

        public async ValueTask<Manufacturer> GetManufacturerByIdAsync(Guid manufacturerId) =>
            await this.GetAsync<Manufacturer>($"{ManufacturersRelativeUrl}/{manufacturerId}");

        public async ValueTask<Manufacturer> PutManufacturerAsync(Manufacturer manufacturer) =>
            await this.PutAsync(ManufacturersRelativeUrl, manufacturer);

        public async ValueTask<Manufacturer> DeleteManufacturerByIdAsync(Guid manufacturerId) =>
            await this.DeleteAsync<Manufacturer>($"{ManufacturersRelativeUrl}/{manufacturerId}");
    }
}
