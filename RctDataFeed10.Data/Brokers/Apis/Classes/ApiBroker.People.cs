// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.People;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string PeopleRelativeUrl = "api/people";

        public async ValueTask<Person> PostPersonAsync(Person person) =>
            await this.PostAsync(PeopleRelativeUrl, person);

        public async ValueTask<List<Person>> GetAllPeopleAsync() =>
            await this.GetAsync<List<Person>>(PeopleRelativeUrl);

        public async ValueTask<Person> GetPersonByIdAsync(Guid personId) =>
            await this.GetAsync<Person>($"{PeopleRelativeUrl}/{personId}");

        public async ValueTask<Person> PutPersonAsync(Person person) =>
            await this.PutAsync(PeopleRelativeUrl, person);

        public async ValueTask<Person> DeletePersonByIdAsync(Guid personId) =>
            await this.DeleteAsync<Person>($"{PeopleRelativeUrl}/{personId}");
    }
}
