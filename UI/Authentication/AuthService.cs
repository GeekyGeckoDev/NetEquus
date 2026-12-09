using Domain.Entities;
using Domain.Enums;
using Shared.Dtos.UserDtos;
using System.Security.Claims;
using System.Security.Principal;

namespace UI.Authentication
{
    public class AuthService
    {
        public event Action<ClaimsPrincipal>? UserChanged;

        private ClaimsPrincipal _currentUser = new ClaimsPrincipal(new ClaimsIdentity());

        public ClaimsPrincipal CurrentUser => _currentUser;

        public bool IsLoggedIn => _currentUser.Identity?.IsAuthenticated ?? false;

        public Guid UserId { get; private set; }
        public string? Username { get; private set; }
        public string? Email { get; private set; }
        public Role Role { get; private set; }

        public Guid? EstateId { get; private set; }
        public string? EstateName { get; private set; }

        public void SetUser(UserMeDto user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username ?? ""),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var identity = new ClaimsIdentity(
                claims,
                "NetEquusAuth"
            );

            //if (userInfo.HorseArtistDto?.IsApproved == true)
            //    claims.Add(new Claim(ClaimTypes.Role, "HorseArtist"));

            _currentUser = new ClaimsPrincipal(identity);


            // store easy-access session info
            UserId = user.UserId;
            Username = user.Username;
            Email = user.Email;
            Role = user.Role;

            EstateId = user.EstateId;
            EstateName = user.EstateName;

            UserChanged?.Invoke(_currentUser);
        }

        public void Logout()
        {
            _currentUser = new ClaimsPrincipal(new ClaimsIdentity());

            UserId = Guid.Empty;
            Username = null;
            Email = null;
            Role = 0;
            EstateId = null;
            EstateName = null;

            UserChanged?.Invoke(_currentUser);
        }




    }
}
