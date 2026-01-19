// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedAdmins;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<DataFeedAdmin> PostDataFeedAdminAsync(DataFeedAdmin dataFeedAdmin);
        ValueTask<List<DataFeedAdmin>> GetAllDataFeedAdminsAsync();
        ValueTask<DataFeedAdmin> GetDataFeedAdminByIdAsync(Guid dataFeedAdminId);
        ValueTask<DataFeedAdmin> PutDataFeedAdminAsync(DataFeedAdmin dataFeedAdmin);
        ValueTask<DataFeedAdmin> DeleteDataFeedAdminByIdAsync(Guid dataFeedAdminId);
    }
}
