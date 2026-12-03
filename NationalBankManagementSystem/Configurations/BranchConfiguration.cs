using NationalBankManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBankManagementSystem.Configurations
{
    internal class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("Branches");

            builder.HasKey(b => b.Code);

            builder.Property(b => b.Code)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(b => b.Address)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(b => b.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasOne(m => m.Manager)
                           .WithOne(b => b.Branch);

            builder.HasMany(b => b.Accounts)
                .WithOne(a => a.Branch);

            builder.HasData(
                new Branch
                {
                    Code = "BR001",
                    Name = "Main Branch",
                    Address = "Downtown, Cairo, Egypt",
                    PhoneNumber = "029876543"
                },  
                new Branch
                {
                    Code = "BR002",
                    Name = "Alexandria Branch",
                    Address = "Raml Station, Alexandria, Egypt",
                    PhoneNumber = "031234567"
                }
            );



        }

    }
}
