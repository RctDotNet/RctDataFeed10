// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.ProductToExcludes;
using RctDataFeed10.Data.Models.Foundations.ProductToExcludes.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.ProductToExcludes;

public partial class ProductToExcludeService : IProductToExcludeService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ProductToExcludeService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<ProductToExclude> AddProductToExcludeAsync(ProductToExclude productToExclude) =>
        TryCatch(async () =>
        {
            await ValidateProductToExcludeOnAddAsync(productToExclude);
            return await this.apiBroker.PostProductToExcludeAsync(productToExclude);

        });

    public ValueTask<ProductToExclude> GetProductToExcludeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductToExclude? maybeProductToExclude = await this.apiBroker
                .GetProductToExcludeByIdAsync(id);

            if (maybeProductToExclude is null)
            {
                throw new NotFoundProductToExcludeException(
                    $"ProductToExclude with id {id} not found.");
            }

            await ValidateStorageProductToExcludeAsync(maybeProductToExclude, id);

            return maybeProductToExclude;
        });

    public ValueTask<IQueryable<ProductToExclude>> GetAllProductToExcludesAsync() =>
        TryCatch(async () =>
        {
            List<ProductToExclude> productToExcludes = await this.apiBroker.GetAllProductToExcludesAsync();
            return productToExcludes.AsQueryable();
        });

    public ValueTask<ProductToExclude> ModifyProductToExcludeAsync(ProductToExclude productToExclude) =>
        TryCatch(async () =>
        {
            await ValidateProductToExcludeOnModifyAsync(productToExclude);

            ProductToExclude? maybeProductToExclude =
                await this.apiBroker.GetProductToExcludeByIdAsync(productToExclude.Id);

            if (maybeProductToExclude is null)
            {
                throw new NotFoundProductToExcludeException(
                    $"ProductToExclude with id {productToExclude.Id} not found.");
            }

            await ValidateStorageProductToExcludeAsync(maybeProductToExclude, productToExclude.Id);
            await ValidateAgainstStorageProductToExcludeOnModifyAsync(
                inputProductToExclude: productToExclude,
                storageProductToExclude: maybeProductToExclude);

            return await this.apiBroker.PutProductToExcludeAsync(productToExclude);
        });

    public ValueTask<ProductToExclude> RemoveProductToExcludeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductToExclude? maybeProductToExclude = await this.apiBroker
                .GetProductToExcludeByIdAsync(id);

            if (maybeProductToExclude is null)
            {
                throw new NotFoundProductToExcludeException($"ProductToExclude with id {id} not found.");
            }

            await ValidateStorageProductToExcludeAsync(maybeProductToExclude, id);

            return await this.apiBroker
                .DeleteProductToExcludeByIdAsync(id);
        });
}

