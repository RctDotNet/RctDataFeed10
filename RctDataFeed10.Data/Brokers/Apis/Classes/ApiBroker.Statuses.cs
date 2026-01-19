// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Statuses;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string StatusesRelativeUrl = "api/statuses";

        public async ValueTask<Status> PostStatusAsync(Status status) =>
            await this.PostAsync(StatusesRelativeUrl, status);

        public async ValueTask<List<Status>> GetAllStatusesAsync() =>
            await this.GetAsync<List<Status>>(StatusesRelativeUrl);

        public async ValueTask<Status> GetStatusByIdAsync(Guid statusId) =>
            await this.GetAsync<Status>($"{StatusesRelativeUrl}/{statusId}");

        public async ValueTask<Status> PutStatusAsync(Status status) =>
            await this.PutAsync(StatusesRelativeUrl, status);

        public async ValueTask<Status> DeleteStatusByIdAsync(Guid statusId) =>
            await this.DeleteAsync<Status>($"{StatusesRelativeUrl}/{statusId}");
    }
}
