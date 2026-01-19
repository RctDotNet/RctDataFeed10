// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Data.Models.Foundations.DataFeedUsers;
using RctDataFeed10.Data.Models.Foundations.DataFeedUsers.Exceptions;

using Xeptions;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedUsers;

public partial class DataFeedUserService
{
    private delegate ValueTask<DataFeedUser> ReturningDataFeedUserFunction();
    private delegate ValueTask<IQueryable<DataFeedUser>> ReturningDataFeedUsersFunction();

    private async ValueTask<DataFeedUser> TryCatch(ReturningDataFeedUserFunction returningDataFeedUserFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningDataFeedUserFunction();
        }
        catch (NullDataFeedUserException nullDataFeedUserException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullDataFeedUserException);
        }
        catch (InvalidDataFeedUserException invalidDataFeedUserException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidDataFeedUserException);
        }
        catch (NotFoundDataFeedUserException notFoundDataFeedUserException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundDataFeedUserException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageDataFeedUserException = new FailedStorageDataFeedUserException(
                message: "Failed dataFeedUser storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageDataFeedUserException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsDataFeedUserException =
                new AlreadyExistsDataFeedUserException(
                    message: "DataFeedUser already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsDataFeedUserException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedDataFeedUserException(
                    message: "Locked dataFeedUser record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationDataFeedUserException =
                new FailedOperationDataFeedUserException(
                    message: "Failed operation dataFeedUser  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationDataFeedUserException);
        }
        catch (Exception exception)
        {
            var failedServiceDataFeedUserException =
                new FailedServiceDataFeedUserException(
                    message: "Failed service dataFeedUser error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceDataFeedUserException);
        }
    }

    private async ValueTask<IQueryable<DataFeedUser>> TryCatch(ReturningDataFeedUsersFunction returningDataFeedUsersFunction)
    {
        try
        {
            return await returningDataFeedUsersFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageDataFeedUserException = new FailedStorageDataFeedUserException(
                message: "Failed dataFeedUser storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageDataFeedUserException);
        }
        catch (Exception exception)
        {
            var failedServiceDataFeedUserException =
                new FailedServiceDataFeedUserException(
                    message: "Failed service dataFeedUser error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceDataFeedUserException);
        }
    }

    private async ValueTask<DataFeedUserValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var dataFeedUserValidationException = new DataFeedUserValidationException(
            message: "DataFeedUser validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedUserValidationException);

        return dataFeedUserValidationException;
    }

    private async ValueTask<DataFeedUserDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var dataFeedUserDependencyException = new DataFeedUserDependencyException(
            message: "DataFeedUser dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(dataFeedUserDependencyException);

        return dataFeedUserDependencyException;
    }

    private async ValueTask<DataFeedUserDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var dataFeedUserDependencyValidationException = new DataFeedUserDependencyValidationException(
            message: "DataFeedUser dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedUserDependencyValidationException);

        return dataFeedUserDependencyValidationException;
    }

    private async ValueTask<DataFeedUserDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var dataFeedUserDependencyException = new DataFeedUserDependencyException(
            message: "DataFeedUser dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedUserDependencyException);

        return dataFeedUserDependencyException;
    }

    private async ValueTask<DataFeedUserServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var dataFeedUserServiceException = new DataFeedUserServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(dataFeedUserServiceException);

        return dataFeedUserServiceException;
    }
}