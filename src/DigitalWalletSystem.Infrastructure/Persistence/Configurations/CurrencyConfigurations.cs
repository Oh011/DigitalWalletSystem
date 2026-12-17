using DigitalWalletSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Persistence.Configurations
{
    internal class CurrencyConfigurations : IEntityTypeConfiguration<Currency>
    {
        public void Configure(EntityTypeBuilder<Currency> builder)
        {


            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
    .ValueGeneratedOnAdd();


            builder.ToTable("Currencies");

        
            builder.Property(c => c.Code)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.ExchangeRateToBase)
                .HasColumnType("decimal(18,6)");

            builder.Property(c => c.IsActive)
                .HasDefaultValue(true);

          
            builder.HasIndex(c => c.Code)
                .IsUnique();

            //  Relationships

            // Currency → Wallets (1 to many)
            builder.HasMany(c => c.Wallets)
                .WithOne(w => w.Currency)
                .HasForeignKey(w => w.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);




        }
    }
}
