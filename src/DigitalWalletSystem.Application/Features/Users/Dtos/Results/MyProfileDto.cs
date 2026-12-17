using DigitalWalletSystem.Domain.Enums;


namespace DigitalWalletSystem.Application.Features.Users.Dtos.Results
{
    public class MyProfileDto
    {
        public long UserId { get; set; }
        public long WalletUserId { get; set; }

        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? ProfilePictureUrl { get; set; }

        public AccountStatus AccountStatus { get; set; }
        public KycStatus KycStatus { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
