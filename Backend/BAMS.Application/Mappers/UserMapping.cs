using BAMS.Application.DTOs.Requests.Users;
using BAMS.Application.DTOs.Responses;
using BAMS.Domain.Entites;
using BAMS.Domain;

namespace BAMS.Application.Mappers
{
    public static class UserMapping
    {
        public static User ToEntity(this CreateUserRequestDto createUserRequestDto)
        {
            return new User
            {
                UserName = createUserRequestDto.UserName,
                PasswordHash = PasswordHasher.Hash(createUserRequestDto.Password),
                PersonId = createUserRequestDto.PersonId,
                RoleId = createUserRequestDto.RoleId,
                Status = createUserRequestDto.Status
            };
        }

        public static User ToEntity(this UpdateUserRequestDto updateUserRequestDto)
        {
            return new User
            {
                UserId = updateUserRequestDto.UserId,
                UserName = updateUserRequestDto.UserName,
                PasswordHash = PasswordHasher.Hash(updateUserRequestDto.Password),
                RoleId = updateUserRequestDto.RoleId,
                Status = updateUserRequestDto.Status
            };
        }

        public static UserResponseDto ToResponseDto(this User user)
        {
            return new UserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                PasswordHash = user.PasswordHash,
                PersonId = user.PersonId,
                RoleId = user.RoleId,
                Status = user.Status
            };
        }


    }
}
