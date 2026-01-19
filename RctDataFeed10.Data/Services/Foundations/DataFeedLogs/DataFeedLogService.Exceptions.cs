// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Data.Models.Foundations.DataFeedLogs;
using RctDataFeed10.Data.Models.Foundations.DataFeedLogs.Exceptions;

using Xeptions;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedLogs;

public partial class DataFeedLogService
{
    private delegate ValueTask<DataFeedLog> ReturningDataFeedLogFunction();
    private delegate ValueTask<IQueryable<DataFeedLog>> ReturningDataFeedLogsFunction();

    private async ValueTask<DataFeedLog> TryCatch(ReturningDataFeedLogFunction returningDataFeedLogFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningDataFeedLogFunction();
        }
        catch (NullDataFeedLogException nullDataFeedLogException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullDataFeedLogException);
        }
        catch (InvalidDataFeedLogException invalidDataFeedLogException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidDataFeedLogException);
        }
        catch (NotFoundDataFeedLogException notFoundDataFeedLogException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundDataFeedLogException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageDataFeedLogException = new FailedStorageDataFeedLogException(
                message: "Failed dataFeedLog storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageDataFeedLogException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsDataFeedLogException =
                new AlreadyExistsDataFeedLogException(
                    message: "DataFeedLog already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsDataFeedLogException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedDataFeedLogException(
                    message: "Locked dataFeedLog record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationDataFeedLogException =
                new FailedOperationDataFeedLogException(
                    message: "Failed operation dataFeedLog  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationDataFeedLogException);
        }
        catch (Exception exception)
        {
            var failedServiceDataFeedLogException =
                new FailedServiceDataFeedLogException(
                    message: "Failed service dataFeedLog error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceDataFeedLogException);
        }
    }

    private async ValueTask<IQueryable<DataFeedLog>> TryCatch(ReturningDataFeedLogsFunction returningDataFeedLogsFunction)
    {
        try
        {
            return await returningDataFeedLogsFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageDataFeedLogException = new FailedStorageDataFeedLogException(
                message: "Failed dataFeedLog storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageDataFeedLogException);
        }
        catch (Exception exception)
        {
            var failedServiceDataFeedLogException =
                new FailedServiceDataFeedLogException(
                    message: "Failed service dataFeedLog error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceDataFeedLogException);
        }
    }

    private async ValueTask<DataFeedLogValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var dataFeedLogValidationException = new DataFeedLogValidationException(
            message: "DataFeedLog validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedLogValidationException);

        return dataFeedLogValidationException;
    }

    private async ValueTask<DataFeedLogDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var dataFeedLogDependencyException = new DataFeedLogDependencyException(
            message: "DataFeedLog dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(dataFeedLogDependencyException);

        return dataFeedLogDependencyException;
    }

    private async ValueTask<DataFeedLogDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var dataFeedLogDependencyValidationException = new DataFeedLogDependencyValidationException(
            message: "DataFeedLog dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedLogDependencyValidationException);

        return dataFeedLogDependencyValidationException;
    }

    private async ValueTask<DataFeedLogDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var dataFeedLogDependencyException = new DataFeedLogDependencyException(
            message: "DataFeedLog dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedLogDependencyException);

        return dataFeedLogDependencyException;
    }

    private async ValueTask<DataFeedLogServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var dataFeedLogServiceException = new DataFeedLogServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedLogServiceException);

        return dataFeedLogServiceException;
    }
}