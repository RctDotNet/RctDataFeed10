// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.People;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<Person> PostPersonAsync(Person person);
        ValueTask<List<Person>> GetAllPeopleAsync();
        ValueTask<Person> GetPersonByIdAsync(Guid personId);
        ValueTask<Person> PutPersonAsync(Person person);
        ValueTask<Person> DeletePersonByIdAsync(Guid personId);
    }
}
