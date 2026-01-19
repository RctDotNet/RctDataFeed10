// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Pillars;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<Pillar> PostPillarAsync(Pillar pillar);
        ValueTask<List<Pillar>> GetAllPillarsAsync();
        ValueTask<Pillar> GetPillarByIdAsync(Guid pillarId);
        ValueTask<Pillar> PutPillarAsync(Pillar pillar);
        ValueTask<Pillar> DeletePillarByIdAsync(Guid pillarId);
    }
}
