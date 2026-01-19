// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Manufacturers;

namespace RctDataFeed10.Data.Services.Foundations.Manufacturers;

public partial interface IManufacturerService
{
    ValueTask<Manufacturer> AddManufacturerAsync(Manufacturer manufacturer);
    ValueTask<Manufacturer> GetManufacturerByIdAsync(Guid id);
    ValueTask<IQueryable<Manufacturer>> GetAllManufacturersAsync();
    ValueTask<Manufacturer> ModifyManufacturerAsync(Manufacturer manufacturer);
    ValueTask<Manufacturer> RemoveManufacturerByIdAsync(Guid id);
}
