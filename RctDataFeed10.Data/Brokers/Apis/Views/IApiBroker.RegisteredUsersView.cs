// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Views;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<List<RegisteredUserView>> GetAllRegisteredUsersViewAsync();
        ValueTask<RegisteredUserView> GetRegisteredUserViewByIdAsync(Guid registeredUserId);
        ValueTask<RegisteredUserView> GetRegisteredUserViewByAccountNumberAsync(string accountNumber);
    }
}
