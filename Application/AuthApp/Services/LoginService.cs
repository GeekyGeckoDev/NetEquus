using Application.AuthApp;
using Application.AuthApp.Exceptions;
using Application.AuthApp.IServices;
using Application.IRepos;
using Application.UserApp.IServices;
using Shared.Dtos.AuthDtos;
using Shared.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.AuthApp.Services
{

    public class LogInService : ILogInService
    {
        private readonly IUserGetService _userGetService;

        private readonly IPasswordHasherService _passwordHasherService;

        private readonly IJWTService _jWTService;

        private readonly IUnitOfWork _unitOfWork;

        public LogInService(IUserGetService userGetService, IPasswordHasherService passwordHasherService, IJWTService jWTService, IUnitOfWork unitOfWork)
        {
            _userGetService = userGetService;
            _passwordHasherService = passwordHasherService;
            _jWTService = jWTService;
            _unitOfWork = unitOfWork;
        }

        public async Task<TokenResponseDto> ValidateUserAsync(LoginDto loginDto)
        {

            var user = await _userGetService.GetUserByEmailAsync(loginDto.Email);

            // Failed logins
            if (user == null)
            {
                throw new LoginException("Wrong email or password");
            }


            return await _jWTService.CreateUserTokenResponse(user);

        }

        public async Task<TokenResponseDto?> RefreshAsync(string refreshToken)
        {
            var user = await _userGetService.GetUserByRefreshTokenAsync(refreshToken);

            if (user == null ||
                user.RefreshToken != refreshToken ||
                user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return null;
            }

            return await _jWTService.CreateUserTokenResponse(user);
        }
    }
}
