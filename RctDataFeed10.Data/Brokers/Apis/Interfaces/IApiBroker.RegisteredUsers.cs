// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.RegisteredUsers;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<RegisteredUser> PostRegisteredUserAsync(RegisteredUser registeredUser);
        ValueTask<List<RegisteredUser>> GetAllRegisteredUsersAsync();
        ValueTask<RegisteredUser> GetRegisteredUserByIdAsync(Guid registeredUserId);
        ValueTask<RegisteredUser> PutRegisteredUserAsync(RegisteredUser registeredUser);
        ValueTask<RegisteredUser> DeleteRegisteredUserByIdAsync(Guid registeredUserId);
    }
}
