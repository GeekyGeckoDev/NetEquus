using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Domain.Entities
{
    public class UserBase
    {
        [Key]
        public Guid Id { get; set; }

        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                NormalizedUsername = value?.ToLower();
            }
        }
        public string NormalizedUsername { get; set; }

        public UserBase(string userName)
        {
            Id = Guid.NewGuid();
            Username = userName;
        }

        public UserBase() { }

    }

    public class User : UserBase
    {
        public string Email { get; set; }

        public string? PasswordHash { get; set; }

        //public virtual HorseArtist HorseArtist { get; set; }

        public Role Role { get; set; } = 0;

        [AllowNull]
        public string? RefreshToken { get; set; }

        [AllowNull]
        public DateTime? RefreshTokenExpiryTime { get; set; }

        [AllowNull]
        public DateTime? LastLogin { get; set; }

        public bool CanLogin { get; set; } = true;

        public int FailedLoginCount { get; set; }

        public DateTime? LockedUntil { get; set; }

        public User(string email, string passwordHash, Role role)
        {
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
        }

        public User() { }

    }

    public class NPC : UserBase
    {
        public NpcType NpcType { get; set; }

        public NPC(NpcType npcType)
        {
            NpcType = npcType;
        }

    }
}
