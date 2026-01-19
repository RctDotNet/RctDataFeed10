// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.ProductLines;
using RctDataFeed10.Data.Models.Foundations.ProductLines.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.ProductLines;

public partial class ProductLineService : IProductLineService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ProductLineService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<ProductLine> AddProductLineAsync(ProductLine productLine) =>
        TryCatch(async () =>
        {
            await ValidateProductLineOnAddAsync(productLine);
            return await this.apiBroker.PostProductLineAsync(productLine);

        });

    public ValueTask<ProductLine> GetProductLineByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductLine? maybeProductLine = await this.apiBroker
                .GetProductLineByIdAsync(id);

            if (maybeProductLine is null)
            {
                throw new NotFoundProductLineException($"ProductLine with id {id} not found.");
            }

            await ValidateStorageProductLineAsync(maybeProductLine, id);

            return maybeProductLine;
        });

    public ValueTask<IQueryable<ProductLine>> GetAllProductLinesAsync() =>
        TryCatch(async () =>
        {
            List<ProductLine> productLines = await this.apiBroker.GetAllProductLinesAsync();
            return productLines.AsQueryable();
        });

    public ValueTask<ProductLine> ModifyProductLineAsync(ProductLine productLine) =>
        TryCatch(async () =>
        {
            await ValidateProductLineOnModifyAsync(productLine);

            ProductLine? maybeProductLine =
                await this.apiBroker.GetProductLineByIdAsync(productLine.Id);

            if (maybeProductLine is null)
            {
                throw new NotFoundProductLineException($"ProductLine with id {productLine.Id} not found.");
            }

            await ValidateStorageProductLineAsync(maybeProductLine, productLine.Id);
            await ValidateAgainstStorageProductLineOnModifyAsync(inputProductLine: productLine, storageProductLine: maybeProductLine);

            return await this.apiBroker.PutProductLineAsync(productLine);
        });

    public ValueTask<ProductLine> RemoveProductLineByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductLine? maybeProductLine = await this.apiBroker
                .GetProductLineByIdAsync(id);

            if (maybeProductLine is null)
            {
                throw new NotFoundProductLineException($"ProductLine with id {id} not found.");
            }

            await ValidateStorageProductLineAsync(maybeProductLine, id);

            return await this.apiBroker
                .DeleteProductLineByIdAsync(id);
        });
}

