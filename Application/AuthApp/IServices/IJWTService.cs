using Domain.Entities;
using Shared.Requests;
using Shared.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.AuthApp.IServices
{
    public interface IJWTService
    {
        Task<TokenResponseDto> CreateUserTokenResponse(User user);

        Task<TokenResponseDto?> RefreshTokensAsync(RefreshTokenRequestDto request);
    }
}
