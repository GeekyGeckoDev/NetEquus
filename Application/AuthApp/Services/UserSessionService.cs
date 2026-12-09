using Application.AuthApp.IServices;
using Application.UserApp.IServices;
using Shared.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.AuthApp.Services
{
    public class UserSessionService : IUserSessionService
    {
        private readonly IUserGetService _userGetService;

        public UserSessionService(IUserGetService userGetService)
        {
            _userGetService = userGetService;

        }

        public async Task<UserMeDto?> BuildUserSessionAsync(Guid userId)
        {
            var user = await _userGetService.GetUserByIdAsync(userId);
            if (user == null) return null;

            return new UserMeDto
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email, 
                Role = user.Role
            };
        }
    }
}
