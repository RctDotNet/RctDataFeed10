// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Data.Models.Foundations.DataFeedAdmins;
using RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

using Xeptions;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedAdmins;

public partial class DataFeedAdminService
{
    private delegate ValueTask<DataFeedAdmin> ReturningDataFeedAdminFunction();
    private delegate ValueTask<IQueryable<DataFeedAdmin>> ReturningDataFeedAdminsFunction();

    private async ValueTask<DataFeedAdmin> TryCatch(ReturningDataFeedAdminFunction returningDataFeedAdminFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningDataFeedAdminFunction();
        }
        catch (NullDataFeedAdminException nullDataFeedAdminException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullDataFeedAdminException);
        }
        catch (InvalidDataFeedAdminException invalidDataFeedAdminException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidDataFeedAdminException);
        }
        catch (NotFoundDataFeedAdminException notFoundDataFeedAdminException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundDataFeedAdminException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageDataFeedAdminException = new FailedStorageDataFeedAdminException(
                message: "Failed dataFeedAdmin storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageDataFeedAdminException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsDataFeedAdminException =
                new AlreadyExistsDataFeedAdminException(
                    message: "DataFeedAdmin already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsDataFeedAdminException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedDataFeedAdminException(
                    message: "Locked dataFeedAdmin record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationDataFeedAdminException =
                new FailedOperationDataFeedAdminException(
                    message: "Failed operation dataFeedAdmin  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationDataFeedAdminException);
        }
        catch (Exception exception)
        {
            var failedServiceDataFeedAdminException =
                new FailedServiceDataFeedAdminException(
                    message: "Failed service dataFeedAdmin error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceDataFeedAdminException);
        }
    }

    private async ValueTask<IQueryable<DataFeedAdmin>> TryCatch(ReturningDataFeedAdminsFunction returningDataFeedAdminsFunction)
    {
        try
        {
            return await returningDataFeedAdminsFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageDataFeedAdminException = new FailedStorageDataFeedAdminException(
                message: "Failed dataFeedAdmin storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageDataFeedAdminException);
        }
        catch (Exception exception)
        {
            var failedServiceDataFeedAdminException =
                new FailedServiceDataFeedAdminException(
                    message: "Failed service dataFeedAdmin error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceDataFeedAdminException);
        }
    }

    private async ValueTask<DataFeedAdminValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var dataFeedAdminValidationException = new DataFeedAdminValidationException(
            message: "DataFeedAdmin validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedAdminValidationException);

        return dataFeedAdminValidationException;
    }

    private async ValueTask<DataFeedAdminDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var dataFeedAdminDependencyException = new DataFeedAdminDependencyException(
            message: "DataFeedAdmin dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(dataFeedAdminDependencyException);

        return dataFeedAdminDependencyException;
    }

    private async ValueTask<DataFeedAdminDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var dataFeedAdminDependencyValidationException = new DataFeedAdminDependencyValidationException(
            message: "DataFeedAdmin dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedAdminDependencyValidationException);

        return dataFeedAdminDependencyValidationException;
    }

    private async ValueTask<DataFeedAdminDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var dataFeedAdminDependencyException = new DataFeedAdminDependencyException(
            message: "DataFeedAdmin dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedAdminDependencyException);

        return dataFeedAdminDependencyException;
    }

    private async ValueTask<DataFeedAdminServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var dataFeedAdminServiceException = new DataFeedAdminServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedAdminServiceException);

        return dataFeedAdminServiceException;
    }
}