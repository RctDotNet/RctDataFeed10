// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Statuses;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<Status> PostStatusAsync(Status status);
        ValueTask<List<Status>> GetAllStatusesAsync();
        ValueTask<Status> GetStatusByIdAsync(Guid statusId);
        ValueTask<Status> PutStatusAsync(Status status);
        ValueTask<Status> DeleteStatusByIdAsync(Guid statusId);
    }
}
