using DigitalWalletSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Persistence.Configurations
{
    internal class WalletUserConfigurations : IEntityTypeConfiguration<WalletUser>
    {
        public void Configure(EntityTypeBuilder<WalletUser> builder)
        {


            builder.HasKey(u => u.Id);

            builder.ToTable("WalletUsers");

            builder.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.ProfilePicturePath)
                .HasMaxLength(250);

            builder.Property(u => u.PhoneNumber)
                .HasMaxLength(20);


            builder.Property(u => u.Address)
                .HasMaxLength(250)
                .IsRequired(false);




            builder.Property(w=>w.KycStatus)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.ProfilePicturePath)
    .HasMaxLength(500)
    .IsRequired(false);


            // Relationship: WalletUser → Wallets (1:N)
            builder.HasMany(u => u.Wallets)
                .WithOne(w => w.WalletUser)
                .HasForeignKey(w => w.WalletUserId)
                .OnDelete(DeleteBehavior.Cascade);


            // Optional: Index on AuthUserId for fast joins
            builder.HasIndex(u => u.AuthUserId).IsUnique();
        }
    }
}
