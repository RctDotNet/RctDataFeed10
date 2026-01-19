// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.Manufacturers;
using RctDataFeed10.Data.Models.Foundations.Manufacturers.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.Manufacturers;

public partial class ManufacturerService : IManufacturerService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ManufacturerService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Manufacturer> AddManufacturerAsync(Manufacturer manufacturer) =>
        TryCatch(async () =>
        {
            await ValidateManufacturerOnAddAsync(manufacturer);
            return await this.apiBroker.PostManufacturerAsync(manufacturer);

        });

    public ValueTask<Manufacturer> GetManufacturerByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Manufacturer? maybeManufacturer = await this.apiBroker
                .GetManufacturerByIdAsync(id);

            if (maybeManufacturer is null)
            {
                throw new NotFoundManufacturerException($"Manufacturer with id {id} not found.");
            }

            await ValidateStorageManufacturerAsync(maybeManufacturer, id);

            return maybeManufacturer;
        });

    public ValueTask<IQueryable<Manufacturer>> GetAllManufacturersAsync() =>
        TryCatch(async () =>
        {
            List<Manufacturer> manufacturers = await this.apiBroker.GetAllManufacturersAsync();
            return manufacturers.AsQueryable();
        });

    public ValueTask<Manufacturer> ModifyManufacturerAsync(Manufacturer manufacturer) =>
        TryCatch(async () =>
        {
            await ValidateManufacturerOnModifyAsync(manufacturer);

            Manufacturer? maybeManufacturer =
                await this.apiBroker.GetManufacturerByIdAsync(manufacturer.Id);

            if (maybeManufacturer is null)
            {
                throw new NotFoundManufacturerException($"Manufacturer with id {manufacturer.Id} not found.");
            }

            await ValidateStorageManufacturerAsync(maybeManufacturer, manufacturer.Id);
            await ValidateAgainstStorageManufacturerOnModifyAsync(inputManufacturer: manufacturer, storageManufacturer: maybeManufacturer);

            return await this.apiBroker.PutManufacturerAsync(manufacturer);
        });

    public ValueTask<Manufacturer> RemoveManufacturerByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Manufacturer? maybeManufacturer = await this.apiBroker
                .GetManufacturerByIdAsync(id);

            if (maybeManufacturer is null)
            {
                throw new NotFoundManufacturerException($"Manufacturer with id {id} not found.");
            }

            await ValidateStorageManufacturerAsync(maybeManufacturer, id);

            return await this.apiBroker
                .DeleteManufacturerByIdAsync(id);
        });
}

