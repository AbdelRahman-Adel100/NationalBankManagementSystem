using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Contexts;
using NationalBankManagementSystem.Models;
using NationalBankManagementSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBankManagementSystem.Operations
{
    internal class OpeningAccount
    {

        public async Task OpenAccount()
        {

            using BankSystemDBContext dbContext = new();

            Console.WriteLine("\nOpen New Account");

            Console.Write("Account Number: ");
            string accountNumber = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(accountNumber) || accountNumber.Length > 20)
            {
                Console.WriteLine("Invalid Account Number");
                Console.Write("Account Number: ");
                accountNumber = Console.ReadLine() ?? "";
            }

            Console.WriteLine("\nAccount Type:");
            Console.WriteLine("1. Savings");
            Console.WriteLine("2. Current");
            Console.WriteLine("3. Business");

            Console.Write("Choose: ");

            int choice;

            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 3)
            {
                Console.WriteLine("Choose between 1 and 3");
                Console.Write("Choose: ");
            }

            AccountType accountType;

            if (choice == 1)
                accountType = AccountType.Savings;
            else if (choice == 2)
                accountType = AccountType.Current;
            else
                accountType = AccountType.Business;

            Console.Write("\nBranch Code: ");
            string branchCode = (Console.ReadLine() ?? "").Trim().ToUpper();

            while (string.IsNullOrWhiteSpace(branchCode) || branchCode.Length > 10)
            {
                Console.WriteLine("Invalid Branch Code");
                Console.Write("Branch Code: ");
                branchCode = (Console.ReadLine() ?? "").Trim().ToUpper();
            }

            while (await dbContext.Branches.FindAsync(branchCode) == null)
            {
                Console.WriteLine("Branch does not exist");
                Console.Write("Branch Code: ");
                branchCode = (Console.ReadLine() ?? "").Trim().ToUpper();
            }

            Console.Write("Customer Id: ");

            int customerId;

            while (!int.TryParse(Console.ReadLine(), out customerId) || customerId <= 0)
            {
                Console.WriteLine("Invalid Customer Id");
                Console.Write("Customer Id: ");
            }
            
            while (await dbContext.Customers.FindAsync(customerId) == null)
            {
                Console.WriteLine("Customer does not exist");
                Console.Write("Customer Id: ");
                customerId = int.Parse(Console.ReadLine() ?? "");
            }

            Console.WriteLine("\nOwnership Role:");
            Console.WriteLine("1. Primary");
            Console.WriteLine("2. CoHolder");

            Console.Write("Choose: ");

            int ownerShipChoice;

            while (!int.TryParse(Console.ReadLine(), out ownerShipChoice) || (ownerShipChoice != 1 && ownerShipChoice != 2))
            {
                Console.WriteLine("Choose 1 or 2");
                Console.Write("Choose: ");
            }

            OwnershipType ownershipType;

            if (ownerShipChoice == 1)
                ownershipType = OwnershipType.Primary;
            else
                ownershipType = OwnershipType.CoHolder;


            bool accountExists = await dbContext.Accounts.AnyAsync(a => a.AccountNumber == accountNumber);

            if (accountExists)
            {
                Console.WriteLine("Account Number already exists");
                return;
            }

            Account account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                CurrentBalance = 0m,
                OpeningDate = DateTime.Now,
                BranchCode = branchCode
            };

            CustomerAccount customerAccount = new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = ownershipType,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = AccountStatus.Active
            };
            await dbContext.Accounts.AddAsync(account);
            await dbContext.CustomerAccounts.AddAsync(customerAccount);

            try
            {
                await dbContext.SaveChangesAsync();
                Console.WriteLine($"\nValidating branch with Branch Code : '{branchCode}' and customer #{customerId}");
                Console.WriteLine($"Account with Account Number : '{accountNumber}' created and linked to customer {customerId} as {ownershipType} owner");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Cannot create account {ex.GetBaseException().Message}");
            }

        }

    }
}
