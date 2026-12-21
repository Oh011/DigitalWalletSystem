using DigitalWalletSystem.Domain.Entities;
using DigitalWalletSystem.Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Persistence.Configurations
{
    public class KycSubmissionConfiguration
      : IEntityTypeConfiguration<KycSubmission>
    {
        public void Configure(EntityTypeBuilder<KycSubmission> builder)
        {
            builder.ToTable("KycSubmissions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.LegalFirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.LegalLastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.NationalIdNumber)
                .IsRequired()
                .HasMaxLength(32);

            builder.Property(x => x.DateOfBirth)
                .IsRequired();

            builder.Property(x => x.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.RejectionReason)
                .HasMaxLength(500);

            builder.Property(x => x.SubmittedAt)
                .IsRequired();

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.ReviewedByApplicationUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.WalletUser)
                .WithMany(x => x.KycSubmissions)
                .HasForeignKey(x => x.WalletUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // One pending submission per customer.
            builder.HasIndex(x => x.WalletUserId)
                .IsUnique()
                .HasFilter("[Status] = 1");

            // Admin review queue.
            builder.HasIndex(x => new { x.Status, x.SubmittedAt });

            // Useful for reviewing a particular customer's history.
            builder.HasIndex(x => new { x.WalletUserId, x.SubmittedAt });
        }
    }
}
