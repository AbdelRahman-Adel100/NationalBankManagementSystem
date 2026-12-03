using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Contexts;
using NationalBankManagementSystem.Models;
using NationalBankManagementSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBankManagementSystem.Operations
{
    internal class AddingCustomer
    {
        public async Task AddCustomer()
        {
            Console.WriteLine("\nAdd New Customer ");
            Console.Write("Full Name: ");
            string fullName = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(fullName))
            {
                Console.WriteLine("Name cannot be empty");
                Console.Write("Full Name: ");
                fullName = Console.ReadLine() ?? "";
            }

            Console.Write("National ID: ");
            string nationalId = Console.ReadLine() ?? "";

            while (nationalId.Length != 14 || !nationalId.All(char.IsDigit))
            {
                Console.WriteLine("National ID must contain 14 digits");
                Console.Write("National ID: ");
                nationalId = Console.ReadLine() ?? "";
            }

            DateTime dateOfBirth;

            Console.Write("Date of Birth (yyyy-MM-dd): ");
            string birthInput = Console.ReadLine() ?? "";

            while (!DateTime.TryParse(birthInput, out dateOfBirth) || dateOfBirth.Date > DateTime.Today)
            {
                Console.WriteLine("Invalid Date of Birth");
                Console.Write("Date of Birth (yyyy-MM-dd): ");
                birthInput = Console.ReadLine() ?? "";
            }

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            while (!email.Contains("@") || !email.Contains("."))
            {
                Console.WriteLine("Invalid Email");
                Console.Write("Email: ");
                email = Console.ReadLine() ?? "";
            }

            Console.Write("Phone Number: ");
            string phoneNumber = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(phoneNumber))
            {
                Console.WriteLine("Phone Number cannot be empty");
                Console.Write("Phone Number: ");
                phoneNumber = Console.ReadLine() ?? "";
            }


            Console.Write("Address: ");
            string address = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(address))
            {
                Console.WriteLine("Address cannot be empty");
                Console.Write("Address: ");
                address = Console.ReadLine() ?? "";
            }

            Console.WriteLine("\nCustomer Type:");
            Console.WriteLine("1. Individual");
            Console.WriteLine("2. Business");

            Console.Write("Choose: ");
            int choice;

            while (!int.TryParse(Console.ReadLine(), out choice) || (choice != 1 && choice != 2))
            {
                Console.WriteLine("Please choose 1 or 2");
                Console.Write("Choose: ");
            }

            CustomerType customerType;

            if (choice == 1)
                customerType = CustomerType.Individual;
            else
                customerType = CustomerType.Business;


            using BankSystemDBContext dbContext = new();
            
            bool exists = await dbContext.Customers.AnyAsync(c => c.NationalId == nationalId);

            if (exists)
            {
                Console.WriteLine("Customer already exists");
                return;
            }

            Customer customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phoneNumber,
                Address = address,
                CustomerType = customerType
            };

            await dbContext.Customers.AddAsync(customer);

            try
            {
                await dbContext.SaveChangesAsync();
                Console.WriteLine($"\nCustomer created successfully with Customer ID: {customer.Id}");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Cannot create customer {ex.GetBaseException().Message}");
            }


        }
    }
}
