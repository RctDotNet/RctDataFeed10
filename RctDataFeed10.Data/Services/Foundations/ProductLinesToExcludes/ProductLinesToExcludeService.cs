// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.ProductLinesToExcludes;
using RctDataFeed10.Data.Models.Foundations.ProductLinesToExcludes.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.ProductLinesToExcludes;

public partial class ProductLinesToExcludeService : IProductLinesToExcludeService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ProductLinesToExcludeService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<ProductLinesToExclude> AddProductLinesToExcludeAsync(ProductLinesToExclude rctDataFeedProductLinesToExclude) =>
        TryCatch(async () =>
        {
            await ValidateProductLinesToExcludeOnAddAsync(rctDataFeedProductLinesToExclude);
            return await this.apiBroker.PostProductLinesToExcludeAsync(rctDataFeedProductLinesToExclude);

        });

    public ValueTask<ProductLinesToExclude> GetProductLinesToExcludeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductLinesToExclude maybeProductLinesToExclude = await this.apiBroker
                .GetProductLinesToExcludeByIdAsync(id) ??
                throw new NotFoundProductLinesToExcludeException(
                    $"ProductLinesToExclude with id {id} not found.");

            await ValidateStorageProductLinesToExcludeAsync(maybeProductLinesToExclude, id);

            return maybeProductLinesToExclude;
        });

    public ValueTask<IQueryable<ProductLinesToExclude>> GetAllProductLinesToExcludesAsync() =>
        TryCatch(async () =>
        {
            List<ProductLinesToExclude> productLinesToExcludes = await this.apiBroker.GetAllProductLinesToExcludesAsync();
            return productLinesToExcludes.AsQueryable();
        });

    public ValueTask<ProductLinesToExclude> ModifyProductLinesToExcludeAsync(ProductLinesToExclude rctDataFeedProductLinesToExclude) =>
                TryCatch(async () =>
                {
                    await ValidateProductLinesToExcludeOnModifyAsync(rctDataFeedProductLinesToExclude);

                    ProductLinesToExclude maybeProductLinesToExclude =
                        await this.apiBroker.GetProductLinesToExcludeByIdAsync(rctDataFeedProductLinesToExclude.Id) ??
                            throw new NotFoundProductLinesToExcludeException(
                                $"ProductLinesToExclude with id {rctDataFeedProductLinesToExclude.Id} not found.");

                    await ValidateStorageProductLinesToExcludeAsync(maybeProductLinesToExclude, rctDataFeedProductLinesToExclude.Id);

                    await ValidateAgainstStorageProductLinesToExcludeOnModifyAsync(inputProductLinesToExclude: rctDataFeedProductLinesToExclude, storageProductLinesToExclude: maybeProductLinesToExclude);

                    return await this.apiBroker.PutProductLinesToExcludeAsync(rctDataFeedProductLinesToExclude);
                });

    public ValueTask<ProductLinesToExclude> RemoveProductLinesToExcludeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductLinesToExclude maybeProductLinesToExclude = await this.apiBroker
                .GetProductLinesToExcludeByIdAsync(id) ??
                throw new NotFoundProductLinesToExcludeException(
                    $"ProductLinesToExclude with id {id} not found.");

            await ValidateStorageProductLinesToExcludeAsync(maybeProductLinesToExclude, id);

            return await this.apiBroker
                .DeleteProductLinesToExcludeByIdAsync(id);
        });
}

