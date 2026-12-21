using DigitalWalletSystem.Domain.Common;
using DigitalWalletSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Domain.Entities
{
    public class KycDocument : BaseEntity
    {

        public long Id { get; private set; }
        public long KycSubmissionId { get; private set; }

        public KycDocumentType DocumentType { get; private set; }

        public string FilePath { get; private set; }
        public string ContentType { get; private set; }

        public DateTime UploadedAt { get; private set; }

        public KycSubmission KycSubmission { get; private set; }



        internal static KycDocument Create(
     KycDocumentType documentType,
     string filePath,
     string contentType)
        {
            return new KycDocument
            {
                DocumentType = documentType,
                FilePath = filePath,
                ContentType = contentType,
                UploadedAt = DateTime.UtcNow
            };
        }
    }
}
