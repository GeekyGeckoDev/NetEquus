using Shared.Dtos.AuthDtos;
using Shared.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.AuthApp.IServices
{
    public interface ILogInService
    {
        Task<TokenResponseDto> ValidateUserAsync(LoginDto loginDto);

        Task<TokenResponseDto?> RefreshAsync(string refreshToken);
    }
}
