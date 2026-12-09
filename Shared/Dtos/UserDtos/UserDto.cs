using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos.UserDtos
{
    public class UserInfoDto
    {
        public Guid UserId { get; set; }
        public string Username { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public Guid? EstateId { get; set; }

        public string? EstateName { get; set; }

        public Role Role { get; set; }

    }

    public class UserRegistrationDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UserMeDto
    {
        public Guid UserId { get; set; }
        public string Username { get; set; }

        public string Email { get; set; }

        public Role Role { get; set; }

        public Guid? EstateId { get; set; }

        public string? EstateName { get; set; }


    }


    public class UserUpdateDto
    {
        public Guid Id { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
    }

    public class RoleUpdateDto
    {
        public Guid UserId { get; set; }
        public Role Role { get; set; }
    }
}
