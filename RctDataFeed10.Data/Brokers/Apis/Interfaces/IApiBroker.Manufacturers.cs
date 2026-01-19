// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Manufacturers;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<Manufacturer> PostManufacturerAsync(Manufacturer manufacturer);
        ValueTask<List<Manufacturer>> GetAllManufacturersAsync();
        ValueTask<Manufacturer> GetManufacturerByIdAsync(Guid manufacturerId);
        ValueTask<Manufacturer> PutManufacturerAsync(Manufacturer manufacturer);
        ValueTask<Manufacturer> DeleteManufacturerByIdAsync(Guid manufacturerId);
    }
}
