using Application.UserApp.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos.UserDtos;
using System.Security.Claims;

namespace APIUser.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserManagerService _userManagerService;

        public UserController(IUserManagerService userManagerService)
        {
            _userManagerService = userManagerService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] UserRegistrationDto dto)
        {
            var result = await _userManagerService.RegisterUserAsync(dto);

            if (!result.IsAllowed)
                return BadRequest(result.Message);

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{userId}/role")]
        public async Task<IActionResult> UpdateUserRoleAsync([FromBody] RoleUpdateDto userRoleUpdateDto, CancellationToken cancellationToken)
        {
            var modifyingUserId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _userManagerService.UpdateUserRoleAsync(modifyingUserId, userRoleUpdateDto.UserId, userRoleUpdateDto, cancellationToken);

            if (!result.IsAllowed)
                return BadRequest(result.Message);

            return Ok(result);
        }

        [Authorize]
        [HttpPatch("{Id}")]
        public async Task<IActionResult> UpdateUserAsync(Guid userId, [FromBody] UserUpdateDto userUpdateDto, CancellationToken cancellationToken)
        {
            var modifyingUserId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _userManagerService.UpdateUserAsync(userUpdateDto, modifyingUserId, cancellationToken);

            if (!result.IsAllowed)
                return BadRequest(result.Message);

            return Ok(result);
        }
    }
}
