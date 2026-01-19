// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.ProductToExcludePerUserIds;
using RctDataFeed10.Data.Models.Foundations.ProductToExcludePerUserIds.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.ProductToExcludePerUserIds;

public partial class ProductToExcludePerUserIdService : IProductToExcludePerUserIdService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ProductToExcludePerUserIdService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<ProductToExcludePerUserId> AddProductToExcludePerUserIdAsync(ProductToExcludePerUserId productToExcludePerUserId) =>
        TryCatch(async () =>
        {
            await ValidateProductToExcludePerUserIdOnAddAsync(productToExcludePerUserId);
            return await this.apiBroker.PostProductToExcludePerUserIdAsync(productToExcludePerUserId);

        });

    public ValueTask<ProductToExcludePerUserId> GetProductToExcludePerUserIdByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductToExcludePerUserId maybeProductToExcludePerUserId = await this.apiBroker
                .GetProductToExcludePerUserIdByIdAsync(id) ??
                    throw new NotFoundProductToExcludePerUserIdException($"ProductToExcludePerUserId with id {id} not found.");

            await ValidateStorageProductToExcludePerUserIdAsync(maybeProductToExcludePerUserId, id);

            return maybeProductToExcludePerUserId;
        });

    public ValueTask<IQueryable<ProductToExcludePerUserId>> GetAllProductToExcludePerUserIdsAsync() =>
        TryCatch(async () =>
        {
            List<ProductToExcludePerUserId> productToExcludePerUserIds = await this.apiBroker.GetAllProductToExcludePerUserIdsAsync();
            return productToExcludePerUserIds.AsQueryable();
        });

    public ValueTask<ProductToExcludePerUserId> ModifyProductToExcludePerUserIdAsync(ProductToExcludePerUserId productToExcludePerUserId) =>
        TryCatch(async () =>
        {
            await ValidateProductToExcludePerUserIdOnModifyAsync(productToExcludePerUserId);

            ProductToExcludePerUserId maybeProductToExcludePerUserId =
                await this.apiBroker.GetProductToExcludePerUserIdByIdAsync(productToExcludePerUserId.Id) ??
                throw new NotFoundProductToExcludePerUserIdException(
                    $"ProductToExcludePerUserId with id {productToExcludePerUserId.Id} not found.");

            await ValidateStorageProductToExcludePerUserIdAsync(maybeProductToExcludePerUserId, productToExcludePerUserId.Id);
            await ValidateAgainstStorageProductToExcludePerUserIdOnModifyAsync(inputProductToExcludePerUserId: productToExcludePerUserId, storageProductToExcludePerUserId: maybeProductToExcludePerUserId);

            return await this.apiBroker.PutProductToExcludePerUserIdAsync(productToExcludePerUserId);
        });

    public ValueTask<ProductToExcludePerUserId> RemoveProductToExcludePerUserIdByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductToExcludePerUserId maybeProductToExcludePerUserId = await this.apiBroker
                .GetProductToExcludePerUserIdByIdAsync(id) ??
                    throw new NotFoundProductToExcludePerUserIdException($"ProductToExcludePerUserId with id {id} not found.");

            await ValidateStorageProductToExcludePerUserIdAsync(maybeProductToExcludePerUserId, id);

            return await this.apiBroker
                .DeleteProductToExcludePerUserIdByIdAsync(id);
        });
}

