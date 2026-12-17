using DigitalWalletSystem.Domain.Common;
using DigitalWalletSystem.Infrastructure.Identity.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Identity.Models
{
    public class ApplicationUser:BaseEntity
    {
        public Role? Role { get; set; }
        public int? RoleId { get; set; }
        private string _email = null!;

        public string Email
        {
            get => _email;
            set
            {
                _email = value.Trim();
                NormalizedEmail = _email.ToUpperInvariant();
            }
        }

        public string NormalizedEmail { get; private set; } = null!;


        public string UserName { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        public string PasswordSalt { get; set; }

        public long Id { get; set; }    

           public bool IsEmailConfirmed { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public string? TwoFactorSecret { get; set; }

    public DateTime? LockoutEnd { get; set; }
    public int AccessFailedCount { get; set; }



        public AccountStatus Status { get; set; }
    = AccountStatus.PendingVerification;

        public ICollection<RefreshToken> RefreshTokens { get; set; }
        = new HashSet<RefreshToken>();

    public ICollection<EmailConfirmationTokens> EmailConfirmationTokens { get; set; }
        = new HashSet<EmailConfirmationTokens>();

    public ICollection<PasswordResetTokens> PasswordResetTokens { get; set; }
        = new HashSet<PasswordResetTokens>();




      

    }
}
