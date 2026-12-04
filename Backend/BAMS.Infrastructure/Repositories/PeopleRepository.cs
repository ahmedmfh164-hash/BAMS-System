using BAMS.Infrastructure.Data;
using BAMS.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using BAMS.Application.Interfaces.Repositories;

namespace BAMS.Infrastructure.Repositories
{
    public class PeopleRepository : IPeopleRepository
    {
        private readonly BAMSDbContext _context;
        public PeopleRepository(BAMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<Person>> GetAllPersonAsync()
        {
            var peopleList = await _context.People.ToListAsync();
            return peopleList;
        }
        public async Task<Person> GetPersonByIdAsync(int personId)
        {
            var people = await _context.People.FindAsync(personId);
            return people;
        }

        public async Task<Person> AddPersonAsync(Person person)
        {
            var isFound = await _context.People.AnyAsync(p => p.Email == person.Email||p.PhoneNumber == person.PhoneNumber);
            if (isFound)
            {
                throw new Exception($"isFound with email or phone number already exists.");
            }

            _context.People.Add(person);
            await _context.SaveChangesAsync();
            return person;
        }

        public async Task<bool> UpdatePersonAsync(Person updatedPerson)
        {
              var person = await _context.People.FindAsync(updatedPerson.PersonId);
            if (person == null)
            {
                return false;
            }

            person.FirstName = updatedPerson.FirstName;
            person.LastName = updatedPerson.LastName;
            person.Email = updatedPerson.Email;
            person.PhoneNumber = updatedPerson.PhoneNumber;
            person.Address = updatedPerson.Address;

           int rowsAffected= await _context.SaveChangesAsync();
            return rowsAffected>0;
        }

        public async Task<bool> DeletePersonAsync(int personId)
        {
            var person = await _context.People.FindAsync(personId);
            if (person == null)
            {
                return false;
            }
            _context.People.Remove(person);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsPersonExistAsync(int personId)
        {
            var isExist = await _context.People.AnyAsync(p => p.PersonId == personId);
            return isExist ;
        }


        public async Task<bool> IsPersonExistAsync(string firstName, string lastName)
        {
            var isExist = await _context.People.Where(p => p.FirstName == firstName && p.LastName == lastName).AnyAsync();
            return isExist;
        }

        public async Task<bool> IsPersonExistAsync(string email)
        {
            var isExist = await _context.People.AnyAsync(p => p.Email == email);
            return isExist;
        }

        public async Task<List<Person>> SearchPersonAsync(string searchTerm)
        {
            var peopleList = await _context.People
                .Where(p => p.FirstName.Contains(searchTerm) || p.LastName.Contains(searchTerm))
                .ToListAsync();
            return peopleList;
        }

      

    }
}
