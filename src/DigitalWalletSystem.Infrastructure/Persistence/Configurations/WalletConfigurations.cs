using DigitalWalletSystem.Domain.Entities;
using DigitalWalletSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalWalletSystem.Infrastructure.Persistence.Configurations
{
    internal class WalletConfigurations : IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {


            builder.HasKey(w => w.Id);


            builder.ToTable("Wallets", table =>
            {
                table.HasCheckConstraint(
                    "CK_Wallets_Balance_NonNegative",
                    "[Balance] >= 0");
            });


            builder.Property(w => w.Balance)
                .HasColumnType("decimal(18,2)").HasDefaultValue(0m)
                .IsRequired();

         
            builder.Property(w => w.Status)
                .IsRequired();

            builder.Property(w => w.StatusReason)
                .HasMaxLength(250);

            builder.Property(w => w.WalletNumber)
                .IsRequired()
                .HasMaxLength(20);


            builder.Property(w=>w.Status).HasConversion(w=>w.ToString()
            ,w=>(WalletStatus)Enum.Parse(typeof(WalletStatus),w));

            builder.HasIndex(w => w.WalletNumber)
                .IsUnique();

           
            // User cannot have 2 wallets with same currency
            builder.HasIndex(w => new { w.WalletUserId, w.CurrencyId })
                .IsUnique();

            //  Relationships

            // Wallet → User
            builder.HasOne(w => w.WalletUser)
                .WithMany(u => u.Wallets)
                .HasForeignKey(w => w.WalletUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Wallet → Currency
            builder.HasOne(w => w.Currency)
                .WithMany(c => c.Wallets)
                .HasForeignKey(w => w.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            //  Primary Wallet constraint
            builder.HasIndex(w => new { w.WalletUserId, w.IsPrimary })
                .HasFilter("[IsPrimary] = 1")
                .IsUnique();

            //  Concurrency 
            builder.Property(w => w.RowVersion)
                .IsRowVersion();
        }
    }
}
