// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Pillars;

namespace RctDataFeed10.Data.Services.Foundations.Pillars;

public partial interface IPillarService
{
    ValueTask<Pillar> AddPillarAsync(Pillar pillar);
    ValueTask<Pillar> GetPillarByIdAsync(Guid id);
    ValueTask<IQueryable<Pillar>> GetAllPillarsAsync();
    ValueTask<Pillar> ModifyPillarAsync(Pillar pillar);
    ValueTask<Pillar> RemovePillarByIdAsync(Guid id);
}
