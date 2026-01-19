// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Foundations.People;
using RctDataFeed10.Data.Models.Foundations.People.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.People;

public partial class PersonService : IPersonService
{
    private readonly IApiBroker apiBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public PersonService(
        IApiBroker apiBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.apiBroker = apiBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Person> AddPersonAsync(Person person) =>
        TryCatch(async () =>
        {
            await ValidatePersonOnAddAsync(person);
            return await this.apiBroker.PostPersonAsync(person);

        });

    public ValueTask<Person> GetPersonByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Person? maybePerson = await this.apiBroker
                .GetPersonByIdAsync(id);

            if (maybePerson is null)
            {
                throw new NotFoundPersonException($"Person with id {id} not found.");
            }

            await ValidateStoragePersonAsync(maybePerson, id);

            return maybePerson;
        });

    public ValueTask<IQueryable<Person>> GetAllPeopleAsync() =>
        TryCatch(async () =>
        {
            List<Person> persons = await this.apiBroker.GetAllPeopleAsync();
            return persons.AsQueryable();
        });

    public ValueTask<Person> ModifyPersonAsync(Person person) =>
        TryCatch(async () =>
        {
            await ValidatePersonOnModifyAsync(person);

            Person? maybePerson =
                await this.apiBroker.GetPersonByIdAsync(person.Id);

            if (maybePerson is null)
            {
                throw new NotFoundPersonException($"Person with id {person.Id} not found.");
            }

            await ValidateStoragePersonAsync(maybePerson, person.Id);
            await ValidateAgainstStoragePersonOnModifyAsync(inputPerson: person, storagePerson: maybePerson);

            return await this.apiBroker.PutPersonAsync(person);
        });

    public ValueTask<Person> RemovePersonByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Person? maybePerson = await this.apiBroker
                .GetPersonByIdAsync(id);

            if (maybePerson is null)
            {
                throw new NotFoundPersonException($"Person with id {id} not found.");
            }

            await ValidateStoragePersonAsync(maybePerson, id);

            return await this.apiBroker
                .DeletePersonByIdAsync(id);
        });
}

