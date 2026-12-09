using Shared.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.AuthApp.IServices
{
    public interface IUserSessionService
    {
        Task<UserMeDto?> BuildUserSessionAsync(Guid userId);
    }
}
