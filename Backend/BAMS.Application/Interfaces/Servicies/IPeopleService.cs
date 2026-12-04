
using BAMS.Application.DTOs.Requests.People;
using BAMS.Application.DTOs.Responses;

namespace BAMS.Application.Interfaces.Services
{
    public interface IPeopleService
    {
        public Task<List<PersonResponseDto>> GetAllPeopleAsync();
        public Task<PersonResponseDto?> GetPersonByIdAsync(int personId);
        public Task<PersonResponseDto> AddPersonAsync(CreatePersonRequestDto person);
        public Task<bool> UpdatePersonAsync(UpdatePersonRequestDto updatedPerson);
        public Task<bool> DeletePersonAsync(int personId);
        public Task<bool> IsPersonExistAsync(int personId);
        public Task<bool> IsPersonExistAsync(string firstName, string lastName);
        public Task<bool> IsPersonExistAsync(string email);
        public Task<List<PersonResponseDto>> SearchPersonAsync(string searchTerm);
    }
}
