
using BAMS.Application.DTOs.Requests.People;
using BAMS.Application.DTOs.Responses;
using BAMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BAMS.API.Controllers
{
    [Route("api/People")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private readonly IPeopleService _people;

        public PeopleController(IPeopleService people)
        {
            _people = people;
        }

        [HttpGet("AllPeople", Name = "GetAllPeopleAsync")]
        [ProducesResponseType(typeof(IEnumerable<PersonResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<PersonResponseDto>>> GetAllPeopleAsync()
        {
            var peopleList = await _people.GetAllPeopleAsync();

            if (peopleList == null || !peopleList.Any())
                return NotFound("No people found.");

            return Ok(peopleList);
        }

        [HttpGet("GetPerson/{PersonId}", Name = "GetPersonByPersonIdAsync")]
        [ProducesResponseType(typeof(PersonResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PersonResponseDto>> GetPersonByPersonIdAsync(
            int PersonId)
        {
            if (PersonId < 1)
                return BadRequest("Invalid PersonId.");

            var person = await _people.GetPersonByIdAsync(PersonId);

            if (person == null)
                return NotFound("Person not found.");

            return Ok(person);
        }

        [HttpPost("AddPerson", Name = "AddPersonAsync")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PersonResponseDto>> AddPersonAsync(
            [FromForm] CreatePersonRequestDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.FirstName) ||
                string.IsNullOrWhiteSpace(dto.LastName) ||
                string.IsNullOrWhiteSpace(dto.Address) ||
                string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                return BadRequest("Required person data is missing or invalid.");
            }

            var result = await _people.AddPersonAsync(dto);

            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpPut("UpdateInfo", Name = "UpdatePersonInfoAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> UpdatePersonInfoAsync(
            [FromForm] UpdatePersonRequestDto updatedPerson)
        {
            if (updatedPerson == null ||
                updatedPerson.PersonId < 1 ||
                string.IsNullOrWhiteSpace(updatedPerson.FirstName) ||
                string.IsNullOrWhiteSpace(updatedPerson.LastName) ||
                string.IsNullOrWhiteSpace(updatedPerson.Address) ||
                string.IsNullOrWhiteSpace(updatedPerson.PhoneNumber))
            {
                return BadRequest("Required person data is missing or invalid.");
            }

            var person = await _people.GetPersonByIdAsync(
                updatedPerson.PersonId);

            if (person == null)
                return NotFound("This person is not found.");

            if (!string.IsNullOrWhiteSpace(updatedPerson.Email) &&
                !string.Equals(
                    person.Email,
                    updatedPerson.Email,
                    StringComparison.OrdinalIgnoreCase) &&
                await _people.IsPersonExistAsync(updatedPerson.Email))
            {
                return BadRequest(
                    "This email is already in use. Choose another email.");
            }

            var updated = await _people.UpdatePersonAsync(updatedPerson);

            if (!updated)
                return NotFound("Person not found.");

            return Ok("Person updated successfully.");
        }

        [HttpDelete("Delete/{PersonId}", Name = "DeletePersonAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeletePersonAsync(int PersonId)
        {
            if (PersonId < 1)
                return BadRequest("Invalid PersonId.");

            var deleted = await _people.DeletePersonAsync(PersonId);

            if (!deleted)
                return NotFound("This person is not found.");

            return Ok("Person deleted successfully.");
        }

        [HttpGet("SearchPerson", Name = "SearchPersonAsync")]
        [ProducesResponseType(typeof(IEnumerable<PersonResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<PersonResponseDto>>> SearchPersonAsync(
            [FromQuery] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return BadRequest("Search term is required.");

            var peopleList = await _people.SearchPersonAsync(searchTerm);

            if (peopleList == null || !peopleList.Any())
                return NotFound("No people found.");

            return Ok(peopleList);
        }

        [HttpGet("exist/{PersonId}", Name = "IsPersonExistByIdAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> IsPersonExistByIdAsync(int PersonId)
        {
            if (PersonId < 1)
                return BadRequest("Invalid PersonId.");

            var isFound = await _people.IsPersonExistAsync(PersonId);

            if (!isFound)
                return NotFound("Person not found.");

            return Ok(true);
        }

        [HttpGet("exists/{email}", Name = "IsPersonExistByEmailAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> IsPersonExistByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email is required.");

            var isFound = await _people.IsPersonExistAsync(email);

            if (!isFound)
                return NotFound("Person not found.");

            return Ok(true);
        }

        [HttpGet("exists/{firstName},{lastName}", Name = "IsPersonExistByNameAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> IsPersonExistByNameAsync(
            string firstName,
            string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName))
            {
                return BadRequest(
                    "First name and last name are required.");
            }

            var isFound = await _people.IsPersonExistAsync(
                firstName, lastName);

            if (!isFound)
                return NotFound("Person not found.");

            return Ok(true);
        }
    }
}
