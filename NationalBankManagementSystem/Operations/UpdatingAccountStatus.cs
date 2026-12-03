using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Contexts;
using NationalBankManagementSystem.Models;
using NationalBankManagementSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBankManagementSystem.Operations
{
    internal class UpdatingAccountStatus
    {

        public async Task UpdateAccountStatus()
        {

            using BankSystemDBContext dbContext = new();


            Console.WriteLine("\n Update Account Status");

            Console.Write("Account Number: ");
            string accountNumber = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(accountNumber))
            {
                Console.WriteLine("Account Number cannot be empty");
                Console.Write("Account Number: ");
                accountNumber = Console.ReadLine() ?? "";
            }

            Console.Write("Customer Id: ");

            int customerId;

            while (!int.TryParse(Console.ReadLine(), out customerId) || customerId <= 0)
            {
                Console.WriteLine("Invalid Customer Id");
                Console.Write("Customer Id: ");
            }

            CustomerAccount? customerAccount =
                dbContext.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                Console.WriteLine("Account ownership not found");
                return;
            }

            Console.WriteLine("\nNew Status:");
            Console.WriteLine("1. Active");
            Console.WriteLine("2. Closed");

            Console.Write("Choose: ");

            int statusChoice;

            while (!int.TryParse(Console.ReadLine(), out statusChoice) || (statusChoice != 1 && statusChoice != 2))
            {
                Console.WriteLine("Choose 1 or 2");
                Console.Write("Choose: ");
            }

            if (statusChoice == 1)
                customerAccount.AccountStatus = AccountStatus.Active;
            else
                customerAccount.AccountStatus = AccountStatus.Closed;

            try
            {
                await dbContext.SaveChangesAsync();
                Console.WriteLine($"\nStatus updated to {customerAccount.AccountStatus}");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Cannot update account status {ex.GetBaseException().Message}");
            }
           
        }
        
    }
}
