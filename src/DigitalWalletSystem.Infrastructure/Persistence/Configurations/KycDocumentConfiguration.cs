using DigitalWalletSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Persistence.Configurations
{
    public class KycDocumentConfiguration
     : IEntityTypeConfiguration<KycDocument>
    {
        public void Configure(EntityTypeBuilder<KycDocument> builder)
        {
            builder.ToTable("KycDocuments");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.DocumentType)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.FilePath)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.UploadedAt)
                .IsRequired();

            builder.HasOne(x => x.KycSubmission)
                .WithMany(x => x.Documents)
                .HasForeignKey(x => x.KycSubmissionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Each submission can have only one document of each type.
            builder.HasIndex(x => new
            {
                x.KycSubmissionId,
                x.DocumentType
            })
            .IsUnique();
        }
    }
}
