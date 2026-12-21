using DigitalWalletSystem.Domain.Common;
using DigitalWalletSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Domain.Entities
{
    public class KycSubmission : BaseEntity
    {

        public long Id { get; private set; }
        public long WalletUserId { get; private set; }

        public string LegalFirstName { get; private set; }
        public string LegalLastName { get; private set; }
        public string NationalIdNumber { get; private set; }
        public DateOnly DateOfBirth { get; private set; }

        public KycSubmissionStatus Status { get; private set; }

        public string? RejectionReason { get; private set; }

        public long? ReviewedByApplicationUserId { get; private set; }
        public DateTime? ReviewedAt { get; private set; }

        public DateTime SubmittedAt { get; private set; }

        public WalletUser WalletUser { get; private set; }
        public ICollection<KycDocument> Documents { get; private set; }
            = new List<KycDocument>();
    }
}
