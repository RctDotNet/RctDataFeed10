// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Views;

namespace RctDataFeed10.Data.Services.Views;

public partial class RegisteredUserViewService : IRegisteredUserViewService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public RegisteredUserViewService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public async ValueTask<List<RegisteredUserView>> GetAllRegisteredUsersViewAsync()
    {
        try
        {
            return await this.apiBroker.GetAllRegisteredUsersViewAsync();
        }
        catch (Exception ex)
        {
            await this.loggingBroker.LogErrorAsync(ex);
            return new List<RegisteredUserView>();
        }
    }

    public async ValueTask<RegisteredUserView?> GetRegisteredUserViewByIdAsync(Guid ID)
    {
        try
        {
            return await this.apiBroker.GetRegisteredUserViewByIdAsync(ID);
        }
        catch (Exception ex)
        {
            await this.loggingBroker.LogErrorAsync(ex);
            return null;
        }
    }

    public async ValueTask<RegisteredUserView?> GetRegisteredUserViewByAccountNumberAsync(string accountNumber)
    {
        try
        {
            return await this.apiBroker.GetRegisteredUserViewByAccountNumberAsync(accountNumber);
        }
        catch (Exception ex)
        {
            await this.loggingBroker.LogErrorAsync(ex);
            return null;
        }
    }
}

