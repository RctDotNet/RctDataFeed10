// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedUsers;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<DataFeedUser> PostDataFeedUserAsync(DataFeedUser dataFeedUser);
        ValueTask<List<DataFeedUser>> GetAllDataFeedUsersAsync();
        ValueTask<DataFeedUser> GetDataFeedUserByIdAsync(Guid dataFeedUserId);
        ValueTask<DataFeedUser> PutDataFeedUserAsync(DataFeedUser dataFeedUser);
        ValueTask<DataFeedUser> DeleteDataFeedUserByIdAsync(Guid dataFeedUserId);
    }
}
