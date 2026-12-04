
using BAMS.Domain.Entites;
using BAMS.Application.Interfaces.Repositories;
using BAMS.Application.Interfaces.Services;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Mappers;
using BAMS.Application.DTOs.Requests.People;

namespace BAMS.Application.Services
{
    public class PeopleService : IPeopleService
    {
        private readonly IPeopleRepository _peopleRepository;

        public PeopleService(IPeopleRepository peopleRepository)
        {
            _peopleRepository = peopleRepository;
        }

        public async Task<List<PersonResponseDto>> GetAllPeopleAsync()
        {
            var people = await _peopleRepository.GetAllPersonAsync();

            if (people == null)
                return new List<PersonResponseDto>();

            return people
                .Select(p => p.ToResponseDto())
                .ToList();
        }

        public async Task<PersonResponseDto?> GetPersonByIdAsync(int personId)
        {
            var person = await _peopleRepository.GetPersonByIdAsync(personId);

            return person?.ToResponseDto();
        }

        public async Task<PersonResponseDto> AddPersonAsync(
            CreatePersonRequestDto personDto)
        {
            ArgumentNullException.ThrowIfNull(personDto);

            Person addedPerson = await _peopleRepository.AddPersonAsync(
                personDto.ToEntity());

            return addedPerson.ToResponseDto();
        }

        public async Task<bool> UpdatePersonAsync(
            UpdatePersonRequestDto updatedPersonDto)
        {
            ArgumentNullException.ThrowIfNull(updatedPersonDto);

            return await _peopleRepository.UpdatePersonAsync(
                updatedPersonDto.ToEntity());
        }

        public async Task<bool> DeletePersonAsync(int personId)
        {
            return await _peopleRepository.DeletePersonAsync(personId);
        }

        public Task<bool> IsPersonExistAsync(int personId)
        {
            return _peopleRepository.IsPersonExistAsync(personId);
        }

        public Task<bool> IsPersonExistAsync(
            string firstName, string lastName)
        {
            return _peopleRepository.IsPersonExistAsync(
                firstName, lastName);
        }

        public Task<bool> IsPersonExistAsync(string email)
        {
            return _peopleRepository.IsPersonExistAsync(email);
        }

        public async Task<List<PersonResponseDto>> SearchPersonAsync(
            string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<PersonResponseDto>();

            var people = await _peopleRepository.SearchPersonAsync(searchTerm);

            if (people == null)
                return new List<PersonResponseDto>();

            return people
                .Select(p => p.ToResponseDto())
                .ToList();
        }
    }
}
