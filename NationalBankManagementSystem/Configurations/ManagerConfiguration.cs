using NationalBankManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBankManagementSystem.Configurations
{
    internal class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.ToTable("Managers");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.FullName)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(m => m.Email)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(m => m.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(m => m.HireDate)
           .HasColumnType("date")
           .IsRequired();


            builder.HasOne(m => m.Branch)
                .WithOne(b => b.Manager)
                .HasForeignKey<Manager>(f => f.BranchCode);

            builder.HasData(
             new Manager
             {
                 Id = 1,
                 FullName = "Ahmed Hassan",
                 Email = "ahmed.hassan@nationalbank.local",
                 PhoneNumber = "01011112222",
                 HireDate = new DateTime(2022, 1, 10),
                 BranchCode = "BR001"
             },
             new Manager
             {
                 Id = 2,
                 FullName = "Mona Adel",
                 Email = "mona.adel@nationalbank.local",
                 PhoneNumber = "01033334444",
                 HireDate = new DateTime(2023, 5, 15),
                 BranchCode = "BR002"
             }
        
         );

        }
    }
}
