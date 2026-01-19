// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Pillars;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string PillarsRelativeUrl = "api/pillars";

        public async ValueTask<Pillar> PostPillarAsync(Pillar pillar) =>
            await this.PostAsync(PillarsRelativeUrl, pillar);

        public async ValueTask<List<Pillar>> GetAllPillarsAsync() =>
            await this.GetAsync<List<Pillar>>(PillarsRelativeUrl);

        public async ValueTask<Pillar> GetPillarByIdAsync(Guid pillarId) =>
            await this.GetAsync<Pillar>($"{PillarsRelativeUrl}/{pillarId}");

        public async ValueTask<Pillar> PutPillarAsync(Pillar pillar) =>
            await this.PutAsync(PillarsRelativeUrl, pillar);

        public async ValueTask<Pillar> DeletePillarByIdAsync(Guid pillarId) =>
            await this.DeleteAsync<Pillar>($"{PillarsRelativeUrl}/{pillarId}");
    }
}
