using BAMS.Application.DTOs.Requests.People;
using BAMS.Application.DTOs.Responses;
using BAMS.Domain.Entites;

namespace BAMS.Application.Mappers
{
    public static class PeopleMapping
    {
        public static Person ToEntity(this CreatePersonRequestDto peopleDTO)
        {
            return new Person
            {
                FirstName = peopleDTO.FirstName,
                LastName = peopleDTO.LastName,
                Email = peopleDTO.Email,
                PhoneNumber = peopleDTO.PhoneNumber,
                Address = peopleDTO.Address
            };
        }

        public static Person ToEntity(this UpdatePersonRequestDto peopleDTO)
        {
            return new Person
            {
                PersonId = peopleDTO.PersonId,
                FirstName = peopleDTO.FirstName,
                LastName = peopleDTO.LastName,
                Email = peopleDTO.Email,
                PhoneNumber = peopleDTO.PhoneNumber,
                Address = peopleDTO.Address
            };
        }

       public static PersonResponseDto ToResponseDto(this Person person)
        {
            return new PersonResponseDto
            {
                PersonId = person.PersonId,
                FirstName = person.FirstName,
                LastName = person.LastName,
                Email = person.Email,
                PhoneNumber = person.PhoneNumber,
                Address = person.Address
            };
        }


    }
}
