using Domain.Entities;
using Shared.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers.UserMappers
{
    public static class UserMapper
    {
        public static UserInfoDto ToInfoDto(User entity)
        {
            return new UserInfoDto
            {
                UserId = entity.Id,
                Username = entity.Username,
                Email = entity.Email,
                Password = null,
                Role = entity.Role
            };
        }

        public static User ToEntity(UserInfoDto userDto)
        {
            return new User
            {
                Username = userDto.Username,
                Email = userDto.Email,
                Role = userDto.Role

            };
        }

        public static User ToNewEntity(UserRegistrationDto userRegistrationDto)
        {
            return new User
            {
                Username = userRegistrationDto.Username,
                Email = userRegistrationDto.Email,
                Role = 0


            };
        }

        public static void UpdateEntityFromDto(User user, UserUpdateDto userUpdateDto)
        {
            user.Username = userUpdateDto.Username;
            user.Email = userUpdateDto.Email;
        }

        public static void UpdateRoleFromDto(User user, RoleUpdateDto userRoleUpdateDto)
        {
            user.Role = userRoleUpdateDto.Role;
        }
    }
}
