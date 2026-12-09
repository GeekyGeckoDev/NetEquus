using Application.AuthApp.IServices;
using Application.UserApp.IServices;
using Domain.DomainRules;
using Shared.Dtos.UserDtos;
using Shared.Mappers;
using Shared.Mappers.UserMappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UserApp.Services
{
    public class UserManagerService : IUserManagerService
    {
        private readonly IUserCrudService _userCrudService;

        private readonly IPasswordHasherService _passwordHasherService;

        private readonly IValidationManagerService _validationManagerService;

        private readonly IUserGetService _userGetService;

        private readonly IUnitOfWork _unitOfWork;



        public UserManagerService(IUserCrudService userCrudService, IPasswordHasherService passwordHasherService,
            IValidationManagerService validationManagerService, IUserGetService userGetService, IUnitOfWork unitOfWork)
        {
            _userCrudService = userCrudService;
            _passwordHasherService = passwordHasherService;
            _validationManagerService = validationManagerService;
            _userGetService = userGetService;
            _unitOfWork = unitOfWork;


        }

        public async Task<RuleResult> RegisterUserAsync(UserRegistrationDto userRegistrationDto)
        {
            var validationCheck = await _validationManagerService.FinalValidationAsync(userRegistrationDto);

            if (!validationCheck.IsAllowed)
                return validationCheck;


            try
            {
                await _unitOfWork.ExecuteAsync(async () =>
                {
                    var user = UserMapper.ToNewEntity(userRegistrationDto);

                    user.PasswordHash = _passwordHasherService.HashPassword(userRegistrationDto.Password);



                    await _userCrudService.CreateUserAsync(user);
                });

                return RuleResult.Success();
            }

            catch (Exception ex)
            {
                return RuleResult.Fail($"User creation failed: {ex.Message}");
            }

            
        }

        public async Task<List<UserInfoDto>> GetAllUsersAsync ()
        {
            var users = await _userGetService.GetAllUsersAsync();

            List<UserInfoDto> userDtos = new List<UserInfoDto>();

            foreach(var user in users)
            {
                var userDto = UserMapper.ToInfoDto(user);
                userDtos.Add(userDto);
                
            }
            return userDtos;
        }

        public async Task<UserInfoDto> GetUserInfoById(Guid requestingUserId, Guid userId)
        {
            var requestingUser = await _userGetService.GetUserByIdAsync(requestingUserId);

            if(requestingUser == null)
                return null;
            else if (requestingUser.Role != Domain.Enums.Role.Admin && requestingUser.Id != userId)
                return null;

            var user = await _userGetService.GetUserByIdAsync(userId);
            if (user == null)
                return null;
            var userDto = UserMapper.ToInfoDto(user);
            return userDto;
        }

        public async Task<UserInfoDto> GetUserByIdAsync(Guid userId)
        {
            var user = await _userGetService.GetUserByIdAsync(userId);
            if (user == null)
                return null;
            var userDto = UserMapper.ToInfoDto(user);
            return userDto;
        }

        public async Task<RuleResult> UpdateUserRoleAsync(Guid modifyingUserId, Guid userId, RoleUpdateDto roleUpdateDto, CancellationToken cancellationToken)
        { 
            var modifyingUser = await _userGetService.GetUserByIdAsync(modifyingUserId);

            if(modifyingUser == null)
                return RuleResult.Fail("Modifying user not found");

            else if (modifyingUser.Role != Domain.Enums.Role.Admin)
                return RuleResult.Fail("Only Admin users can modify user roles");

            else if (modifyingUserId == userId)
                return RuleResult.Fail("You cannot modify your own role");

            else
            {
                try
                {
                    await _unitOfWork.ExecuteAsync(async () =>
                    {
                        var user = await _userGetService.GetUserByIdAsync(userId) ?? throw new Exception("User not found");

                        UserMapper.UpdateRoleFromDto(user, roleUpdateDto);

                        await _userCrudService.UpdateUserAsync(user);
                    });
                    return RuleResult.Success();
                }
                catch (Exception ex)
                {
                    return RuleResult.Fail($"User role update failed: {ex.Message}");
                }
            }

        
        }

        public async Task<RuleResult> UpdateUserAsync (UserUpdateDto userUpdateDto, Guid modifyingUserId, CancellationToken cancellationToken )
        {
            var modifyingUser = await _userGetService.GetUserByIdAsync(modifyingUserId);
            if (modifyingUser == null)
                return RuleResult.Fail("Modifying user not found");
            else if (modifyingUser.Id != userUpdateDto.Id)
                return RuleResult.Fail("You do not have permission to update this user's information");
            else
            {
                try
                {
                    await _unitOfWork.ExecuteAsync(async () =>
                    {
                        var user = await _userGetService.GetUserByIdAsync(userUpdateDto.Id);
                        if (user == null)
                            throw new Exception("User not found");
                        UserMapper.UpdateEntityFromDto(user, userUpdateDto);
                        await _userCrudService.UpdateUserAsync(user);
                    });
                    return RuleResult.Success();
                }
                catch (Exception ex)
                {
                    return RuleResult.Fail($"User update failed: {ex.Message}");
                }
            }
        }
    }
}
