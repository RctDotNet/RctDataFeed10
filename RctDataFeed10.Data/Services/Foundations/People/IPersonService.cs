// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.People;

namespace RctDataFeed10.Data.Services.Foundations.People;

public partial interface IPersonService
{
    ValueTask<Person> AddPersonAsync(Person person);
    ValueTask<Person> GetPersonByIdAsync(Guid id);
    ValueTask<IQueryable<Person>> GetAllPeopleAsync();
    ValueTask<Person> ModifyPersonAsync(Person person);
    ValueTask<Person> RemovePersonByIdAsync(Guid id);
}
