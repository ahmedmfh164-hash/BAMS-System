using BAMS.Domain.Entites;

namespace BAMS.Application.Interfaces.Repositories
{
    public interface IPeopleRepository
    {
        public Task<List<Person>> GetAllPersonAsync();
        public Task<Person> GetPersonByIdAsync(int personId);
        public Task<Person> AddPersonAsync(Person person);
        public Task<bool> UpdatePersonAsync(Person person);
        public Task<bool> DeletePersonAsync(int personId);
        public Task<bool> IsPersonExistAsync(int personId);
        public Task<bool> IsPersonExistAsync(string firstName,string lastName);
        public Task<bool> IsPersonExistAsync(string email);
        public Task<List<Person>> SearchPersonAsync(string searchTerm);
    }
}
