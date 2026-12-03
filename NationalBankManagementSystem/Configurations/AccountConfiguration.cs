using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBankManagementSystem.Configurations
{
    internal class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");

            builder.HasKey(a => a.AccountNumber);

            builder.Property(a => a.AccountNumber)
                .IsRequired()
                .HasMaxLength(20);
           
            builder.Property(a => a.OpeningDate)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(a => a.CurrentBalance)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchCode);

            builder.HasMany(a => a.Transactions)
                .WithOne(t => t.Account);

            builder.HasMany(a => a.CustomerAccounts)
                .WithOne(a => a.Account);

        }
    }
}
