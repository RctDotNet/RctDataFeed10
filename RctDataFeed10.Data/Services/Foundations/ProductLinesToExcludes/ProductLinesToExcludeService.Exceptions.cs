// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Data.Models.Foundations.ProductLinesToExcludes;
using RctDataFeed10.Data.Models.Foundations.ProductLinesToExcludes.Exceptions;

using Xeptions;

namespace RctDataFeed10.Data.Services.Foundations.ProductLinesToExcludes;

public partial class ProductLinesToExcludeService
{
    private delegate ValueTask<ProductLinesToExclude> ReturningProductLinesToExcludeFunction();
    private delegate ValueTask<IQueryable<ProductLinesToExclude>> ReturningProductLinesToExcludesFunction();

    private async ValueTask<ProductLinesToExclude> TryCatch(ReturningProductLinesToExcludeFunction returningProductLinesToExcludeFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningProductLinesToExcludeFunction();
        }
        catch (NullProductLinesToExcludeException nullProductLinesToExcludeException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullProductLinesToExcludeException);
        }
        catch (InvalidProductLinesToExcludeException invalidProductLinesToExcludeException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidProductLinesToExcludeException);
        }
        catch (NotFoundProductLinesToExcludeException notFoundProductLinesToExcludeException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundProductLinesToExcludeException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageProductLinesToExcludeException = new FailedStorageProductLinesToExcludeException(
                message: "Failed rctDataFeedProductLinesToExclude storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageProductLinesToExcludeException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsProductLinesToExcludeException =
                new AlreadyExistsProductLinesToExcludeException(
                    message: "ProductLinesToExclude already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsProductLinesToExcludeException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedProductLinesToExcludeException(
                    message: "Locked rctDataFeedProductLinesToExclude record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationProductLinesToExcludeException =
                new FailedOperationProductLinesToExcludeException(
                    message: "Failed operation rctDataFeedProductLinesToExclude  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationProductLinesToExcludeException);
        }
        catch (Exception exception)
        {
            var failedServiceProductLinesToExcludeException =
                new FailedServiceProductLinesToExcludeException(
                    message: "Failed service rctDataFeedProductLinesToExclude error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceProductLinesToExcludeException);
        }
    }

    private async ValueTask<IQueryable<ProductLinesToExclude>> TryCatch(ReturningProductLinesToExcludesFunction returningProductLinesToExcludesFunction)
    {
        try
        {
            return await returningProductLinesToExcludesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageProductLinesToExcludeException = new FailedStorageProductLinesToExcludeException(
                message: "Failed rctDataFeedProductLinesToExclude storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageProductLinesToExcludeException);
        }
        catch (Exception exception)
        {
            var failedServiceProductLinesToExcludeException =
                new FailedServiceProductLinesToExcludeException(
                    message: "Failed service rctDataFeedProductLinesToExclude error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceProductLinesToExcludeException);
        }
    }

    private async ValueTask<ProductLinesToExcludeValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var rctDataFeedProductLinesToExcludeValidationException = new ProductLinesToExcludeValidationException(
            message: "ProductLinesToExclude validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(rctDataFeedProductLinesToExcludeValidationException);

        return rctDataFeedProductLinesToExcludeValidationException;
    }

    private async ValueTask<ProductLinesToExcludeDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var rctDataFeedProductLinesToExcludeDependencyException = new ProductLinesToExcludeDependencyException(
            message: "ProductLinesToExclude dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(rctDataFeedProductLinesToExcludeDependencyException);

        return rctDataFeedProductLinesToExcludeDependencyException;
    }

    private async ValueTask<ProductLinesToExcludeDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var rctDataFeedProductLinesToExcludeDependencyValidationException = new ProductLinesToExcludeDependencyValidationException(
            message: "ProductLinesToExclude dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(rctDataFeedProductLinesToExcludeDependencyValidationException);

        return rctDataFeedProductLinesToExcludeDependencyValidationException;
    }

    private async ValueTask<ProductLinesToExcludeDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var rctDataFeedProductLinesToExcludeDependencyException = new ProductLinesToExcludeDependencyException(
            message: "ProductLinesToExclude dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(rctDataFeedProductLinesToExcludeDependencyException);

        return rctDataFeedProductLinesToExcludeDependencyException;
    }

    private async ValueTask<ProductLinesToExcludeServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var rctDataFeedProductLinesToExcludeServiceException = new ProductLinesToExcludeServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(rctDataFeedProductLinesToExcludeServiceException);

        return rctDataFeedProductLinesToExcludeServiceException;
    }
}