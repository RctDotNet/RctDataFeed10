// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.RegisteredUsers;

namespace RctDataFeed10.Data.Services.Foundations.RegisteredUsers;

public partial class RegisteredUserService : IRegisteredUserService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public RegisteredUserService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<RegisteredUser> AddRegisteredUserAsync(RegisteredUser registeredUser) =>
        TryCatch(async () =>
        {
            await ValidateRegisteredUserOnAddAsync(registeredUser);
            return await this.apiBroker.PostRegisteredUserAsync(registeredUser);

        });

    public ValueTask<RegisteredUser> GetRegisteredUserByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIDAsync(id);

            RegisteredUser? maybeRegisteredUser = await this.apiBroker
                .GetRegisteredUserByIdAsync(id);

            await ValidateStorageRegisteredUserAsync(maybeRegisteredUser ??
                throw new NullReferenceException(), id);

            return maybeRegisteredUser!;
        });

    public ValueTask<IQueryable<RegisteredUser>> GetAllRegisteredUsersAsync() =>
        TryCatch(async () =>
        {
            List<RegisteredUser> registeredUsers = await this.apiBroker.GetAllRegisteredUsersAsync();
            return registeredUsers.AsQueryable();
        });

    public ValueTask<RegisteredUser> ModifyRegisteredUserAsync(RegisteredUser registeredUser) =>
        TryCatch(async () =>
        {
            await ValidateRegisteredUserOnModifyAsync(registeredUser);

            RegisteredUser? maybeRegisteredUser =
                await this.apiBroker.GetRegisteredUserByIdAsync(registeredUser.ID);

            await ValidateStorageRegisteredUserAsync(maybeRegisteredUser ?? throw new NullReferenceException(), registeredUser.ID);
            await ValidateAgainstStorageRegisteredUserOnModifyAsync(inputRegisteredUser: registeredUser, storageRegisteredUser: maybeRegisteredUser);

            return await this.apiBroker.PutRegisteredUserAsync(registeredUser);
        });

    public ValueTask<RegisteredUser> RemoveRegisteredUserByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIDAsync(id);

            RegisteredUser? maybeRegisteredUser = await this.apiBroker
                .GetRegisteredUserByIdAsync(id);

            await ValidateStorageRegisteredUserAsync(maybeRegisteredUser ?? throw new NullReferenceException(), id);

            return await this.apiBroker
                .DeleteRegisteredUserByIdAsync(id);
        });
}

