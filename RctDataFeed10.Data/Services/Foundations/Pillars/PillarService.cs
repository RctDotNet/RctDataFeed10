// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.Pillars;
using RctDataFeed10.Data.Models.Foundations.Pillars.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.Pillars;

public partial class PillarService : IPillarService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public PillarService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Pillar> AddPillarAsync(Pillar pillar) =>
        TryCatch(async () =>
        {
            await ValidatePillarOnAddAsync(pillar);
            return await this.apiBroker.PostPillarAsync(pillar);

        });

    public ValueTask<Pillar> GetPillarByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Pillar? maybePillar = await this.apiBroker
                .GetPillarByIdAsync(id);

            if (maybePillar is null)
            {
                throw new NotFoundPillarException($"Pillar with id {id} not found.");
            }

            await ValidateStoragePillarAsync(maybePillar, id);

            return maybePillar;
        });

    public ValueTask<IQueryable<Pillar>> GetAllPillarsAsync() =>
        TryCatch(async () =>
        {
            List<Pillar> pillars = await this.apiBroker.GetAllPillarsAsync();
            return pillars.AsQueryable();
        });

    public ValueTask<Pillar> ModifyPillarAsync(Pillar pillar) =>
        TryCatch(async () =>
        {
            await ValidatePillarOnModifyAsync(pillar);

            Pillar? maybePillar =
                await this.apiBroker.GetPillarByIdAsync(pillar.Id);

            if (maybePillar is null)
            {
                throw new NotFoundPillarException($"Pillar with id {pillar.Id} not found.");
            }

            await ValidateStoragePillarAsync(maybePillar, pillar.Id);
            await ValidateAgainstStoragePillarOnModifyAsync(inputPillar: pillar, storagePillar: maybePillar);

            return await this.apiBroker.PutPillarAsync(pillar);
        });

    public ValueTask<Pillar> RemovePillarByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Pillar? maybePillar = await this.apiBroker
                .GetPillarByIdAsync(id);

            if (maybePillar is null)
            {
                throw new NotFoundPillarException($"Pillar with id {id} not found.");
            }

            await ValidateStoragePillarAsync(maybePillar, id);

            return await this.apiBroker
                .DeletePillarByIdAsync(id);
        });
}

