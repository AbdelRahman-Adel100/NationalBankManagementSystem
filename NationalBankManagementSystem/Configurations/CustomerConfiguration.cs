using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBankManagementSystem.Configurations
{
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.FullName)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(c => c.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);
            
            builder.Property(c => c.Address)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.DateOfBirth)
           .HasColumnType("date")
           .IsRequired();

            builder.HasMany(c => c.CustomerAccounts)
                .WithOne(c => c.Customer);
        }
         
    }
}
